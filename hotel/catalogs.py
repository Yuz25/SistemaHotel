"""Maestros: definición de campos, validación de negocio y persistencia."""
from dataclasses import dataclass
import re
from . import db
from .security import hash_password
from .validation import BusinessError, text, integer, money, email


@dataclass(frozen=True)
class Field:
    name: str
    label: str
    kind: str = "text"
    required: bool = False
    maximum: int = 255
    catalog: str = ""


@dataclass(frozen=True)
class Catalog:
    title: str
    pk: str
    fields: tuple
    display: tuple
    query: str
    search: tuple


CATALOGS = {
    "clientes": Catalog("Clientes", "id_cliente", (
        Field("nombre", "Nombre", required=True, maximum=15),
        Field("apellido", "Apellido", required=True, maximum=20),
        Field("documento_identidad", "Documento (CED- o PAS-)", required=True, maximum=24),
        Field("id_pais", "País", "select", True, catalog="pais"),
        Field("telefono", "Teléfono", maximum=15),
        Field("correo_electronico", "Correo", "email", maximum=60),
        Field("direccion", "Dirección", "textarea", maximum=100)),
        (("id_cliente","ID"),("nombre","Nombre"),("apellido","Apellido"),
         ("documento_identidad","Documento"),("nombre_pais","País"),("telefono","Teléfono"),
         ("correo_electronico","Correo"),("direccion","Dirección")),
        "SELECT t.*,p.nombre AS nombre_pais FROM clientes t LEFT JOIN pais p ON p.id_pais=t.id_pais",
        ("t.nombre","t.apellido","t.documento_identidad","t.correo_electronico","p.nombre")),
    "habitaciones": Catalog("Habitaciones", "id_habitacion", (
        Field("numero_habitacion", "Número", required=True, maximum=10),
        Field("id_tipo_habitacion", "Tipo", "select", True, catalog="tipos_habitacion"),
        Field("capacidad", "Capacidad", "number", True),
        Field("precio_noche", "Precio por noche", "money", True),
        Field("id_estado_habitacion", "Estado", "select", True, catalog="estados_habitacion"),
        Field("descripcion", "Descripción", "textarea")),
        (("numero_habitacion","Número"),("nombre_tipo","Tipo"),("capacidad","Capacidad"),
         ("precio_noche","Precio por noche"),("nombre_estado","Estado"),("descripcion","Descripción")),
        "SELECT t.*,th.nombre_tipo,eh.nombre_estado FROM habitaciones t JOIN tipos_habitacion th ON th.id_tipo_habitacion=t.id_tipo_habitacion JOIN estados_habitacion eh ON eh.id_estado_habitacion=t.id_estado_habitacion",
        ("t.numero_habitacion","th.nombre_tipo","eh.nombre_estado","t.descripcion")),
    "servicios": Catalog("Servicios", "id_servicio", (
        Field("nombre_servicio", "Servicio", required=True, maximum=50),
        Field("descripcion", "Descripción", "textarea"), Field("precio", "Precio", "money", True)),
        (("nombre_servicio","Servicio"),("descripcion","Descripción"),("precio","Precio")),
        "SELECT t.* FROM servicios t", ("t.nombre_servicio","t.descripcion")),
    "usuarios": Catalog("Usuarios", "id_usuario", (
        Field("nombre_usuario", "Usuario", required=True, maximum=50),
        Field("primer_nombre", "Primer nombre", required=True, maximum=50),
        Field("segundo_nombre", "Segundo nombre", maximum=50),
        Field("primer_apellido", "Primer apellido", required=True, maximum=50),
        Field("segundo_apellido", "Segundo apellido", maximum=50),
        Field("correo_electronico", "Correo", "email", maximum=100),
        Field("id_rol", "Rol", "select", True, catalog="roles"),
        Field("password", "Contraseña", "password"),
        Field("password_confirm", "Confirmar contraseña", "password")),
        (("nombre_usuario","Usuario"),("primer_nombre","Nombre"),("primer_apellido","Apellido"),
         ("correo_electronico","Correo"),("nombre_rol","Rol"),("ultimo_acceso","Último acceso")),
        "SELECT t.id_usuario,t.nombre_usuario,t.primer_nombre,t.segundo_nombre,t.primer_apellido,t.segundo_apellido,t.correo_electronico,t.id_rol,t.activo,t.ultimo_acceso,r.nombre_rol FROM usuarios t JOIN roles r ON r.id_rol=t.id_rol",
        ("t.nombre_usuario","t.primer_nombre","t.primer_apellido","t.correo_electronico","r.nombre_rol"))
}
OPTIONS = {
    "pais": ("id_pais", "nombre"), "roles": ("id_rol", "nombre_rol"),
    "tipos_habitacion": ("id_tipo_habitacion", "nombre_tipo"),
    "estados_habitacion": ("id_estado_habitacion", "nombre_estado"),
    "estados_reserva": ("id_estado_reserva", "nombre_estado"),
    "metodos_pago": ("id_metodo_pago", "nombre_metodo")
}


def options(table):
    pk, label = OPTIONS[table]
    return db.all_rows(f"SELECT `{pk}` AS id,`{label}` AS label FROM `{table}` ORDER BY `{pk}`")


def list_records(module, query="", active=True):
    spec = CATALOGS[module]
    sql = spec.query + " WHERE t.activo=%s"
    args = [int(active)]
    if query:
        sql += " AND (" + " OR ".join(col + " LIKE %s" for col in spec.search) + ")"
        args += ["%" + query + "%"] * len(spec.search)
    return db.all_rows(sql + f" ORDER BY t.{spec.pk} DESC", args)


def get_record(module, record_id, cn=None):
    spec = CATALOGS[module]
    return db.one(spec.query + f" WHERE t.{spec.pk}=%s", (record_id,), cn)


def save_record(module, form, record_id=None):
    spec = CATALOGS[module]
    data = {}
    for field in spec.fields:
        if field.kind == "password":
            continue
        raw = form.get(field.name, "")
        if field.kind in {"number", "select"}:
            value = integer(raw, field.label)
        elif field.kind == "money":
            value = money(raw, field.label)
        elif field.kind == "email":
            value = email(raw, field.maximum)
        else:
            value = text(raw, field.label, field.maximum, field.required)
            if not value and not field.required:
                value = None
        data[field.name] = value
    if module == "clientes":
        for key in ("nombre", "apellido"):
            if not re.fullmatch(r"[A-Za-zÁÉÍÓÚáéíóúÑñÜü\s]+", data[key]):
                raise BusinessError("Nombre y apellido solo pueden contener letras y espacios.")
        document = data["documento_identidad"]
        if not (re.fullmatch(r"CED-[A-Z0-9-]{4,20}", document) or re.fullmatch(r"PAS-[A-Z0-9]{6,15}", document)):
            raise BusinessError("Documento: CED- seguido de 4–20 letras, números o guiones; PAS- seguido de 6–15 letras o números mayúsculos.")
        phone = data["telefono"]
        if phone and (not re.fullmatch(r"\+?[0-9 ()-]+", phone) or not 7 <= len(re.sub(r"\D", "", phone)) <= 15):
            raise BusinessError("El teléfono debe tener entre 7 y 15 dígitos.")
    if module == "usuarios":
        password, confirmation = form.get("password", ""), form.get("password_confirm", "")
        if not record_id or password or confirmation:
            if len(password) < 6 or len(password) > 255 or password != confirmation:
                raise BusinessError("La contraseña debe tener 6–255 caracteres y coincidir con su confirmación.")
            data["contrasena_hash"] = hash_password(password)
    with db.transaction() as cn:
        if record_id and not get_record(module, record_id, cn):
            raise BusinessError("El registro ya no existe.")
        for field in spec.fields:
            if field.catalog:
                pk, _ = OPTIONS[field.catalog]
                if not db.one(f"SELECT `{pk}` FROM `{field.catalog}` WHERE `{pk}`=%s", (data[field.name],), cn):
                    raise BusinessError(f"{field.label}: opción inexistente.")
        unique = {"clientes":("documento_identidad",), "habitaciones":("numero_habitacion",),
                  "servicios":("nombre_servicio",), "usuarios":("nombre_usuario","correo_electronico")}[module]
        for col in unique:
            if data[col] and db.one(f"SELECT `{spec.pk}` FROM `{module}` WHERE `{col}`=%s AND `{spec.pk}`<>%s", (data[col], record_id or 0), cn):
                raise BusinessError("Ese documento, número, nombre o correo ya está registrado, incluso entre inactivos.")
        if record_id:
            db.update(cn, module, spec.pk, record_id, data)
            return record_id
        data["activo"] = 1
        return db.insert(cn, module, data)


def set_active(module, record_id, active, actor_id):
    spec = CATALOGS[module]
    if module == "usuarios" and record_id == actor_id and not active:
        raise BusinessError("No puede desactivar el usuario con el que inició sesión.")
    with db.transaction() as cn:
        if not get_record(module, record_id, cn):
            raise BusinessError("El registro no existe.")
        db.update(cn, module, spec.pk, record_id, {"activo": int(active)})
