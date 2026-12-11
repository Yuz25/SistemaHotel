import os
from datetime import timedelta
import pytest
from hotel import create_app, db
from hotel.catalogs import save_record
from hotel.cli import initialize_database


@pytest.fixture(scope="session")
def app():
    name=os.environ.get("HOTEL_TEST_DB","")
    if not name.startswith("sistema_hotelero_python_test_"):
        pytest.skip("Use tools/test_python.py: solo bases temporales con prefijo seguro.")
    app=create_app(dict(TESTING=True,SECRET_KEY="solo-pruebas",DB_HOST="127.0.0.1",DB_PORT=int(os.environ["HOTEL_TEST_PORT"]),
        DB_NAME=name,DB_USER="root",DB_PASSWORD=""))
    with app.app_context():
        initialize_database()
    return app


@pytest.fixture
def seeded(app):
    with app.app_context():
        assert app.config["DB_NAME"].startswith("sistema_hotelero_python_test_")
        with db.transaction() as cn:
            for table in ("auditoria","pagos","detalle_servicios","detalle_reserva","reservas","habitaciones","clientes","usuarios","servicios"):
                db.execute(cn,f"DELETE FROM `{table}`")
        users={}
        for name,role in (("admin",1),("recepcion",2),("supervisor",3)):
            users[name]=save_record("usuarios",dict(nombre_usuario=name,primer_nombre="Usuario",primer_apellido="Prueba",id_rol=role,password="ClavePrueba987",password_confirm="ClavePrueba987"))
        country=db.one("SELECT MIN(id_pais) AS id FROM pais")["id"]
        roomtype=db.one("SELECT MIN(id_tipo_habitacion) AS id FROM tipos_habitacion")["id"]
        client_form=dict(nombre="Ana",apellido="Prueba",documento_identidad="CED-8-123-456",id_pais=country,
             telefono="6000-1234",correo_electronico="ana@example.test",direccion="Dirección de prueba")
        client=save_record("clientes",client_form)
        rooms=[]
        for number in ("T101","T102"):
            rooms.append(save_record("habitaciones",dict(numero_habitacion=number,id_tipo_habitacion=roomtype,
                capacidad=2,precio_noche="100.00",id_estado_habitacion=1,descripcion="Habitación sintética")))
        service=save_record("servicios",dict(nombre_servicio="Desayuno",precio="10.00",descripcion="Consumo sintético"))
        today=db.one("SELECT CURDATE() AS day")["day"]
        booking=dict(id_cliente=client,id_habitacion=rooms[0],fecha_entrada=today.isoformat(),
            fecha_salida=(today+timedelta(days=2)).isoformat(),cantidad_huespedes=2,id_estado_reserva=2,descuento="10.00",observaciones="Prueba")
        yield dict(users=users,country=country,roomtype=roomtype,client=client,client_form=client_form,
                   rooms=rooms,service=service,today=today,booking=booking)


@pytest.fixture
def browser(app,seeded):
    client=app.test_client()
    with client.session_transaction() as session:
        session["user_id"]=seeded["users"]["admin"]
        session["csrf"]="token-prueba"
    return client
