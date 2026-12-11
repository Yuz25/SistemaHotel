import hmac
import json
import logging
import os
from pathlib import Path
import secrets
from datetime import timedelta
from decimal import Decimal
from datetime import timezone
from datetime import datetime
import pymysql
from flask import Flask, abort, g, request, session, render_template
from .security import csrf_token, user_by_id, allowed_write


def create_app(test_config=None):
    root = Path(__file__).resolve().parent.parent
    app = Flask(__name__,instance_path=str(root/"instance"))
    app.config.from_mapping(DB_HOST="127.0.0.1",DB_PORT=3306,DB_NAME="sistema_hotelero",DB_USER="root",DB_PASSWORD="",
        SESSION_COOKIE_HTTPONLY=True,SESSION_COOKIE_SAMESITE="Lax",SESSION_COOKIE_SECURE=False,
        PERMANENT_SESSION_LIFETIME=timedelta(hours=8),MAX_CONTENT_LENGTH=1024*1024)
    config = root/"instance"/"config.json"
    if config.exists():
        app.config.update(json.loads(config.read_text(encoding="utf-8-sig")))
    for key in ("DB_HOST","DB_PORT","DB_NAME","DB_USER","DB_PASSWORD","SECRET_KEY"):
        if "HOTEL_"+key in os.environ:
            app.config[key] = os.environ["HOTEL_"+key]
    if test_config:
        app.config.update(test_config)
    if not app.config.get("SECRET_KEY"):
        keyfile = root/"instance"/"secret.key"
        keyfile.parent.mkdir(exist_ok=True)
        try:
            with keyfile.open("x",encoding="ascii") as handle:
                handle.write(secrets.token_hex(32))
        except FileExistsError:
            pass
        app.config["SECRET_KEY"] = keyfile.read_text(encoding="ascii").strip()
    # Importar después de construir la aplicación evita ciclos.
    from .views import web
    from .cli import register_cli
    app.jinja_env.globals["csrf_token"] = csrf_token
    app.register_blueprint(web)
    register_cli(app)

    @app.before_request
    def load_session():
        g.user = None
        if request.endpoint == "static":
            return
        if request.method == "POST":
            expected, supplied = session.get("csrf", ""), request.form.get("csrf_token", "")
            if not expected or not hmac.compare_digest(expected.encode("utf-8"), supplied.encode("utf-8")):
                abort(400,description="El formulario venció o no es válido. Recargue la página e intente nuevamente.")
        if session.get("user_id"):
            g.user = user_by_id(session["user_id"])
            if not g.user:
                session.clear()

    @app.after_request
    def headers(response):
        response.headers["X-Content-Type-Options"]="nosniff"
        response.headers["X-Frame-Options"]="DENY"
        response.headers["Referrer-Policy"]="same-origin"
        response.headers["Content-Security-Policy"]="default-src 'self'; style-src 'self'; script-src 'self'; img-src 'self' data:; form-action 'self'; frame-ancestors 'none'"
        if request.endpoint != "static":
            response.headers["Cache-Control"]="no-store"
        return response

    @app.context_processor
    def helpers():
        return dict(csrf_token=csrf_token,can_write=allowed_write,
                    today=datetime.now(timezone(timedelta(hours=-5))).date())

    @app.template_filter("money")
    def currency(value):
        return f"B/. {Decimal(value or 0):,.2f}"

    @app.template_filter("display")
    def display(value):
        if value is None:
            return "—"
        if isinstance(value,Decimal):
            return currency(value)
        return str(value)

    @app.errorhandler(pymysql.MySQLError)
    def database_error(error):
        app.logger.exception("Error de base de datos")
        return render_template("error.html",title="Base de datos no disponible",message="No se pudo completar la operación. Compruebe MariaDB y la configuración de conexión; consulte el registro del servidor."),503

    @app.errorhandler(400)
    @app.errorhandler(403)
    @app.errorhandler(404)
    def http_error(error):
        messages={403:"Su rol no tiene permiso para esta operación.",404:"La página o el registro no existe."}
        return render_template("error.html",title=f"Error {error.code}",message=messages.get(error.code,error.description)),error.code

    @app.errorhandler(500)
    def unexpected(error):
        return render_template("error.html",title="No se pudo completar la operación",message="Ocurrió un error interno. Consulte el registro del servidor."),500
    return app
