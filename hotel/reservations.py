"""Reservas, estancia y cobros: bloqueos y cálculos conservados de la aplicación original."""
from dataclasses import dataclass
from datetime import date
from decimal import Decimal
from . import db
from .validation import BusinessError, dates, integer, money, text

RESERVATION_QUERY = """SELECT r.*, CONCAT(c.nombre,' ',c.apellido) AS cliente,
 c.documento_identidad, c.telefono, c.correo_electronico, er.nombre_estado AS estado_reserva,
 (SELECT GROUP_CONCAT(h.numero_habitacion ORDER BY h.numero_habitacion SEPARATOR ', ')
 FROM detalle_reserva dr JOIN habitaciones h ON h.id_habitacion=dr.id_habitacion
 WHERE dr.id_reserva=r.id_reserva) AS habitaciones,
 IFNULL((SELECT SUM(p.monto) FROM pagos p WHERE p.id_reserva=r.id_reserva),0) AS total_pagado,
 GREATEST(r.total-IFNULL((SELECT SUM(p.monto) FROM pagos p WHERE p.id_reserva=r.id_reserva),0),0) AS saldo_pendiente
 FROM reservas r JOIN clientes c ON c.id_cliente=r.id_cliente
 JOIN estados_reserva er ON er.id_estado_reserva=r.id_estado_reserva"""


@dataclass(frozen=True)
class Booking:
    client: int
    room: int
    arrival: date
    departure: date
    guests: int
    state: int
    discount: Decimal
    notes: str

    @classmethod
    def parse(cls, form):
        start, end = dates(form.get("fecha_entrada"), form.get("fecha_salida"), nights=True)
        state = integer(form.get("id_estado_reserva"), "Estado")
        if state not in (1, 2):
            raise BusinessError("Una reserva nueva debe estar Pendiente o Confirmada.")
        return cls(integer(form.get("id_cliente"), "Cliente"), integer(form.get("id_habitacion"), "Habitación"),
                   start, end, integer(form.get("cantidad_huespedes"), "Huéspedes"), state,
                   money(form.get("descuento", "0"), "Descuento", allow_zero=True),
                   text(form.get("observaciones"), "Observaciones", 500))


def list_reservations(mode="all", query=""):
    where, args = [], []
    if mode == "checkin":
        where.append("r.id_estado_reserva=2 AND r.fecha_hora_checkin IS NULL AND r.fecha_entrada<=CURDATE() AND r.fecha_salida>CURDATE()")
    elif mode == "checkout":
        where.append("r.id_estado_reserva=4 AND r.fecha_hora_checkin IS NOT NULL AND r.fecha_hora_checkout IS NULL")
    elif mode == "open":
        where.append("r.id_estado_reserva IN (1,2,4)")
    if query:
        where.append("(c.nombre LIKE %s OR c.apellido LIKE %s OR c.documento_identidad LIKE %s OR CAST(r.id_reserva AS CHAR)=%s)")
        args.extend(["%" + query + "%"] * 3 + [query])
    return db.all_rows(RESERVATION_QUERY + (" WHERE " + " AND ".join(where) if where else "") + " ORDER BY r.id_reserva DESC", args)


def available_rooms(start, end, guests=None):
    start, end = dates(start, end, nights=True)
    sql = """SELECT h.*,th.nombre_tipo FROM habitaciones h
        JOIN tipos_habitacion th ON th.id_tipo_habitacion=h.id_tipo_habitacion
        WHERE h.activo=1 AND h.id_estado_habitacion<>4 AND NOT EXISTS (
          SELECT 1 FROM detalle_reserva dr JOIN reservas r ON r.id_reserva=dr.id_reserva
          WHERE dr.id_habitacion=h.id_habitacion AND r.id_estado_reserva IN (1,2,4)
          AND r.fecha_entrada<%s AND r.fecha_salida>%s)"""
    args = [end, start]
    if guests:
        sql += " AND h.capacidad>=%s"
        args.append(integer(guests, "Huéspedes"))
    return db.all_rows(sql + " ORDER BY h.numero_habitacion", args)


def register(form, actor_id):
    b = Booking.parse(form)
    actor_id = integer(actor_id, "Usuario")
    with db.transaction() as cn:
        room = db.one("SELECT * FROM habitaciones WHERE id_habitacion=%s FOR UPDATE", (b.room,), cn)
        if not room or not room["activo"]:
            raise BusinessError("La habitación no está activa o no existe.")
        if room["id_estado_habitacion"] == 4:
            raise BusinessError("La habitación está en mantenimiento.")
        if b.guests > room["capacidad"]:
            raise BusinessError("La cantidad de huéspedes supera la capacidad de la habitación.")
        if not db.one("SELECT id_cliente FROM clientes WHERE id_cliente=%s AND activo=1", (b.client,), cn):
            raise BusinessError("Debe seleccionar un cliente activo.")
        if db.one("""SELECT dr.id_detalle_reserva FROM detalle_reserva dr JOIN reservas r ON r.id_reserva=dr.id_reserva
            WHERE dr.id_habitacion=%s AND r.id_estado_reserva IN (1,2,4)
            AND r.fecha_entrada<%s AND r.fecha_salida>%s LIMIT 1""", (b.room,b.departure,b.arrival), cn):
            raise BusinessError("La habitación ya tiene una reserva en ese período. Consulte disponibilidad nuevamente.")
        nights = (b.departure-b.arrival).days
        rate = money(room["precio_noche"], "Tarifa vigente")
        subtotal = money(rate*nights, "Subtotal de hospedaje")
        if b.discount > subtotal:
            raise BusinessError("El descuento supera el subtotal de hospedaje.")
        reservation_id = db.insert(cn, "reservas", dict(id_cliente=b.client, fecha_entrada=b.arrival,
            fecha_salida=b.departure, cantidad_huespedes=b.guests, descuento=b.discount,
            impuestos=0, subtotal=0, total=0, id_estado_reserva=b.state,
            observaciones=b.notes or None, id_usuario_registro=actor_id))
        db.insert(cn, "detalle_reserva", dict(id_reserva=reservation_id, id_habitacion=b.room,
            tarifa_noche=rate, cantidad_noches=nights, subtotal_habitacion=subtotal))
        # Los triggers AFTER INSERT recalculan subtotal, impuestos y total.
        return reservation_id


def locked(cn, reservation_id):
    row = db.one("SELECT * FROM reservas WHERE id_reserva=%s FOR UPDATE", (reservation_id,), cn)
    if not row:
        raise BusinessError("La reserva no existe.")
    return row


def balance(cn, row):
    paid = db.one("SELECT IFNULL(SUM(monto),0) AS amount FROM pagos WHERE id_reserva=%s", (row["id_reserva"],), cn)["amount"]
    return max(row["total"] - paid, Decimal("0.00"))


def transition(reservation_id, action, actor_id):
    reservation_id = integer(reservation_id, "Reserva")
    actor_id = integer(actor_id, "Usuario")
    with db.transaction() as cn:
        row = locked(cn, reservation_id)
        state = row["id_estado_reserva"]
        if action == "confirmar":
            if state != 1:
                raise BusinessError("Solo se pueden confirmar reservas pendientes.")
            db.update(cn,"reservas","id_reserva",reservation_id,{"id_estado_reserva":2})
        elif action == "cancelar":
            if state not in (1,2) or row["fecha_hora_checkin"]:
                raise BusinessError("Solo se pueden cancelar reservas pendientes o confirmadas sin check-in.")
            movements = db.one("""SELECT (SELECT COUNT(*) FROM pagos WHERE id_reserva=%s)
                 + (SELECT COUNT(*) FROM detalle_servicios WHERE id_reserva=%s) AS n""", (reservation_id,reservation_id), cn)["n"]
            if movements:
                raise BusinessError("No se puede cancelar una reserva con pagos o servicios; no hay devolución automática.")
            db.update(cn,"reservas","id_reserva",reservation_id,{"id_estado_reserva":3})
            db.insert(cn,"auditoria",dict(id_usuario=actor_id,accion="Cancelar reserva",tabla_afectada="reservas",
                id_registro_afectado=reservation_id,detalle="Cancelación sin pagos ni servicios"))
        elif action == "checkin":
            today = db.one("SELECT CURDATE() AS today", cn=cn)["today"]
            if state != 2 or row["fecha_hora_checkin"] or not row["fecha_entrada"] <= today < row["fecha_salida"]:
                raise BusinessError("Check-in requiere una reserva confirmada con fecha de entrada vigente y salida futura.")
            db.execute(cn,"UPDATE reservas SET id_estado_reserva=4,fecha_hora_checkin=NOW(),id_usuario_checkin=%s WHERE id_reserva=%s",(actor_id,reservation_id))
            db.execute(cn,"""UPDATE habitaciones h JOIN detalle_reserva dr ON dr.id_habitacion=h.id_habitacion
                SET h.id_estado_habitacion=3 WHERE dr.id_reserva=%s""",(reservation_id,))
        elif action == "checkout":
            if state != 4 or not row["fecha_hora_checkin"] or row["fecha_hora_checkout"]:
                raise BusinessError("Check-out requiere una estancia en curso con check-in registrado.")
            if balance(cn,row) > 0:
                raise BusinessError("No puede realizar check-out con saldo pendiente. Registre el pago primero.")
            db.execute(cn,"UPDATE reservas SET id_estado_reserva=5,fecha_hora_checkout=NOW(),id_usuario_checkout=%s WHERE id_reserva=%s",(actor_id,reservation_id))
            db.execute(cn,"""UPDATE habitaciones h JOIN detalle_reserva dr ON dr.id_habitacion=h.id_habitacion
                SET h.id_estado_habitacion=1 WHERE dr.id_reserva=%s""",(reservation_id,))
        else:
            raise BusinessError("Operación de reserva desconocida.")


def add_payment(form, actor_id):
    reservation_id = integer(form.get("id_reserva"), "Reserva")
    method = integer(form.get("id_metodo_pago"), "Método")
    amount = money(form.get("monto"), "Monto")
    reason = text(form.get("justificacion_excedente"), "Justificación",255)
    with db.transaction() as cn:
        row = locked(cn,reservation_id)
        if row["id_estado_reserva"] not in (1,2,4):
            raise BusinessError("Solo puede registrar pagos en reservas abiertas.")
        if amount > balance(cn,row) and not reason:
            raise BusinessError("El pago supera el saldo pendiente. Debe escribir una justificación.")
        if not db.one("SELECT id_metodo_pago FROM metodos_pago WHERE id_metodo_pago=%s",(method,),cn):
            raise BusinessError("Método de pago inexistente.")
        return db.insert(cn,"pagos",dict(id_reserva=reservation_id,monto=amount,id_metodo_pago=method,
            id_usuario_registro=integer(actor_id,"Usuario"),justificacion_excedente=reason or None))


def add_consumption(form):
    reservation_id = integer(form.get("id_reserva"), "Reserva")
    service_id = integer(form.get("id_servicio"), "Servicio")
    quantity = integer(form.get("cantidad"), "Cantidad")
    with db.transaction() as cn:
        row = locked(cn,reservation_id)
        if row["id_estado_reserva"] not in (1,2,4):
            raise BusinessError("Solo puede agregar consumos a reservas abiertas.")
        service = db.one("SELECT precio FROM servicios WHERE id_servicio=%s AND activo=1",(service_id,),cn)
        if not service:
            raise BusinessError("El servicio no existe o está inactivo.")
        price = money(service["precio"], "Precio")
        subtotal = money(price*quantity,"Subtotal del consumo")
        return db.insert(cn,"detalle_servicios",dict(id_reserva=reservation_id,id_servicio=service_id,
            cantidad=quantity,precio_unitario=price,subtotal=subtotal))


def payments(query="", reservation_id=None):
    sql = """SELECT p.*,m.nombre_metodo,CONCAT(c.nombre,' ',c.apellido) AS cliente,u.nombre_usuario
       FROM pagos p JOIN reservas r ON r.id_reserva=p.id_reserva JOIN clientes c ON c.id_cliente=r.id_cliente
       JOIN metodos_pago m ON m.id_metodo_pago=p.id_metodo_pago
       LEFT JOIN usuarios u ON u.id_usuario=p.id_usuario_registro WHERE 1=1"""
    args = []
    if reservation_id:
        sql += " AND p.id_reserva=%s"; args.append(reservation_id)
    if query:
        sql += " AND (c.nombre LIKE %s OR c.apellido LIKE %s OR m.nombre_metodo LIKE %s OR CAST(p.id_reserva AS CHAR)=%s)"
        args += ["%"+query+"%"]*3 + [query]
    return db.all_rows(sql+" ORDER BY p.id_pago DESC", args)


def consumptions(reservation_id=None):
    sql = """SELECT ds.*,s.nombre_servicio,CONCAT(c.nombre,' ',c.apellido) AS cliente FROM detalle_servicios ds
      JOIN servicios s ON s.id_servicio=ds.id_servicio JOIN reservas r ON r.id_reserva=ds.id_reserva
      JOIN clientes c ON c.id_cliente=r.id_cliente"""
    return db.all_rows(sql + (" WHERE ds.id_reserva=%s" if reservation_id else "") + " ORDER BY ds.id_detalle_servicio DESC",
                       (reservation_id,) if reservation_id else ())


def receipt(reservation_id):
    row = db.one(RESERVATION_QUERY + " WHERE r.id_reserva=%s AND r.fecha_hora_checkout IS NOT NULL",(reservation_id,))
    if not row:
        raise BusinessError("El comprobante solo está disponible después del check-out.")
    rooms = db.all_rows("""SELECT dr.*,h.numero_habitacion,th.nombre_tipo FROM detalle_reserva dr
        JOIN habitaciones h ON h.id_habitacion=dr.id_habitacion JOIN tipos_habitacion th ON th.id_tipo_habitacion=h.id_tipo_habitacion
        WHERE dr.id_reserva=%s""",(reservation_id,))
    services = consumptions(reservation_id)
    row["total_servicios"] = sum((s["subtotal"] for s in services),Decimal("0.00"))
    row["total_hospedaje"] = row["subtotal"] - row["total_servicios"]
    row["saldo_neto"] = row["total"] - row["total_pagado"]
    return row,rooms,services,payments(reservation_id=reservation_id)
