"""Conexiones cortas y transacciones explícitas. Nunca construye SQL con valores de usuario."""
from contextlib import contextmanager
import pymysql
from flask import current_app


def connect():
    c = current_app.config
    return pymysql.connect(host=c["DB_HOST"], port=int(c["DB_PORT"]),
        user=c["DB_USER"], password=c["DB_PASSWORD"], database=c["DB_NAME"],
        charset="utf8mb4", cursorclass=pymysql.cursors.DictCursor,
        autocommit=False, connect_timeout=5, read_timeout=30, write_timeout=30,
        init_command="SET SESSION time_zone='-05:00'")


@contextmanager
def transaction():
    cn = connect()
    try:
        with cn.cursor() as cursor:
            cursor.execute("SET TRANSACTION ISOLATION LEVEL READ COMMITTED")
        cn.begin()
        yield cn
        cn.commit()
    except Exception:
        cn.rollback()
        raise
    finally:
        cn.close()


def all_rows(sql, args=(), cn=None):
    own = cn is None
    cn = cn or connect()
    try:
        with cn.cursor() as cur:
            cur.execute(sql, args)
            return list(cur.fetchall())
    finally:
        if own:
            cn.close()


def one(sql, args=(), cn=None):
    rows = all_rows(sql, args, cn)
    return rows[0] if rows else None


def execute(cn, sql, args=()):
    with cn.cursor() as cur:
        cur.execute(sql, args)
        return cur.rowcount, cur.lastrowid


def insert(cn, table, data):
    # Identificadores solo de constantes del programa, nunca del formulario.
    fields = ",".join(f"`{key}`" for key in data)
    placeholders = ",".join(["%s"] * len(data))
    return execute(cn, f"INSERT INTO `{table}` ({fields}) VALUES ({placeholders})", tuple(data.values()))[1]


def update(cn, table, pk, record_id, data):
    fields = ",".join(f"`{key}`=%s" for key in data)
    return execute(cn, f"UPDATE `{table}` SET {fields} WHERE `{pk}`=%s", (*data.values(), record_id))[0]
