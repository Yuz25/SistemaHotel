"""Ejecuta un ciclo JUnit contra un proceso Flask/MariaDB independiente y conserva evidencia."""
import argparse
from datetime import datetime, timedelta, timezone
import hashlib
import json
import os
from pathlib import Path
import secrets
import shutil
import socket
import subprocess
import sys
import time
import urllib.request
import zipfile
import pymysql

sys.stdout.reconfigure(encoding="utf-8", errors="replace")
ROOT=Path(__file__).resolve().parent.parent
sys.path.insert(0,str(ROOT))


def free_port():
    with socket.socket() as s:
        s.bind(("127.0.0.1",0)); return s.getsockname()[1]


def snapshot(destination):
    sources=[p for p in (ROOT/"hotel").rglob("*") if p.is_file() and "__pycache__" not in p.parts]
    sources += [ROOT/"run.py",ROOT/"requirements.txt",ROOT/"BaseDatos/02_instalacion_python.sql"]
    sources += [p for p in (ROOT/"pruebas_junit").rglob("*") if p.is_file() and "target" not in p.parts]
    sources += [ROOT/"tools/run_junit.py"]
    hashes={}
    with zipfile.ZipFile(destination/"fuentes.zip","w",zipfile.ZIP_DEFLATED) as z:
        for p in sorted(sources):
            name=p.relative_to(ROOT).as_posix(); z.write(p,name)
            hashes[name]=hashlib.sha256(p.read_bytes()).hexdigest()
    (destination/"sha256.json").write_text(json.dumps(hashes,indent=2),encoding="utf-8")


def main():
    parser=argparse.ArgumentParser()
    parser.add_argument("--cycle",required=True,help="Identificador único; no se sobrescribe evidencia")
    parser.add_argument("--mysql-bin",default=r"C:\xampp\mysql\bin")
    args=parser.parse_args()
    if not args.cycle.replace("-","").replace("_","").isalnum():parser.error("Nombre de ciclo inválido")
    maven=shutil.which("mvn")
    if not maven:parser.error("Maven no está en PATH")
    binary=Path(args.mysql_bin)
    if not (binary/"mysql_install_db.exe").exists():parser.error("No se encontraron los binarios MariaDB")
    evidence=ROOT/"docs/proyecto_final/evidencias"/args.cycle
    evidence.mkdir(parents=True,exist_ok=False)
    snapshot(evidence)
    stamp=datetime.now().strftime("%Y%m%d%H%M%S")
    run=ROOT/"tmp"/("junit-"+stamp);run.mkdir(parents=True)
    data=run/"data"; dbport=free_port(); webport=free_port()
    database="sistema_hotelero_junit_"+stamp
    flags=subprocess.CREATE_NO_WINDOW if os.name=="nt" else 0
    with (run/"install.log").open("w",encoding="utf-8") as log:
        subprocess.run([str(binary/"mysql_install_db.exe"),f"--datadir={data}",f"--port={dbport}"],stdout=log,stderr=subprocess.STDOUT,check=True,creationflags=flags)
    serverlog=(run/"mariadb.log").open("w",encoding="utf-8")
    server=subprocess.Popen([str(binary/"mysqld.exe"),f"--defaults-file={data/'my.ini'}","--bind-address=127.0.0.1","--console"],stdout=serverlog,stderr=subprocess.STDOUT,creationflags=flags)
    web=None;weblog=None
    try:
        for attempt in range(100):
            try:
                cn=pymysql.connect(host="127.0.0.1",port=dbport,user="root",connect_timeout=1)
                with cn.cursor() as cur:cur.execute(f"CREATE DATABASE `{database}` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci")
                cn.close();break
            except pymysql.OperationalError:
                if server.poll() is not None:raise RuntimeError("MariaDB no inició")
                time.sleep(.2)
        else:raise RuntimeError("Tiempo agotado esperando MariaDB")
        from hotel import create_app,db
        from hotel.cli import initialize_database
        from hotel.catalogs import save_record
        password=secrets.token_urlsafe(20)
        app=create_app(dict(DB_HOST="127.0.0.1",DB_PORT=dbport,DB_NAME=database,DB_USER="root",DB_PASSWORD="",SECRET_KEY=secrets.token_hex(32)))
        with app.app_context():
            initialize_database()
            for username,role in (("admin_junit",1),("supervisor_junit",3)):
                save_record("usuarios",dict(nombre_usuario=username,primer_nombre="Prueba",primer_apellido="JUnit",id_rol=role,password=password,password_confirm=password))
            country=db.one("SELECT MIN(id_pais) AS id FROM pais")["id"]
            kind=db.one("SELECT MIN(id_tipo_habitacion) AS id FROM tipos_habitacion")["id"]
            save_record("clientes",dict(nombre="Ana",apellido="Prueba",documento_identidad="CED-8-123-456",id_pais=country))
            for number in range(1,25):
                rid=save_record("habitaciones",dict(numero_habitacion=f"J{number:03d}",id_tipo_habitacion=kind,capacidad=2,precio_noche="100.00",id_estado_habitacion=4 if number==21 else 1))
                if number==22:
                    with db.transaction() as cn:db.update(cn,"habitaciones","id_habitacion",rid,{"activo":0})
        env=dict(os.environ,HOTEL_DB_HOST="127.0.0.1",HOTEL_DB_PORT=str(dbport),HOTEL_DB_NAME=database,
            HOTEL_DB_USER="root",HOTEL_DB_PASSWORD="",HOTEL_PORT=str(webport),HOTEL_SECRET_KEY=secrets.token_hex(32),
            HOTEL_JUNIT_PASSWORD=password,PYTHONIOENCODING="utf-8",
            JAVA_TOOL_OPTIONS="-Dfile.encoding=UTF-8 -Dstdout.encoding=UTF-8 -Dstderr.encoding=UTF-8")
        start=(datetime.now(timezone(timedelta(hours=-5))).date()+timedelta(days=7)).isoformat()
        metadata=dict(ciclo=args.cycle,inicio=datetime.now(timezone(timedelta(hours=-5))).isoformat(),fecha_entrada_base=start,
            base_temporal=database,puerto_db=dbport,url=f"http://127.0.0.1:{webport}",escenarios=24,integrantes=2)
        (evidence/"entorno.json").write_text(json.dumps(metadata,indent=2),encoding="utf-8")
        weblog=(evidence/"servidor.log").open("w",encoding="utf-8")
        web=subprocess.Popen([sys.executable,"run.py"],cwd=ROOT,env=env,stdout=weblog,stderr=subprocess.STDOUT,creationflags=flags)
        for _ in range(100):
            try:
                with urllib.request.urlopen(metadata["url"]+"/login",timeout=1) as response:
                    if response.status==200:break
            except (OSError,TimeoutError):time.sleep(.15)
        else:raise RuntimeError("El servidor web no inició")
        print(f"Ciclo {args.cycle}: 24 escenarios JUnit, base aislada, fecha base {start}",flush=True)
        command=[maven,"-B","-ntp","clean","test",f"-Dhotel.url={metadata['url']}",f"-Dhotel.date={start}",f"-Dhotel.evidence={evidence/'http'}"]
        result=subprocess.run(command,cwd=ROOT/"pruebas_junit",env=env,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,encoding="utf-8",errors="replace")
        (evidence/"maven.log").write_text(result.stdout,encoding="utf-8")
        report=ROOT/"pruebas_junit/target/surefire-reports"
        if report.exists():shutil.copytree(report,evidence/"surefire")
        metadata.update(fin=datetime.now(timezone(timedelta(hours=-5))).isoformat(),maven_exit_code=result.returncode)
        (evidence/"entorno.json").write_text(json.dumps(metadata,indent=2),encoding="utf-8")
        print(result.stdout[-8000:],flush=True)
        return result.returncode
    finally:
        if web and web.poll() is None:web.terminate();web.wait(timeout=10)
        if weblog:weblog.close()
        if server.poll() is None:
            subprocess.run([str(binary/"mysqladmin.exe"),"--protocol=tcp","--host=127.0.0.1",f"--port={dbport}","--user=root","shutdown"],stdout=subprocess.DEVNULL,stderr=subprocess.DEVNULL,creationflags=flags)
            try:server.wait(timeout=15)
            except subprocess.TimeoutExpired:server.terminate();server.wait(timeout=10)
        serverlog.close()
        print("Entorno temporal detenido; evidencia: "+str(evidence),flush=True)


if __name__=="__main__":raise SystemExit(main())
