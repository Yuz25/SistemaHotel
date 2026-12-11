# Guía de uso de SistemaHotel Python

## Acceso y roles

Iniciar MariaDB y el servidor Python; abrir http://127.0.0.1:5000. Ingresar el usuario y contraseña existentes. Para una base nueva usar primero el comando create-admin descrito en README.md. Cerrar sesión desde el menú lateral.

Administrador gestiona todos los módulos. Recepcionista gestiona clientes, habitaciones, reservas, estancias, servicios y pagos; no accede a reportes ni usuarios. Supervisor consulta clientes, habitaciones, reservas, servicios, pagos y reportes; no guarda cambios ni opera entradas/salidas.

## Preparar clientes y habitaciones

En Clientes, registrar nombre, apellido, documento con prefijo CED- o PAS- y país. Correo, teléfono y dirección son opcionales, pero deben ser válidos cuando se llenan. Buscar por nombre/documento/país; Editar carga el registro completo. Desactivar conserva sus movimientos e impide seleccionarlo para nuevas reservas. Ver inactivos permite reactivarlo.

En Habitaciones, indicar número único, tipo, capacidad, precio por noche y estado. El mantenimiento excluye disponibilidad. La baja lógica también excluye nuevas reservas. Los catálogos de tipos, estados y países se conservan de la instalación original.

## Registrar y gestionar una reserva

1. Abrir Reservas, indicar entrada, salida y número de huéspedes; buscar habitaciones.
2. Seleccionar cliente activo y habitación disponible. Elegir Pendiente o Confirmada.
3. Indicar descuento fijo opcional y observaciones. El resumen estima noches, hospedaje, impuesto y total; el servidor relee el precio al guardar.
4. Registrar. Si otra operación ocupó la habitación, consultar disponibilidad nuevamente.
5. Confirmar una reserva pendiente desde su listado. Cancelar solo si está pendiente/confirmada y no tiene check-in, pagos ni servicios; queda historial de auditoría.

Ejemplo: dos noches de B/.100, descuento B/.10 → hospedaje B/.200, impuesto B/.14, total B/.204. Dos consumos de B/.10 elevan subtotal a B/.220, impuesto a B/.15.40 y total a B/.225.40.

## Entrada, servicios, cobros y salida

Check-in muestra confirmadas cuya entrada ya llegó y cuya salida es posterior a hoy. Registrar entrada cambia reserva a En curso y habitación a Ocupada.

Servicios mantiene el catálogo. Consumos permite elegir reserva abierta, servicio activo y cantidad. Se conserva el precio vigente al registrar y se recalcula el total con impuesto.

Pagos permite elegir reserva abierta, método y monto. Los pagos pueden ser parciales. Si el monto supera la deuda, escribir una justificación; el sistema no procesa tarjetas ni devuelve excedentes automáticamente. El historial permite buscar cliente, método o reserva.

Check-out muestra estancias en curso. Si hay deuda, usar Registrar pago. Cuando el saldo llega a cero, registrar salida; se libera la habitación y se abre el comprobante. Imprimir comprobante permite imprimir o elegir Guardar como PDF en el diálogo del navegador. El detalle muestra hospedaje, servicios, subtotal, impuesto, descuento, total, pagos y saldo neto.

## Consultas

El panel muestra habitaciones activas por estado, entradas previstas hoy, reservas pendientes/confirmadas e ingresos del día, semana desde lunes y mes hasta hoy.

Reportes ofrece cinco vistas: estado de habitaciones, reservas filtradas, ingresos, ocupación por noches e historial del cliente. Ingresos y ocupación requieren ambas fechas. Ocupación acepta hasta 366 días inclusivos; la salida no cuenta como noche. La deuda de ingresos representa saldo actual de reservas creadas en el período. Usar Imprimir para obtener una copia.

## Usuarios

Solo Administrador puede crear, editar, desactivar o reactivar usuarios. El nombre y correo deben ser únicos. Para conservar contraseña al editar, dejar vacíos ambos campos. Una nueva contraseña debe tener al menos seis caracteres y confirmarse. No se permite desactivar la propia cuenta. El sistema vuelve a comprobar actividad y rol en las solicitudes posteriores.

## Mensajes comunes

- Formulario vencido: recargar la página y repetir la operación; no abrir formularios viejos después de cambiar de sesión.
- Habitación ya reservada: buscar nuevamente; otra operación pudo guardar antes.
- No se puede cancelar con movimientos: no hay devolución automática; conservar los registros de pagos/consumos.
- Saldo pendiente: registrar el importe faltante antes de intentar salida.
- Base no disponible: comprobar MariaDB, instance/config.json y el comando check-db. Los detalles técnicos quedan en la consola del servidor.
