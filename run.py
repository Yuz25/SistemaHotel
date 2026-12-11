"""Inicio local sin dependencia de IIS ni .NET."""
import os
from waitress import serve
from hotel import create_app

if __name__ == "__main__":
    port = int(os.environ.get("HOTEL_PORT", "5000"))
    print(f"SistemaHotel Python: http://127.0.0.1:{port}", flush=True)
    serve(create_app(), host="127.0.0.1", port=port, threads=8)
