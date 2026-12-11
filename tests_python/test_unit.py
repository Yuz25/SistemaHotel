from decimal import Decimal
import pytest
from hotel.security import verify_password,hash_password
from hotel.validation import money,dates,BusinessError
from hotel.cli import sql_statements


def test_hash_generado_por_dotnet():
    # Vector obtenido con Rfc2898DeriveBytes de .NET, no con la función Python.
    stored="AAECAwQFBgcICQoLDA0ODw==:KffNcBLdm42mlypsxr3VFSQ4u7PeCMIZrCmwPJA902A="
    assert verify_password("ClavePrueba987",stored)
    assert not verify_password("incorrecta",stored)


def test_salt_aleatorio_y_verificacion_de_hash():
    a,b=hash_password("Contraseña987"),hash_password("Contraseña987")
    assert a!=b
    assert verify_password("Contraseña987",a)


@pytest.mark.parametrize("stored",["","no-hash","a:b","::",None])
def test_hash_invalido_no_autentica(stored):
    assert not verify_password("clave",stored)


@pytest.mark.parametrize("amount",["NaN","Infinity","-1","0","0.001","100000000","abc"])
def test_importes_invalidos(amount):
    with pytest.raises(BusinessError):money(amount)


def test_importes_exactos():
    assert money("10.10")==Decimal("10.10")
    assert money("0",allow_zero=True)==0


def test_rango_ocupacion():
    dates("2024-01-01","2024-12-31",max_days=366)
    with pytest.raises(BusinessError):dates("2024-01-01","2025-01-01",max_days=366)


def test_parser_respeta_delimitadores_de_triggers():
    sql="DELIMITER $$\nCREATE TRIGGER t BEFORE INSERT ON a FOR EACH ROW BEGIN SET @x=1; SET @y=2; END\n$$\nDELIMITER ;\nSELECT 1;"
    statements=list(sql_statements(sql))
    assert len(statements)==2
    assert "SET @y=2;" in statements[0]


@pytest.mark.parametrize("value",["20261215","2026-W51-2","2026-12-15T00:00:00"])
def test_fecha_respeta_formato_html(value):
    from hotel.validation import day
    with pytest.raises(BusinessError):day(value)
