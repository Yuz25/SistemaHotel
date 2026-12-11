"""Hash PBKDF2 compatible con Rfc2898DeriveBytes de la aplicación VB."""
import base64
import hashlib
import hmac
import secrets
from functools import wraps
from flask import abort, g, redirect, session, url_for
from . import db

ROLES = {"Administrador", "Recepcionista", "Supervisor"}
MANAGERS = {"Administrador", "Recepcionista"}


def hash_password(password):
    salt = secrets.token_bytes(16)
    derived = hashlib.pbkdf2_hmac("sha1", password.encode("utf-8"), salt, 100000, 32)
    return base64.b64encode(salt).decode() + ":" + base64.b64encode(derived).decode()


def verify_password(password, stored):
    try:
        salt64, hash64 = stored.split(":")
        salt = base64.b64decode(salt64, validate=True)
        expected = base64.b64decode(hash64, validate=True)
        if len(salt) != 16 or len(expected) != 32:
            return False
        actual = hashlib.pbkdf2_hmac("sha1", password.encode("utf-8"), salt, 100000, 32)
        return hmac.compare_digest(actual, expected)
    except (ValueError, TypeError, AttributeError):
        return False


def user_by_id(user_id):
    return db.one("""SELECT u.id_usuario,u.nombre_usuario,u.primer_nombre,u.primer_apellido,
        u.id_rol,r.nombre_rol FROM usuarios u JOIN roles r ON r.id_rol=u.id_rol
        WHERE u.id_usuario=%s AND u.activo=1""", (user_id,))


def authenticate(username, password):
    user = db.one("""SELECT u.*,r.nombre_rol FROM usuarios u JOIN roles r ON r.id_rol=u.id_rol
        WHERE u.nombre_usuario=%s AND u.activo=1""", (username.strip(),))
    if not user or not verify_password(password, user["contrasena_hash"]):
        return None
    with db.transaction() as cn:
        db.execute(cn, "UPDATE usuarios SET ultimo_acceso=NOW() WHERE id_usuario=%s", (user["id_usuario"],))
    return user


def allowed_write(module):
    return bool(g.user and (g.user["nombre_rol"] == "Administrador" if module == "usuarios"
                           else g.user["nombre_rol"] in MANAGERS))


def require_roles(*roles):
    def decorate(fn):
        @wraps(fn)
        def wrapped(*args, **kwargs):
            if not g.user:
                return redirect(url_for("web.login"))
            if g.user["nombre_rol"] not in roles:
                abort(403)
            return fn(*args, **kwargs)
        return wrapped
    return decorate


def csrf_token():
    if "csrf" not in session:
        session["csrf"] = secrets.token_urlsafe(32)
    return session["csrf"]
