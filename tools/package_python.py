"""Paquete distribuible sin configuración privada, .NET ni bases temporales."""
from pathlib import Path
import zipfile

ROOT=Path(__file__).resolve().parent.parent
FIXED=["run.py","README.md","requirements.txt","requirements-dev.txt","requirements-lock.txt",
    "config.example.json","Preparar-Python.ps1","Iniciar-Python.ps1",".gitignore",
    "BaseDatos/02_instalacion_python.sql","tools/test_python.py","tools/package_python.py"]


def main():
    files=[ROOT/name for name in FIXED]
    for name in ("hotel","tests_python","docs/python"):
        files.extend(p for p in (ROOT/name).rglob("*") if p.is_file() and "__pycache__" not in p.parts and p.suffix!=".pyc")
    destination=ROOT/"output"/"SistemaHotel-Python.zip"
    destination.parent.mkdir(exist_ok=True)
    with zipfile.ZipFile(destination,"w",zipfile.ZIP_DEFLATED) as package:
        for path in sorted(files):
            package.write(path,path.relative_to(ROOT).as_posix())
    with zipfile.ZipFile(destination) as package:
        assert package.testzip() is None
        assert not any(n.startswith(("instance/","tmp/","SistemaHotel/","packages/",".venv/")) for n in package.namelist())
        assert b"INSERT INTO `usuarios`" not in package.read("BaseDatos/02_instalacion_python.sql")
    print(f"Paquete verificado: {destination} ({len(files)} archivos, {destination.stat().st_size:,} bytes)")


if __name__=="__main__":
    main()
