# Migración de SistemaHotel a Python

Fecha: 8 de diciembre de 2026. Fuente: `C:\Users\rafae\Downloads\SistemaHotel`. Se inspeccionó esta copia; no se asumió que coincidiera con la versión de septiembre.

## Decisiones

La aplicación continúa siendo web. Flask y Jinja reemplazan páginas ASPX, controles servidor y postbacks. Waitress reemplaza IIS Express para el arranque local. PyMySQL reemplaza MySql.Data; MariaDB y los triggers se conservan, por lo que no se duplican los cálculos SQL en Python ni se requiere migrar los datos existentes.

La lógica Python está separada de la presentación. `db.py` concentra las conexiones, liberación de recursos, ejecución parametrizada y transacciones; los módulos de negocio trabajan con diccionarios y modelos inmutables `Booking`, `Field` y `Catalog`. No se usa una traducción automática línea por línea de VB.

## Correspondencia con la versión original

| Origen VB/Web Forms | Destino Python |
|---|---|
| Conexion, SQL ADO.NET | hotel/db.py y consultas de módulos |
| ClienteBL/DAL y Clientes.aspx | catalogs.py, /clientes, catalog.html |
| HabitacionBL/DAL y Habitaciones.aspx | catalogs.py, reservations.available_rooms, /habitaciones |
| ServicioBL/DAL y Servicios.aspx | catalogs.py, reservations.add_consumption, /servicios y /consumos |
| UsuarioBL/DAL y Usuarios.aspx | catalogs.py, security.py, /usuarios |
| PaisBL/DAL, RolBL/DAL y catálogos de estados/tipos/métodos | catalogs.options y OPTIONS, mismos catálogos SQL |
| ReservaBL/DAL y Reservas.aspx | reservations.py, /reservas |
| CheckIn.aspx y CheckOut.aspx | reservations.transition, /checkin y /checkout |
| PagoBL/DAL y Pagos.aspx | reservations.add_payment/payments, /pagos |
| Comprobante.aspx | reservations.receipt, /comprobante/id, receipt.html |
| ReporteBL/DAL y Reportes.aspx | reports.py, /reportes |
| Default.aspx | reports.dashboard, /, dashboard.html |
| SeguridadBL y Permisos | security.py, control de roles y sesión en views/__init__ |
| Web.config | instance/config.json y variables HOTEL_* |
| Master pages, estilos y scripts de plantilla | base.html, hotel.css y hotel.js |

Las rutas antiguas de lectura `/Default.aspx` y `/Paginas/Clientes.aspx`, entre otras, redirigen a sus equivalentes. Los antiguos postbacks no se aceptan como operaciones Python. Las páginas About/Contact eran contenido de plantilla sin lógica hotelera; no son módulos de negocio migrados.

## Reglas preservadas

- Clientes: país sin nacionalidad; nombre hasta 15, apellido 20, documento 24, teléfono 15, correo 60 y dirección 100 caracteres. Nombres con letras/espacios; cédula `CED-` con 4–20 caracteres permitidos o pasaporte `PAS-` con 6–15 alfanuméricos. Los límites proceden del código actual, aunque algunas columnas SQL admitan más.
- Reservas: una habitación por alta; fecha de salida posterior; estado inicial 1 o 2; huéspedes positivos y dentro de capacidad; habitación activa y fuera de mantenimiento; solapamiento `entrada_existente < salida_nueva AND salida_existente > entrada_nueva`. Intervalos contiguos permitidos.
- La habitación se bloquea `FOR UPDATE` en READ COMMITTED; se relee tarifa y se verifica disponibilidad al guardar.
- Descuento fijo de hasta dos decimales, entre cero y el subtotal de hospedaje. Impuesto 7% sobre hospedaje más servicios **antes** del descuento. La regla es la del sistema original; no constituye asesoría fiscal.
- Confirmar: 1 → 2. Cancelar: 1/2 → 3 sin check-in, consumos ni pagos; auditoría en la misma transacción. Check-in: 2 → 4 solo si entrada ≤ hoy < salida; habitación → 3. Check-out: 4 → 5 tras check-in y sin deuda; habitación → 1.
- Pagos, consumos, cancelación y salida bloquean primero la reserva. Los triggers continúan calculando totales y verificando excedentes. La prueba de concurrencia incluye alta doble, cobro doble y cancelación frente a consumo.
- Consumos usan precio actual del servicio activo. Solo reservas 1/2/4 admiten cargos y pagos. Pagos excedentes requieren justificación; no se ejecutan cobros bancarios.
- Ocupación usa noches por habitación activa actual y estados 2/4/5, con fechas inclusivas hasta 366 días. Mantenimiento entra en el denominador si la habitación está activa. No se reconstruye inventario histórico.
- Ingresos por pagos en fechas; deuda actual de reservas creadas en el período, truncada individualmente a cero. El excedente de una reserva no compensa la deuda de otra.

## Compatibilidad de contraseñas y seguridad

Las contraseñas conservan el formato `Base64(salt):Base64(hash)` del original: salt de 16 bytes, PBKDF2-HMAC-SHA1 con 100000 iteraciones y 32 bytes derivados. Se comprobó con un vector generado independientemente mediante Rfc2898DeriveBytes de .NET. No se imprimieron ni exportaron hashes de usuarios reales.

Las rutas de escritura validan rol y token CSRF. Se reconsulta usuario activo y rol por petición: desactivar o cambiar permisos afecta las solicitudes posteriores, a diferencia de la sesión original que conservaba el rol. El login limpia la sesión y rota su token. Jinja escapa el contenido de formularios; errores de base no muestran SQL al usuario. El cierre de sesión usa POST.

Los nuevos importes monetarios requieren hasta dos decimales y valores finitos para impedir redondeos silenciosos, NaN o infinitos. La reserva también comprueba que el cliente siga activo. El comprobante presenta todos los detalles de habitación guardados, aunque el alta siga aceptando solo una habitación.

## Datos y archivos conservados

No se modificó la base existente ni `SistemaHotel/Web.config`. Se copió la conexión a `instance/config.json`, que no entra en el ZIP ni en control de versiones. Las comprobaciones se hicieron en instancias MariaDB temporales separadas.

El SQL Python omite la cuenta inicial que contiene el SQL de esta copia y solicita crear administrador explícitamente. No incorpora contraseñas predeterminadas. Las tablas, vistas, claves, triggers y datos de catálogos mantienen la estructura de origen.

El código VB y sus paquetes quedan disponibles como referencia. El ZIP Python excluye .NET, binarios compilados, paquetes NuGet, bases temporales, clave de sesión y configuración privada.

## Alcance de la verificación

Resultado final: **81 pruebas aprobadas** en MariaDB temporal, el 8 de diciembre de 2026. Consultar `resultado-pruebas.txt` y `pruebas.xml`. Las pruebas ejercitan servicios reales, MariaDB, triggers, concurrencia, renderizado Jinja, rutas HTTP, formularios con sesión/CSRF, permisos y flujo completo hasta comprobante. No usan mocks de base.

El control gráfico del navegador no pudo iniciarse porque la herramienta conservaba una ruta de trabajo anterior inexistente. Por ello no se presentan capturas como evidencia de esta migración ni se afirma una revisión visual completa. Las plantillas incluyen diseño adaptable y estilos de impresión; conviene revisar visualmente el navegador y la impresora elegidos en el entorno final.

Los tests no certifican carga intensiva ni un despliegue público. La mezcla latin1/utf8mb4 del esquema original se conserva; no se cambió la codificación de tablas existentes. Continúan fuera del alcance devoluciones, pasarela bancaria, edición de fechas y auditoría universal.
