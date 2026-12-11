from datetime import timedelta, datetime, timezone
from functools import wraps
import pymysql
from flask import Blueprint, abort, flash, g, redirect, render_template, request, session, url_for
from . import catalogs as masters, reservations as stays, reports
from .security import ROLES, MANAGERS, authenticate, require_roles, allowed_write
from .validation import BusinessError, integer

web = Blueprint("web",__name__)


def perform(operation):
    """Errores de validación mantienen el formulario; fallos de conexión llegan al manejador 503."""
    try:
        return True, operation()
    except BusinessError as error:
        flash(str(error),"error")
    except (pymysql.IntegrityError,pymysql.DataError):
        flash("Los datos contienen un duplicado, una referencia inválida o un valor fuera de rango.","error")
    except pymysql.OperationalError as error:
        if error.args[0] not in (1213,1205,1644):
            raise
        flash("No se pudo guardar: los datos cambiaron o entraron en conflicto con otra operación. Consulte nuevamente.","error")
    return False,None


@web.route("/login",methods=["GET","POST"])
def login():
    if request.method=="POST":
        user=authenticate(request.form.get("usuario",""),request.form.get("password",""))
        if user and user["nombre_rol"] in ROLES:
            session.clear()
            session["user_id"]=user["id_usuario"]
            session.permanent=True
            return redirect(url_for("web.dashboard"))
        flash("Usuario o contraseña incorrectos, o cuenta inactiva.","error")
        return render_template("login.html",title="Iniciar sesión"),400
    return render_template("login.html",title="Iniciar sesión")


@web.post("/logout")
def logout():
    session.clear()
    return redirect(url_for("web.login"))


@web.get("/")
@require_roles(*ROLES)
def dashboard():
    return render_template("dashboard.html",title="Panel de control",metrics=reports.dashboard())


@web.route("/<module>",methods=["GET","POST"])
@require_roles(*ROLES)
def catalog(module):
    if module not in masters.CATALOGS:
        abort(404)
    if module=="usuarios" and g.user["nombre_rol"]!="Administrador":
        abort(403)
    spec=masters.CATALOGS[module]
    record_id=request.args.get("editar",type=int)
    form=masters.get_record(module,record_id) if record_id else {}
    if record_id and not form:
        abort(404)
    status=200
    if request.method=="POST":
        if not allowed_write(module):
            abort(403)
        def mutation():
            action=request.form.get("action")
            record=request.form.get("id","")
            rid=integer(record) if record else None
            if action in ("desactivar","reactivar"):
                if not rid:
                    raise BusinessError("Debe seleccionar un registro.")
                masters.set_active(module,rid,action=="reactivar",g.user["id_usuario"])
            elif action=="guardar":
                masters.save_record(module,request.form,rid)
            else:
                raise BusinessError("Operación desconocida.")
        ok,_=perform(mutation)
        if ok:
            flash("Datos guardados correctamente.","success")
            return redirect(url_for("web.catalog",module=module))
        form=request.form.to_dict()
        # No devolver contraseñas al documento HTML.
        form.pop("password",None); form.pop("password_confirm",None)
        record_id=request.form.get("id",type=int)
        status=400
    choices={f.name:masters.options(f.catalog) for f in spec.fields if f.catalog}
    inactive=request.args.get("inactivos")=="1"
    rows=masters.list_records(module,request.args.get("q",""),not inactive)
    return render_template("catalog.html",title=spec.title,module=module,spec=spec,rows=rows,
        form=form,record_id=record_id,choices=choices,inactive=inactive),status


@web.route("/reservas",methods=["GET","POST"])
@require_roles(*ROLES)
def reservations():
    today=datetime.now(timezone(timedelta(hours=-5))).date()
    form=dict(fecha_entrada=today.isoformat(),fecha_salida=(today+timedelta(days=1)).isoformat(),
        cantidad_huespedes="1",descuento="0.00",id_estado_reserva="1")
    form.update(request.args if request.method=="GET" else request.form)
    status=200
    if request.method=="POST":
        if not allowed_write("reservas"):
            abort(403)
        ok,result=perform(lambda:stays.register(request.form,g.user["id_usuario"]))
        if ok:
            flash(f"Reserva #{result} registrada correctamente.","success")
            return redirect(url_for("web.reservations"))
        status=400
    available=[]
    if request.method=="POST" or request.args.get("buscar"):
        ok,available=perform(lambda:stays.available_rooms(form.get("fecha_entrada"),form.get("fecha_salida"),form.get("cantidad_huespedes")))
        if not ok:
            available=[];status=400
    return render_template("reservations.html",title="Reservas",form=form,available=available,
       clients=masters.list_records("clientes"),rows=stays.list_reservations(query=request.args.get("q",""))),status


@web.post("/reservas/<int:record_id>/<action>")
@require_roles(*MANAGERS)
def reservation_action(record_id,action):
    if action not in ("confirmar","cancelar","checkin","checkout"):
        abort(404)
    ok,_=perform(lambda:stays.transition(record_id,action,g.user["id_usuario"]))
    if ok:
        flash("Operación realizada correctamente.","success")
        if action=="checkout":
            return redirect(url_for("web.receipt",record_id=record_id))
    target="web."+action if action in ("checkin","checkout") else "web.reservations"
    return redirect(url_for(target))


@web.get("/checkin")
@require_roles(*MANAGERS)
def checkin():
    return render_template("stay.html",title="Check-in",mode="checkin",rows=stays.list_reservations("checkin"))


@web.get("/checkout")
@require_roles(*MANAGERS)
def checkout():
    return render_template("stay.html",title="Check-out",mode="checkout",rows=stays.list_reservations("checkout"))


@web.route("/pagos",methods=["GET","POST"])
@require_roles(*ROLES)
def payments():
    status=200
    if request.method=="POST":
        if not allowed_write("pagos"):
            abort(403)
        ok,_=perform(lambda:stays.add_payment(request.form,g.user["id_usuario"]))
        if ok:
            flash("Pago registrado correctamente.","success")
            return redirect(url_for("web.payments",idReserva=request.form.get("id_reserva")))
        status=400
    form=request.form if request.method=="POST" else {"id_reserva":request.args.get("idReserva","")}
    return render_template("payments.html",title="Pagos",form=form,
        reservations=stays.list_reservations("open"),methods=masters.options("metodos_pago"),
        rows=stays.payments(request.args.get("q",""))),status


@web.route("/consumos",methods=["GET","POST"])
@require_roles(*ROLES)
def consumptions():
    status=200
    if request.method=="POST":
        if not allowed_write("servicios"):
            abort(403)
        ok,_=perform(lambda:stays.add_consumption(request.form))
        if ok:
            flash("Consumo registrado y total actualizado.","success")
            return redirect(url_for("web.consumptions"))
        status=400
    return render_template("consumptions.html",title="Consumos de servicios",form=request.form,
        reservations=stays.list_reservations("open"),services=masters.list_records("servicios"),rows=stays.consumptions()),status


@web.get("/comprobante/<int:record_id>")
@require_roles(*ROLES)
def receipt(record_id):
    try:
        row,rooms,services,payments=stays.receipt(record_id)
    except BusinessError as error:
        return render_template("error.html",title="Comprobante no disponible",message=str(error)),404
    return render_template("receipt.html",title=f"Comprobante #{record_id}",r=row,rooms=rooms,services=services,payments=payments)


@web.get("/reportes")
@require_roles("Administrador","Supervisor")
def report():
    kind=request.args.get("tipo","habitaciones")
    if kind not in ("habitaciones","reservas","ingresos","ocupacion","historial"):
        abort(404)
    rows,summary=[],{}
    columns=[]
    ok=True
    if kind=="habitaciones":
        rows=reports.room_summary();columns=[("nombre_estado","Estado"),("cantidad","Habitaciones activas")]
    elif kind in ("reservas","historial"):
        ok,rows=perform(lambda:reports.booking_report(request.args,history=kind=="historial"))
        columns=[("id_reserva","Reserva"),("cliente","Cliente"),("habitaciones","Habitación"),
            ("fecha_entrada","Entrada"),("fecha_salida","Salida"),("estado_reserva","Estado"),
            ("total","Total"),("total_pagado","Pagado"),("saldo_pendiente","Saldo")]
    elif request.args.get("desde") or request.args.get("hasta"):
        if kind=="ingresos":
            ok,result=perform(lambda:reports.income_report(request.args.get("desde"),request.args.get("hasta")))
            if ok: rows,summary=result
            columns=[("fecha","Fecha"),("pagos_recibidos","Número de pagos"),("ingresos","Ingresos")]
        else:
            ok,summary=perform(lambda:reports.occupancy(request.args.get("desde"),request.args.get("hasta")))
    return render_template("reports.html",title="Reportes",kind=kind,rows=rows or [],summary=summary or {},
        columns=columns,states=masters.options("estados_reserva")),200 if ok else 400


@web.get("/Default.aspx")
@web.get("/Default")
def old_default():
    return redirect(url_for("web.dashboard"))


@web.get("/Paginas/<page>")
def old_page(page):
    name=page.removesuffix(".aspx").lower()
    if name=="comprobante":
        rid=request.args.get("idReserva",type=int)
        if not rid: abort(404)
        return redirect(url_for("web.receipt",record_id=rid))
    routes={"login":"login","reservas":"reservations","pagos":"payments","servicios":"catalog",
        "reportes":"report","checkin":"checkin","checkout":"checkout","clientes":"catalog","habitaciones":"catalog","usuarios":"catalog"}
    if name not in routes: abort(404)
    options={"module":name} if routes[name]=="catalog" else {}
    if name=="pagos" and request.args.get("idReserva"):
        options["idReserva"]=request.args["idReserva"]
    return redirect(url_for("web."+routes[name],**options))
