"""Administración explícita. Nunca inicializa ni cambia datos durante el arranque web."""
from pathlib import Path
import click
from . import db
from .catalogs import save_record
from .validation import BusinessError


def sql_statements(source):
    delimiter=";"
    buffer=[]
    for line in source.splitlines():
        stripped=line.strip()
        if stripped.startswith("DELIMITER "):
            if "".join(buffer).strip():
                raise ValueError("DELIMITER inesperado en el esquema")
            delimiter=stripped.split(None,1)[1]
            continue
        if not stripped or stripped.startswith("--"):
            continue
        buffer.append(line)
        if stripped.endswith(delimiter):
            statement="\n".join(buffer).rstrip()[:-len(delimiter)].strip()
            if statement:
                yield statement
            buffer=[]
    if "".join(buffer).strip():
        raise ValueError("Sentencia SQL incompleta")


def initialize_database():
    # Solo la base seleccionada y vacía; no crea usuarios ni reemplaza información existente.
    if db.all_rows("SHOW TABLES"):
        raise BusinessError("La base seleccionada no está vacía. No se importó el esquema.")
    source=(Path(__file__).resolve().parent.parent/"BaseDatos"/"02_instalacion_python.sql").read_text(encoding="utf-8-sig")
    cn=db.connect()
    try:
        for statement in sql_statements(source):
            if statement.upper().startswith(("CREATE DATABASE", "USE ")):
                continue
            with cn.cursor() as cursor:
                cursor.execute(statement)
        cn.commit()
    finally:
        cn.close()


def register_cli(app):
    @app.cli.command("init-db")
    def init_db():
        """Importa esquema y catálogos en una base existente VACÍA."""
        try:
            initialize_database()
        except BusinessError as error:
            raise click.ClickException(str(error)) from error
        click.echo("Esquema importado. Cree el administrador con create-admin.")

    @app.cli.command("create-admin")
    @click.option("--usuario",prompt="Usuario")
    @click.option("--nombre",prompt="Primer nombre")
    @click.option("--apellido",prompt="Primer apellido")
    @click.password_option(prompt="Contraseña",confirmation_prompt="Repita contraseña")
    def create_admin(usuario,nombre,apellido,password):
        """Crea un administrador con contraseña introducida de forma oculta."""
        role=db.one("SELECT id_rol FROM roles WHERE nombre_rol='Administrador'")
        if not role:
            raise click.ClickException("No existe el catálogo Administrador. Importe el esquema.")
        try:
            uid=save_record("usuarios",dict(nombre_usuario=usuario,primer_nombre=nombre,primer_apellido=apellido,
                id_rol=role["id_rol"],password=password,password_confirm=password))
        except BusinessError as error:
            raise click.ClickException(str(error)) from error
        click.echo(f"Administrador creado con ID {uid}.")

    @app.cli.command("check-db")
    def check_db():
        """Comprueba conexión y objetos obligatorios sin escribir."""
        tables=db.all_rows("SELECT TABLE_NAME AS name FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_TYPE='BASE TABLE'")
        triggers=db.all_rows("SELECT TRIGGER_NAME AS name FROM information_schema.TRIGGERS WHERE TRIGGER_SCHEMA=DATABASE()")
        required={"clientes","habitaciones","reservas","detalle_reserva","detalle_servicios","servicios","pagos","usuarios","roles","pais","metodos_pago","estados_habitacion","estados_reserva","tipos_habitacion","auditoria"}
        expected={"trg_detres_valida_antes_insertar","trg_detres_valida_antes_actualizar","trg_pagos_valida_saldo"}
        expected.update("trg_"+prefix+"_after_"+event for prefix in ("detres","detserv") for event in ("insert","update","delete"))
        missing=required-{row["name"] for row in tables}
        missing_triggers=expected-{row["name"] for row in triggers}
        if missing or missing_triggers:
            raise click.ClickException("Faltan objetos: "+", ".join(sorted(missing|missing_triggers)))
        click.echo(f"Conexión correcta: {len(tables)} tablas y {len(triggers)} triggers. Sin cambios en los datos.")
