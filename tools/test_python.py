"""Ejecutor reproducible: MariaDB temporal + pytest. Nunca usa la base del proyecto."""
import argparse
from datetime import datetime
import json
import os
from pathlib import Path
import socket
import subprocess
import sys
import time
import pymysql

ROOT=Path(__file__).resolve().parent.parent
sys.path.insert(0,str(ROOT))


def free_port():
    with socket.socket() as sock:
        sock.bind(("127.0.0.1",0))
        return sock.getsockname()[1]


def main():
    parser=argparse.ArgumentParser()
    parser.add_argument("--mysql-bin",default=r"C:\xampp\mysql\bin")
    parser.add_argument("--serve",action="store_true",help="Tras las pruebas, deja una demostración local hasta detener su proceso web.")
    args=parser.parse_args()
    binary=Path(args.mysql_bin)
    if not (binary/"mysql_install_db.exe").exists():
        parser.error("Indique --mysql-bin con los binarios MariaDB de XAMPP.")
    stamp=datetime.now().strftime("%Y%m%d-%H%M%S")
    run=ROOT/"tmp"/("python-"+stamp)
    run.mkdir(parents=True)
    data=run/"data"
    port=free_port()
    database="sistema_hotelero_python_test_"+stamp.replace("-","")
    flags=subprocess.CREATE_NO_WINDOW if os.name=="nt" else 0
    with (run/"install.log").open("w",encoding="utf-8") as log:
        subprocess.run([str(binary/"mysql_install_db.exe"),f"--datadir={data}",f"--port={port}"],stdout=log,stderr=subprocess.STDOUT,check=True,creationflags=flags)
    log=(run/"server.log").open("w",encoding="utf-8")
    server=subprocess.Popen([str(binary/"mysqld.exe"),f"--defaults-file={data/'my.ini'}","--bind-address=127.0.0.1","--console"],stdout=log,stderr=subprocess.STDOUT,creationflags=flags)
    web=None
    try:
        ready=False
        for _ in range(100):
            if server.poll() is not None:
                raise RuntimeError("MariaDB temporal no inició. Consulte "+str(run/"server.log"))
            try:
                cn=pymysql.connect(host="127.0.0.1",port=port,user="root",connect_timeout=1)
                with cn.cursor() as cur:cur.execute(f"CREATE DATABASE `{database}` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci")
                cn.close();ready=True;break
            except pymysql.OperationalError:time.sleep(.2)
        if not ready:raise RuntimeError("Tiempo agotado al iniciar MariaDB temporal")
        env=dict(os.environ,HOTEL_TEST_DB=database,HOTEL_TEST_PORT=str(port),PYTHONIOENCODING="utf-8")
        evidence=ROOT/"docs"/"python";evidence.mkdir(parents=True,exist_ok=True)
        print(f"Pruebas aisladas: {database}, puerto {port}",flush=True)
        result=subprocess.run([sys.executable,"-m","pytest","tests_python","-q",f"--junitxml={evidence/'pruebas.xml'}"],cwd=ROOT,env=env,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,encoding="utf-8",errors="replace")
        (evidence/"resultado-pruebas.txt").write_text(result.stdout,encoding="utf-8")
        print(result.stdout,flush=True)
        if result.returncode:
            return result.returncode
        if args.serve:
            from hotel import create_app
            from hotel.catalogs import save_record
            demo=create_app(dict(DB_HOST="127.0.0.1",DB_PORT=port,DB_NAME=database,DB_USER="root",DB_PASSWORD="",SECRET_KEY="demostracion-local-aislada"))
            with demo.app_context():
                from hotel import db
                # Usuarios sintéticos ya creados por pytest; la base nunca es productiva.
                assert database.startswith("sistema_hotelero_python_test_")
            http=free_port()
            env.update(HOTEL_DB_HOST="127.0.0.1",HOTEL_DB_PORT=str(port),HOTEL_DB_NAME=database,
                HOTEL_DB_USER="root",HOTEL_DB_PASSWORD="",HOTEL_PORT=str(http),HOTEL_SECRET_KEY="demostracion-local-aislada")
            (run/"demo.json").write_text(json.dumps({"database":database,"db_port":port,"http_port":http}),encoding="utf-8")
            web=subprocess.Popen([sys.executable,"run.py"],cwd=ROOT,env=env,creationflags=flags)
            print(f"DEMO_URL=http://127.0.0.1:{http} WEB_PID={web.pid} RUN={run}",flush=True)
            web.wait()
        return 0
    finally:
        if web and web.poll() is None:
            web.terminate();web.wait(timeout=10)
        if server.poll() is None:
            subprocess.run([str(binary/"mysqladmin.exe"),"--protocol=tcp","--host=127.0.0.1",f"--port={port}","--user=root","shutdown"],stdout=subprocess.DEVNULL,stderr=subprocess.DEVNULL,creationflags=flags)
            try:server.wait(timeout=15)
            except subprocess.TimeoutExpired:server.terminate();server.wait(timeout=10)
        log.close()
        print("MariaDB temporal detenida. Datos de diagnóstico: "+str(run),flush=True)


if __name__=="__main__":
    raise SystemExit(main())
