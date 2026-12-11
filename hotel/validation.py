from datetime import date
from decimal import Decimal, InvalidOperation
import re


class BusinessError(ValueError):
    """Error de negocio seguro para mostrar en la interfaz."""


def text(value, label, maximum, required=False):
    value = str(value or "").strip()
    if required and not value:
        raise BusinessError(f"{label}: campo obligatorio.")
    if len(value) > maximum:
        raise BusinessError(f"{label}: máximo {maximum} caracteres.")
    return value


def integer(value, label="Identificador", minimum=1):
    try:
        # Evita truncar valores como 2.5 o aceptar notación científica.
        if not re.fullmatch(r"[0-9]+", str(value or "")):
            raise ValueError
        result = int(value)
        if result < minimum or result > 2147483647:
            raise ValueError
        return result
    except (ValueError, TypeError):
        raise BusinessError(f"{label}: ingrese un entero mayor o igual a {minimum}.") from None


def money(value, label="Importe", allow_zero=False):
    try:
        result = Decimal(str(value))
        if not result.is_finite() or result < 0 or (result == 0 and not allow_zero):
            raise ValueError
        if result > Decimal("99999999.99") or result != result.quantize(Decimal("0.01")):
            raise ValueError
        return result.quantize(Decimal("0.01"))
    except (ValueError, InvalidOperation, TypeError):
        raise BusinessError(f"{label}: ingrese un importe {'no negativo' if allow_zero else 'positivo'} con hasta dos decimales.") from None


def day(value, label="Fecha"):
    try:
        # El contrato de los formularios HTML date es YYYY-MM-DD.
        # fromisoformat también acepta YYYYMMDD y fechas ISO de semana.
        raw = str(value)
        if not re.fullmatch(r"[0-9]{4}-[0-9]{2}-[0-9]{2}", raw):
            raise ValueError
        return date.fromisoformat(raw)
    except (ValueError, TypeError):
        raise BusinessError(f"{label}: fecha inválida.") from None


def dates(start, end, *, nights=False, max_days=None):
    start, end = day(start, "Desde/entrada"), day(end, "Hasta/salida")
    span = (end - start).days
    if span < (1 if nights else 0):
        raise BusinessError("La fecha final debe ser posterior a la inicial." if nights else "El período está invertido.")
    if max_days and span + 1 > max_days:
        raise BusinessError(f"El período admite un máximo de {max_days} días inclusivos.")
    return start, end


def email(value, maximum=100):
    value = text(value, "Correo", maximum)
    if value and not re.fullmatch(r"[^@\s]+@[^@\s]+\.[^@\s]+", value):
        raise BusinessError("El correo electrónico no tiene un formato válido.")
    return value or None
