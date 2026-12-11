import pytest
from hotel import db
from hotel import reservations as stays
from hotel.catalogs import set_active


@pytest.mark.parametrize("url",["/","/clientes","/habitaciones","/servicios","/usuarios","/reservas","/checkin","/checkout","/pagos","/consumos","/reportes","/reportes?tipo=reservas","/reportes?tipo=historial","/reportes?tipo=ingresos","/reportes?tipo=ocupacion"])
def test_paginas_renderizan(browser,url):
    response=browser.get(url)
    assert response.status_code==200,response.get_data(as_text=True)
    assert b"SistemaHotel" in response.data


def test_login_csrf_logout_y_autorizacion(app,seeded):
    client=app.test_client()
    assert client.get("/").status_code==302
    assert client.get("/login").status_code==200
    assert client.post("/login",data={"usuario":"admin","password":"ClavePrueba987"}).status_code==400
    with client.session_transaction() as s: token=s["csrf"]
    assert client.post("/login",data={"csrf_token":token,"usuario":"admin","password":"mala"}).status_code==400
    response=client.post("/login",data={"csrf_token":token,"usuario":"admin","password":"ClavePrueba987"})
    assert response.status_code==302
    assert client.get("/").status_code==200
    with client.session_transaction() as s:new_token=s["csrf"]
    assert new_token!=token
    assert client.post("/logout",data={"csrf_token":new_token}).status_code==302
    assert client.get("/").status_code==302


@pytest.mark.parametrize("url",["/clientes","/habitaciones","/servicios","/reservas","/pagos","/consumos"])
def test_supervisor_no_escribe(browser,seeded,url):
    with browser.session_transaction() as s:s["user_id"]=seeded["users"]["supervisor"]
    assert browser.get(url).status_code==200
    assert browser.post(url,data={"csrf_token":"token-prueba","action":"guardar"}).status_code==403
    assert browser.post("/reservas/1/cancelar",data={"csrf_token":"token-prueba"}).status_code==403


def test_roles_y_revocacion(browser,seeded):
    with browser.session_transaction() as s:s["user_id"]=seeded["users"]["recepcion"]
    assert browser.get("/reportes").status_code==403
    assert browser.get("/usuarios").status_code==403
    assert browser.get("/checkin").status_code==200
    set_active("usuarios",seeded["users"]["recepcion"],False,seeded["users"]["admin"])
    assert browser.get("/").status_code==302


def test_formulario_cliente_xss_y_direccion(browser,seeded):
    form=dict(seeded["client_form"],id=seeded["client"],action="guardar",csrf_token="token-prueba",direccion='<script>alert("x")</script>')
    assert browser.post("/clientes",data=form).status_code==302
    page=browser.get("/clientes?editar="+str(seeded["client"]))
    assert b"&lt;script&gt;" in page.data
    assert b'<script>alert("x")</script>' not in page.data
    assert "nacionalidad" not in page.get_data(as_text=True).lower()


def test_formulario_reserva_y_comprobante(browser,seeded):
    query={"buscar":"1",**seeded["booking"]}
    page=browser.get("/reservas",query_string=query)
    assert page.status_code==200 and b'id="booking-form"' in page.data
    assert browser.post("/reservas",data=dict(seeded["booking"],csrf_token="token-prueba")).status_code==302
    rid=db.one("SELECT MAX(id_reserva) AS id FROM reservas")["id"]
    assert browser.post(f"/reservas/{rid}/checkin",data={"csrf_token":"token-prueba"}).status_code==302
    assert browser.post("/consumos",data=dict(id_reserva=rid,id_servicio=seeded["service"],cantidad=2,csrf_token="token-prueba")).status_code==302
    assert browser.post("/pagos",data=dict(id_reserva=rid,id_metodo_pago=1,monto="225.40",csrf_token="token-prueba")).status_code==302
    result=browser.post(f"/reservas/{rid}/checkout",data={"csrf_token":"token-prueba"},follow_redirects=True)
    assert result.status_code==200
    html=result.get_data(as_text=True)
    assert "225.40" in html and "15.40" in html and "Descuento" in html


def test_reportes_filtrados_y_rango_invalido(browser,seeded):
    stays.register(seeded["booking"],seeded["users"]["admin"])
    for kind in ("ingresos","ocupacion"):
        response=browser.get("/reportes",query_string=dict(tipo=kind,desde=str(seeded["today"]),hasta=str(seeded["today"])))
        assert response.status_code==200
    assert browser.get("/reportes?tipo=ocupacion&desde=2026-01-01&hasta=2027-01-02").status_code==400
    assert browser.get("/reservas?buscar=1&fecha_entrada=mala&fecha_salida=2026-01-01").status_code==400


def test_rutas_heredadas_y_cabeceras(browser):
    assert browser.get("/Paginas/Clientes.aspx").location.endswith("/clientes")
    assert browser.get("/Default.aspx").location.endswith("/")
    response=browser.get("/")
    assert response.headers["X-Frame-Options"]=="DENY"
    assert response.headers["Cache-Control"]=="no-store"
    assert browser.get("/inexistente").status_code==404


def test_csrf_unicode_es_error_controlado(browser):
    assert browser.post("/clientes",data={"csrf_token":"token-inválido"}).status_code==400
