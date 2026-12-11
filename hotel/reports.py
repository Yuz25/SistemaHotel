from datetime import timedelta
from decimal import Decimal, ROUND_HALF_UP
from . import db
from .validation import dates, day, integer, BusinessError
from .reservations import RESERVATION_QUERY


def dashboard():
    return db.one("""SELECT
      (SELECT COUNT(*) FROM habitaciones WHERE activo=1) AS total_habitaciones,
      (SELECT COUNT(*) FROM habitaciones WHERE activo=1 AND id_estado_habitacion=1) AS disponibles,
      (SELECT COUNT(*) FROM habitaciones WHERE activo=1 AND id_estado_habitacion=2) AS reservadas,
      (SELECT COUNT(*) FROM habitaciones WHERE activo=1 AND id_estado_habitacion=3) AS ocupadas,
      (SELECT COUNT(*) FROM habitaciones WHERE activo=1 AND id_estado_habitacion=4) AS mantenimiento,
      (SELECT COUNT(*) FROM reservas WHERE fecha_entrada=CURDATE() AND id_estado_reserva<>3) AS reservas_hoy,
      (SELECT COUNT(*) FROM reservas WHERE id_estado_reserva=1) AS pendientes,
      (SELECT COUNT(*) FROM reservas WHERE id_estado_reserva=2) AS confirmadas,
      (SELECT IFNULL(SUM(monto),0) FROM pagos WHERE fecha_pago>=CURDATE() AND fecha_pago<CURDATE()+INTERVAL 1 DAY) AS ingreso_dia,
      (SELECT IFNULL(SUM(monto),0) FROM pagos WHERE fecha_pago>=DATE_SUB(CURDATE(),INTERVAL WEEKDAY(CURDATE()) DAY) AND fecha_pago<CURDATE()+INTERVAL 1 DAY) AS ingreso_semana,
      (SELECT IFNULL(SUM(monto),0) FROM pagos WHERE fecha_pago>=DATE_FORMAT(CURDATE(),'%%Y-%%m-01') AND fecha_pago<CURDATE()+INTERVAL 1 DAY) AS ingreso_mes""")


def room_summary():
    return db.all_rows("""SELECT e.nombre_estado,COUNT(h.id_habitacion) AS cantidad FROM estados_habitacion e
       LEFT JOIN habitaciones h ON h.id_estado_habitacion=e.id_estado_habitacion AND h.activo=1
       GROUP BY e.id_estado_habitacion,e.nombre_estado ORDER BY e.id_estado_habitacion""")


def booking_report(filters, history=False):
    clauses, args = [], []
    if not history:
        start = day(filters["desde"]) if filters.get("desde") else None
        end = day(filters["hasta"]) if filters.get("hasta") else None
        if start and end and end < start:
            raise BusinessError("El período está invertido.")
        if start:
            clauses.append("r.fecha_entrada>=%s"); args.append(start)
        if end:
            clauses.append("r.fecha_entrada<=%s"); args.append(end)
        if filters.get("estado"):
            clauses.append("r.id_estado_reserva=%s"); args.append(integer(filters["estado"],"Estado"))
        if filters.get("habitacion"):
            clauses.append("""EXISTS(SELECT 1 FROM detalle_reserva dr JOIN habitaciones h ON h.id_habitacion=dr.id_habitacion
                WHERE dr.id_reserva=r.id_reserva AND h.numero_habitacion LIKE %s)""")
            args.append("%"+filters["habitacion"]+"%")
    if filters.get("cliente"):
        clauses.append("(c.nombre LIKE %s OR c.apellido LIKE %s OR c.documento_identidad LIKE %s)")
        args += ["%"+filters["cliente"]+"%"]*3
    return db.all_rows(RESERVATION_QUERY + (" WHERE " + " AND ".join(clauses) if clauses else "") + " ORDER BY r.fecha_entrada DESC,r.id_reserva DESC",args)


def income_report(start, end):
    start,end = dates(start,end)
    if end.year == 9999 and end.month == 12 and end.day == 31:
        raise BusinessError("La fecha final está fuera del rango admitido para ingresos.")
    exclusive = end+timedelta(days=1)
    rows = db.all_rows("""SELECT DATE(fecha_pago) AS fecha,COUNT(*) AS pagos_recibidos,SUM(monto) AS ingresos
      FROM pagos WHERE fecha_pago>=%s AND fecha_pago<%s GROUP BY DATE(fecha_pago) ORDER BY fecha""",(start,exclusive))
    summary = db.one("""SELECT
      (SELECT COUNT(*) FROM reservas WHERE fecha_creacion>=%s AND fecha_creacion<%s) AS reservas_realizadas,
      (SELECT IFNULL(SUM(monto),0) FROM pagos WHERE fecha_pago>=%s AND fecha_pago<%s) AS pagos_recibidos,
      (SELECT IFNULL(SUM(GREATEST(r.total-IFNULL((SELECT SUM(p.monto) FROM pagos p WHERE p.id_reserva=r.id_reserva),0),0)),0)
       FROM reservas r WHERE r.id_estado_reserva<>3 AND r.fecha_creacion>=%s AND r.fecha_creacion<%s) AS saldos_pendientes""",
       (start,exclusive,start,exclusive,start,exclusive))
    return rows,summary


def occupancy(start,end):
    start,end = dates(start,end,max_days=366)
    result = db.one("""WITH RECURSIVE dias AS (SELECT DATE(%s) AS dia UNION ALL
      SELECT DATE_ADD(dia,INTERVAL 1 DAY) FROM dias WHERE dia<DATE(%s))
      SELECT COUNT(DISTINCT h.id_habitacion) AS total_habitaciones,COUNT(*) AS noches_disponibles,
      IFNULL(SUM(EXISTS(SELECT 1 FROM detalle_reserva dr JOIN reservas r ON r.id_reserva=dr.id_reserva
        WHERE dr.id_habitacion=h.id_habitacion AND r.id_estado_reserva IN (2,4,5)
        AND r.fecha_entrada<=d.dia AND r.fecha_salida>d.dia)),0) AS noches_ocupadas
      FROM habitaciones h CROSS JOIN dias d WHERE h.activo=1""",(start,end))
    denominator = result["noches_disponibles"]
    result["porcentaje_ocupacion"] = (Decimal(result["noches_ocupadas"])*100/denominator).quantize(Decimal("0.01"),rounding=ROUND_HALF_UP) if denominator else Decimal("0.00")
    return result
