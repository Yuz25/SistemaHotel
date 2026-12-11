from concurrent.futures import ThreadPoolExecutor
from datetime import timedelta
from decimal import Decimal
from threading import Barrier
import pytest
from hotel import db
from hotel import catalogs, reservations as stays,reports
from hotel.cli import initialize_database
from hotel.security import authenticate,verify_password
from hotel.validation import BusinessError


def book(seed,**changes):
    return stays.register(dict(seed["booking"],**changes),seed["users"]["admin"])


def test_esquema_y_proteccion_de_reimportacion(app,seeded):
    result=app.test_cli_runner().invoke(args=["check-db"])
    assert result.exit_code==0,result.output
    assert "15 tablas y 9 triggers" in result.output
    with pytest.raises(BusinessError):initialize_database()


def test_autenticacion_y_ultimo_acceso(seeded):
    assert authenticate("admin","incorrecta") is None
    assert authenticate("admin' OR 1=1 --","ClavePrueba987") is None
    user=authenticate("admin","ClavePrueba987")
    assert user["id_usuario"]==seeded["users"]["admin"]
    assert db.one("SELECT ultimo_acceso FROM usuarios WHERE id_usuario=%s",(user["id_usuario"],))["ultimo_acceso"]


def test_cliente_actualizar_buscar_y_baja(seeded):
    catalogs.save_record("clientes",dict(seeded["client_form"],direccion="Nueva dirección"),seeded["client"])
    assert catalogs.get_record("clientes",seeded["client"])["direccion"]=="Nueva dirección"
    assert len(catalogs.list_records("clientes","CED-8-123"))==1
    catalogs.set_active("clientes",seeded["client"],False,seeded["users"]["admin"])
    assert not catalogs.list_records("clientes")
    assert len(catalogs.list_records("clientes",active=False))==1
    with pytest.raises(BusinessError):catalogs.save_record("clientes",seeded["client_form"])
    catalogs.set_active("clientes",seeded["client"],True,seeded["users"]["admin"])
    assert len(catalogs.list_records("clientes"))==1


@pytest.mark.parametrize("changes",[{"nombre":"Ana1"},{"apellido":"Test!"},{"documento_identidad":"8-123"},{"documento_identidad":"PAS-A1"},{"correo_electronico":"correo"},{"telefono":"abc"},{"nombre":"A"*16},{"direccion":"A"*101}])
def test_validaciones_cliente(seeded,changes):
    with pytest.raises(BusinessError):catalogs.save_record("clientes",dict(seeded["client_form"],**changes))


def test_pasaporte_y_documento_duplicado_al_editar(seeded):
    other=catalogs.save_record("clientes",dict(seeded["client_form"],documento_identidad="PAS-AB123456"))
    with pytest.raises(BusinessError):catalogs.save_record("clientes",seeded["client_form"],other)


def test_usuarios_edicion_conserva_hash_y_no_autodesactiva(seeded):
    uid=seeded["users"]["admin"]
    old=db.one("SELECT contrasena_hash FROM usuarios WHERE id_usuario=%s",(uid,))["contrasena_hash"]
    form=dict(nombre_usuario="admin",primer_nombre="Nuevo",primer_apellido="Nombre",id_rol=1)
    catalogs.save_record("usuarios",form,uid)
    assert db.one("SELECT contrasena_hash FROM usuarios WHERE id_usuario=%s",(uid,))["contrasena_hash"]==old
    with pytest.raises(BusinessError):catalogs.set_active("usuarios",uid,False,uid)
    catalogs.save_record("usuarios",dict(form,password="OtraClave987",password_confirm="OtraClave987"),uid)
    assert authenticate("admin","OtraClave987")


def test_habitacion_duplicada_y_actualizacion(seeded):
    h=dict(numero_habitacion="T101",id_tipo_habitacion=seeded["roomtype"],capacidad=3,precio_noche="110.50",id_estado_habitacion=1)
    with pytest.raises(BusinessError):catalogs.save_record("habitaciones",h)
    catalogs.save_record("habitaciones",h,seeded["rooms"][0])
    rid=book(seeded,cantidad_huespedes=3)
    assert db.one("SELECT tarifa_noche FROM detalle_reserva WHERE id_reserva=%s",(rid,))["tarifa_noche"]==Decimal("110.50")


@pytest.mark.parametrize("changes",[{"cantidad_huespedes":3},{"cantidad_huespedes":0},{"descuento":"201"},{"descuento":"0.001"},{"descuento":"-1"},{"id_estado_reserva":4},{"id_cliente":999999},{"id_habitacion":999999},{"fecha_salida":"2020-01-01"}])
def test_reserva_invalida_no_deja_cabecera(seeded,changes):
    with pytest.raises(BusinessError):book(seeded,**changes)
    assert db.one("SELECT COUNT(*) AS n FROM reservas")["n"]==0


def test_reserva_solapada_contigua_y_capacidad(seeded):
    first=book(seeded)
    assert db.one("SELECT total FROM reservas WHERE id_reserva=%s",(first,))["total"]==Decimal("204.00")
    with pytest.raises(BusinessError):book(seeded)
    rooms=stays.available_rooms(seeded["booking"]["fecha_entrada"],seeded["booking"]["fecha_salida"],2)
    assert [r["id_habitacion"] for r in rooms]==[seeded["rooms"][1]]
    assert not stays.available_rooms(seeded["booking"]["fecha_entrada"],seeded["booking"]["fecha_salida"],3)
    book(seeded,fecha_entrada=seeded["booking"]["fecha_salida"],fecha_salida=(seeded["today"]+timedelta(days=3)).isoformat())


def test_mantenimiento_e_inactivos(seeded):
    with db.transaction() as cn:db.update(cn,"habitaciones","id_habitacion",seeded["rooms"][0],{"id_estado_habitacion":4})
    with pytest.raises(BusinessError):book(seeded)
    catalogs.set_active("habitaciones",seeded["rooms"][0],False,seeded["users"]["admin"])
    with pytest.raises(BusinessError):book(seeded)
    assert reports.dashboard()["total_habitaciones"]==1
    assert sum(r["cantidad"] for r in reports.room_summary())==1
    assert len(reports.room_summary())==4


def test_cancelacion_y_auditoria(seeded):
    rid=book(seeded,id_estado_reserva=1)
    stays.transition(rid,"confirmar",seeded["users"]["admin"])
    with pytest.raises(BusinessError):stays.transition(rid,"confirmar",seeded["users"]["admin"])
    stays.transition(rid,"cancelar",seeded["users"]["admin"])
    assert db.one("SELECT id_estado_reserva FROM reservas WHERE id_reserva=%s",(rid,))["id_estado_reserva"]==3
    assert db.one("SELECT COUNT(*) AS n FROM auditoria WHERE id_registro_afectado=%s",(rid,))["n"]==1
    book(seeded)


@pytest.mark.parametrize("movement",["pago","servicio"])
def test_cancelacion_con_movimientos_rechazada(seeded,movement):
    rid=book(seeded)
    if movement=="pago":stays.add_payment(dict(id_reserva=rid,id_metodo_pago=1,monto="10"),seeded["users"]["admin"])
    else:stays.add_consumption(dict(id_reserva=rid,id_servicio=seeded["service"],cantidad=1))
    with pytest.raises(BusinessError):stays.transition(rid,"cancelar",seeded["users"]["admin"])


def test_flujo_completo_y_comprobante(seeded):
    actor=seeded["users"]["admin"];rid=book(seeded)
    assert len(stays.list_reservations("checkin"))==1
    with pytest.raises(BusinessError):stays.receipt(rid)
    stays.transition(rid,"checkin",actor)
    with pytest.raises(BusinessError):stays.transition(rid,"checkin",actor)
    assert db.one("SELECT id_estado_habitacion FROM habitaciones WHERE id_habitacion=%s",(seeded["rooms"][0],))["id_estado_habitacion"]==3
    stays.add_consumption(dict(id_reserva=rid,id_servicio=seeded["service"],cantidad=2))
    with pytest.raises(BusinessError):stays.transition(rid,"checkout",actor)
    stays.add_payment(dict(id_reserva=rid,id_metodo_pago=1,monto="100"),actor)
    with pytest.raises(BusinessError):stays.transition(rid,"checkout",actor)
    stays.add_payment(dict(id_reserva=rid,id_metodo_pago=1,monto="125.40"),actor)
    stays.transition(rid,"checkout",actor)
    r,rooms,services,payments=stays.receipt(rid)
    assert (r["subtotal"],r["impuestos"],r["descuento"],r["total"],r["saldo_neto"])==(Decimal("220"),Decimal("15.40"),Decimal("10"),Decimal("225.40"),Decimal("0"))
    assert r["total_hospedaje"]==200 and r["total_servicios"]==20
    assert len(payments)==2 and len(rooms)==1 and len(services)==1
    assert db.one("SELECT id_estado_habitacion FROM habitaciones WHERE id_habitacion=%s",(seeded["rooms"][0],))["id_estado_habitacion"]==1
    with pytest.raises(BusinessError):stays.add_consumption(dict(id_reserva=rid,id_servicio=seeded["service"],cantidad=1))
    with pytest.raises(BusinessError):stays.add_payment(dict(id_reserva=rid,id_metodo_pago=1,monto="1",justificacion_excedente="Test"),actor)
    with pytest.raises(BusinessError):stays.transition(rid,"checkout",actor)


def test_checkin_anticipado_y_checkout_sin_checkin(seeded):
    rid=book(seeded,fecha_entrada=(seeded["today"]+timedelta(days=1)).isoformat(),fecha_salida=(seeded["today"]+timedelta(days=3)).isoformat())
    with pytest.raises(BusinessError):stays.transition(rid,"checkin",seeded["users"]["admin"])
    stays.add_payment(dict(id_reserva=rid,id_metodo_pago=1,monto="204"),seeded["users"]["admin"])
    with pytest.raises(BusinessError):stays.transition(rid,"checkout",seeded["users"]["admin"])


def test_excedente_y_saldos_no_compensados(seeded):
    rid=book(seeded)
    with pytest.raises(BusinessError):stays.add_payment(dict(id_reserva=rid,id_metodo_pago=1,monto="300"),seeded["users"]["admin"])
    stays.add_payment(dict(id_reserva=rid,id_metodo_pago=1,monto="300",justificacion_excedente="Pago autorizado de prueba"),seeded["users"]["admin"])
    book(seeded,id_habitacion=seeded["rooms"][1])
    rows,summary=reports.income_report(str(seeded["today"]),str(seeded["today"]))
    assert summary["saldos_pendientes"]==Decimal("204.00")
    assert summary["pagos_recibidos"]==300 and rows[0]["ingresos"]==300
    assert reports.dashboard()["ingreso_dia"]==300
    assert reports.dashboard()["ingreso_semana"]==300
    assert reports.dashboard()["ingreso_mes"]==300


def test_ocupacion_noches_e_historial(seeded):
    book(seeded)
    start=str(seeded["today"]);end=str(seeded["today"]+timedelta(days=1))
    result=reports.occupancy(start,end)
    assert result["noches_ocupadas"]==2 and result["noches_disponibles"]==4
    assert result["porcentaje_ocupacion"]==50
    assert len(reports.booking_report({"cliente":"CED-8-123"},history=True))==1
    assert not reports.booking_report({"habitacion":"inexistente"})
    assert reports.occupancy(str(seeded["today"]+timedelta(days=2)),str(seeded["today"]+timedelta(days=2)))["noches_ocupadas"]==0
    catalogs.set_active("habitaciones",seeded["rooms"][1],False,seeded["users"]["admin"])
    assert reports.occupancy(start,end)["porcentaje_ocupacion"]==100
    catalogs.set_active("habitaciones",seeded["rooms"][0],False,seeded["users"]["admin"])
    assert reports.occupancy(start,end)["porcentaje_ocupacion"]==0


def test_altas_concurrentes_solo_una_gana(app,seeded):
    barrier=Barrier(2)
    def worker():
        with app.app_context():
            barrier.wait(timeout=10)
            try:return book(seeded)
            except BusinessError:return None
    with ThreadPoolExecutor(max_workers=2) as pool:
        result=list(pool.map(lambda _:worker(),range(2)))
    assert sum(r is not None for r in result)==1
    assert db.one("SELECT COUNT(*) AS n FROM reservas")["n"]==1


def test_pagos_concurrentes_no_cobran_doble(app,seeded):
    rid=book(seeded); barrier=Barrier(2)
    def worker():
        with app.app_context():
            barrier.wait(timeout=10)
            try:
                stays.add_payment(dict(id_reserva=rid,id_metodo_pago=1,monto="204"),seeded["users"]["admin"])
                return True
            except BusinessError:return False
    with ThreadPoolExecutor(max_workers=2) as pool:
        result=list(pool.map(lambda _:worker(),range(2)))
    assert sum(result)==1
    assert db.one("SELECT SUM(monto) AS total FROM pagos WHERE id_reserva=%s",(rid,))["total"]==204


def test_cancelacion_y_consumo_concurrentes(app,seeded):
    rid=book(seeded); barrier=Barrier(2)
    def worker(action):
        with app.app_context():
            barrier.wait(timeout=10)
            try:
                if action=="cancelar":stays.transition(rid,"cancelar",seeded["users"]["admin"])
                else:stays.add_consumption(dict(id_reserva=rid,id_servicio=seeded["service"],cantidad=1))
                return True
            except BusinessError:return False
    with ThreadPoolExecutor(max_workers=2) as pool:
        result=list(pool.map(worker,["cancelar","consumir"]))
    assert sum(result)==1
    row=db.one("SELECT id_estado_reserva FROM reservas WHERE id_reserva=%s",(rid,))
    count=db.one("SELECT COUNT(*) AS n FROM detalle_servicios WHERE id_reserva=%s",(rid,))["n"]
    assert (row["id_estado_reserva"]==3 and count==0) or (row["id_estado_reserva"]==2 and count==1)


def test_servicio_edicion_baja_reactivacion_y_precio_vigente(seeded):
    service=seeded["service"]
    with pytest.raises(BusinessError):catalogs.save_record("servicios",dict(nombre_servicio="Desayuno",precio="10"))
    catalogs.save_record("servicios",dict(nombre_servicio="Desayuno",descripcion="Nuevo precio",precio="12.50"),service)
    rid=book(seeded)
    catalogs.set_active("servicios",service,False,seeded["users"]["admin"])
    with pytest.raises(BusinessError):stays.add_consumption(dict(id_reserva=rid,id_servicio=service,cantidad=1))
    catalogs.set_active("servicios",service,True,seeded["users"]["admin"])
    stays.add_consumption(dict(id_reserva=rid,id_servicio=service,cantidad=2))
    assert stays.consumptions(rid)[0]["subtotal"]==25
