Imports MySql.Data.MySqlClient
Imports System.Data

Public Class ReservaDAL

    Private ReadOnly conexionBD As New Conexion()


    ' ==========================================
    ' LISTAR RESERVAS
    ' ==========================================

    Public Function ListarReservas() As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
            "SELECT r.id_reserva, " &
            "r.id_cliente, " &
            "CONCAT(c.nombre, ' ', c.apellido) AS nombre_cliente, " &
            "r.fecha_entrada, r.fecha_salida, " &
            "r.cantidad_huespedes, " &
            "r.descuento, r.impuestos, " &
            "r.subtotal, r.total, " &
            "r.total AS total_reserva, " &
            "IFNULL((SELECT SUM(p.monto) FROM pagos p WHERE p.id_reserva = r.id_reserva), 0) AS total_pagado, " &
            "GREATEST(r.total - IFNULL((SELECT SUM(p.monto) FROM pagos p WHERE p.id_reserva = r.id_reserva), 0), 0) AS saldo_pendiente, " &
            "r.id_estado_reserva, " &
            "er.nombre_estado AS estado_reserva, " &
            "r.observaciones, r.fecha_creacion, " &
            "r.id_usuario_registro " &
            "FROM reservas r " &
            "INNER JOIN clientes c " &
            "ON r.id_cliente = c.id_cliente " &
            "INNER JOIN estados_reserva er " &
            "ON r.id_estado_reserva = er.id_estado_reserva " &
            "ORDER BY r.id_reserva DESC;"

        Using cn As MySqlConnection =
            conexionBD.ObtenerConexion()

            Using cmd As New MySqlCommand(sql, cn)

                cn.Open()

                Using adaptador As New MySqlDataAdapter(cmd)
                    adaptador.Fill(tabla)
                End Using

            End Using

        End Using

        Return tabla

    End Function


    ' ==========================================
    ' REGISTRAR RESERVA + HABITACIÓN
    ' ==========================================

    Public Function RegistrarReserva(
        reserva As Reserva,
        detalle As DetalleReserva
    ) As Integer

        Using cn As MySqlConnection =
            conexionBD.ObtenerConexion()

            cn.Open()

            Using transaccion As MySqlTransaction =
                cn.BeginTransaction(IsolationLevel.ReadCommitted)

                Try
                    ' Serializa reservas de la misma habitación y vuelve a validar datos vigentes.
                    Using validar As New MySqlCommand(
                        "SELECT capacidad, precio_noche, activo, id_estado_habitacion FROM habitaciones WHERE id_habitacion=@id FOR UPDATE", cn, transaccion)
                        validar.Parameters.AddWithValue("@id", detalle.IdHabitacion)
                        Using lector = validar.ExecuteReader()
                            If Not lector.Read() OrElse Not Convert.ToBoolean(lector("activo")) Then
                                Throw New Exception("La habitación no está disponible.")
                            End If
                            If reserva.CantidadHuespedes > Convert.ToInt32(lector("capacidad")) Then
                                Throw New Exception("La cantidad de huéspedes supera la capacidad de la habitación.")
                            End If
                            If Convert.ToInt32(lector("id_estado_habitacion")) = 4 Then
                                Throw New Exception("No se puede reservar una habitación en mantenimiento.")
                            End If
                            detalle.TarifaNoche = Convert.ToDecimal(lector("precio_noche"))
                        End Using
                    End Using
                    Using conflictos As New MySqlCommand(
                        "SELECT COUNT(*) FROM detalle_reserva dr INNER JOIN reservas r ON r.id_reserva=dr.id_reserva " &
                        "WHERE dr.id_habitacion=@id AND r.id_estado_reserva IN (1,2,4) " &
                        "AND r.fecha_entrada < @salida AND r.fecha_salida > @entrada", cn, transaccion)
                        conflictos.Parameters.AddWithValue("@id", detalle.IdHabitacion)
                        conflictos.Parameters.AddWithValue("@entrada", reserva.FechaEntrada.Date)
                        conflictos.Parameters.AddWithValue("@salida", reserva.FechaSalida.Date)
                        If Convert.ToInt32(conflictos.ExecuteScalar()) > 0 Then
                            Throw New Exception("La habitación ya tiene una reserva en ese período. Consulte disponibilidad nuevamente.")
                        End If
                    End Using
                    detalle.SubtotalHabitacion = detalle.TarifaNoche * detalle.CantidadNoches
                    If reserva.Descuento < 0D OrElse reserva.Descuento > detalle.SubtotalHabitacion Then
                        Throw New Exception("El descuento supera el subtotal de hospedaje vigente.")
                    End If

                    ' ==================================
                    ' 1. CREAR CABECERA DE RESERVA
                    ' ==================================

                    Dim sqlReserva As String =
                        "INSERT INTO reservas " &
                        "(id_cliente, fecha_entrada, fecha_salida, " &
                        "cantidad_huespedes, descuento, impuestos, " &
                        "subtotal, total, id_estado_reserva, " &
                        "observaciones, id_usuario_registro) " &
                        "VALUES " &
                        "(@cliente, @entrada, @salida, " &
                        "@huespedes, @descuento, 0, 0, 0, @estado, " &
                        "@observaciones, @usuario);"

                    Dim idReserva As Integer

                    Using cmdReserva As New MySqlCommand(
                        sqlReserva,
                        cn,
                        transaccion
                    )

                        cmdReserva.Parameters.AddWithValue("@descuento", reserva.Descuento)
                        cmdReserva.Parameters.AddWithValue(
                            "@cliente",
                            reserva.IdCliente
                        )

                        cmdReserva.Parameters.AddWithValue(
                            "@entrada",
                            reserva.FechaEntrada
                        )

                        cmdReserva.Parameters.AddWithValue(
                            "@salida",
                            reserva.FechaSalida
                        )

                        cmdReserva.Parameters.AddWithValue(
                            "@huespedes",
                            reserva.CantidadHuespedes
                        )

                        cmdReserva.Parameters.AddWithValue(
                            "@estado",
                            reserva.IdEstadoReserva
                        )

                        cmdReserva.Parameters.AddWithValue(
                            "@observaciones",
                            reserva.Observaciones
                        )

                        cmdReserva.Parameters.AddWithValue(
                            "@usuario",
                            reserva.IdUsuarioRegistro
                        )

                        cmdReserva.ExecuteNonQuery()

                        idReserva =
                            Convert.ToInt32(
                                cmdReserva.LastInsertedId
                            )

                    End Using


                    ' ==================================
                    ' 2. AGREGAR HABITACIÓN
                    ' ==================================

                    Dim sqlDetalle As String =
                        "INSERT INTO detalle_reserva " &
                        "(id_reserva, id_habitacion, tarifa_noche, " &
                        "cantidad_noches, subtotal_habitacion) " &
                        "VALUES " &
                        "(@reserva, @habitacion, @tarifa, " &
                        "@noches, @subtotal);"

                    Using cmdDetalle As New MySqlCommand(
                        sqlDetalle,
                        cn,
                        transaccion
                    )

                        cmdDetalle.Parameters.AddWithValue(
                            "@reserva",
                            idReserva
                        )

                        cmdDetalle.Parameters.AddWithValue(
                            "@habitacion",
                            detalle.IdHabitacion
                        )

                        cmdDetalle.Parameters.AddWithValue(
                            "@tarifa",
                            detalle.TarifaNoche
                        )

                        cmdDetalle.Parameters.AddWithValue(
                            "@noches",
                            detalle.CantidadNoches
                        )

                        cmdDetalle.Parameters.AddWithValue(
                            "@subtotal",
                            detalle.SubtotalHabitacion
                        )

                        cmdDetalle.ExecuteNonQuery()

                    End Using


                    ' ==================================
                    ' TODO CORRECTO
                    ' ==================================

                    transaccion.Commit()

                    Return idReserva

                Catch

                    transaccion.Rollback()
                    Throw

                End Try

            End Using

        End Using

    End Function

    ' ==========================================
    ' LISTAR RESERVAS PARA CHECK-IN
    ' ==========================================

    Public Function ListarReservasParaCheckIn() As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
            "SELECT r.id_reserva, " &
            "CONCAT(c.nombre, ' ', c.apellido) AS nombre_cliente, " &
            "r.fecha_entrada, " &
            "r.fecha_salida, " &
            "r.cantidad_huespedes, " &
            "er.nombre_estado AS estado_reserva, " &
            "h.id_habitacion, " &
            "h.numero_habitacion, " &
            "th.nombre_tipo AS tipo_habitacion " &
            "FROM reservas r " &
            "INNER JOIN clientes c " &
            "ON r.id_cliente = c.id_cliente " &
            "INNER JOIN estados_reserva er " &
            "ON r.id_estado_reserva = er.id_estado_reserva " &
            "INNER JOIN detalle_reserva dr " &
            "ON r.id_reserva = dr.id_reserva " &
            "INNER JOIN habitaciones h " &
            "ON dr.id_habitacion = h.id_habitacion " &
            "INNER JOIN tipos_habitacion th " &
            "ON h.id_tipo_habitacion = th.id_tipo_habitacion " &
            "WHERE er.nombre_estado = 'Confirmada' " &
            "AND r.fecha_hora_checkin IS NULL " &
            "AND r.fecha_entrada <= CURDATE() AND r.fecha_salida > CURDATE() " &
            "ORDER BY r.fecha_entrada ASC, r.id_reserva ASC;"

        Using cn As MySqlConnection =
            conexionBD.ObtenerConexion()

            Using cmd As New MySqlCommand(sql, cn)

                cn.Open()

                Using adaptador As New MySqlDataAdapter(cmd)
                    adaptador.Fill(tabla)
                End Using

            End Using

        End Using

        Return tabla

    End Function

    ' ==========================================
    ' REALIZAR CHECK-IN
    ' ==========================================

    Public Function RealizarCheckIn(
        idReserva As Integer,
        idUsuario As Integer
    ) As Boolean

        Using cn As MySqlConnection =
            conexionBD.ObtenerConexion()

            cn.Open()

            Using transaccion As MySqlTransaction =
                cn.BeginTransaction(IsolationLevel.ReadCommitted)

                Try

                    ' ==================================
                    ' 1. ACTUALIZAR LA RESERVA
                    ' ==================================

                    Dim sqlReserva As String =
                        "UPDATE reservas " &
                        "SET id_estado_reserva = 4, " &
                        "fecha_hora_checkin = NOW(), " &
                        "id_usuario_checkin = @usuario " &
                        "WHERE id_reserva = @reserva " &
                        "AND id_estado_reserva = 2 AND fecha_entrada <= CURDATE() AND fecha_salida > CURDATE() " &
                        "AND fecha_hora_checkin IS NULL;"

                    Dim filasReserva As Integer

                    Using cmdReserva As New MySqlCommand(
                        sqlReserva,
                        cn,
                        transaccion
                    )

                        cmdReserva.Parameters.AddWithValue(
                            "@usuario",
                            idUsuario
                        )

                        cmdReserva.Parameters.AddWithValue(
                            "@reserva",
                            idReserva
                        )

                        filasReserva =
                            cmdReserva.ExecuteNonQuery()

                    End Using


                    If filasReserva = 0 Then
                        Throw New Exception(
                            "La reserva no está disponible para realizar Check-in."
                        )
                    End If


                    ' ==================================
                    ' 2. CAMBIAR HABITACIÓN A OCUPADA
                    ' ==================================

                    Dim sqlHabitacion As String =
                        "UPDATE habitaciones h " &
                        "INNER JOIN detalle_reserva dr " &
                        "ON h.id_habitacion = dr.id_habitacion " &
                        "SET h.id_estado_habitacion = 3 " &
                        "WHERE dr.id_reserva = @reserva;"

                    Using cmdHabitacion As New MySqlCommand(
                        sqlHabitacion,
                        cn,
                        transaccion
                    )

                        cmdHabitacion.Parameters.AddWithValue(
                            "@reserva",
                            idReserva
                        )

                        cmdHabitacion.ExecuteNonQuery()

                    End Using


                    ' ==================================
                    ' CONFIRMAR TRANSACCIÓN
                    ' ==================================

                    transaccion.Commit()

                    Return True

                Catch

                    transaccion.Rollback()
                    Throw

                End Try

            End Using

        End Using

    End Function

    ' ==========================================
    ' LISTAR RESERVAS PARA CHECK-OUT
    ' ==========================================

    Public Function ListarReservasParaCheckOut() As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
            "SELECT r.id_reserva, " &
            "CONCAT(c.nombre, ' ', c.apellido) AS nombre_cliente, " &
            "r.fecha_entrada, " &
            "r.fecha_salida, " &
            "r.cantidad_huespedes, " &
            "r.total AS total_reserva, " &
            "IFNULL((" &
            "SELECT SUM(p.monto) " &
            "FROM pagos p " &
            "WHERE p.id_reserva = r.id_reserva" &
            "), 0) AS total_pagado, " &
            "GREATEST(" &
            "r.total - IFNULL((" &
            "SELECT SUM(p.monto) " &
            "FROM pagos p " &
            "WHERE p.id_reserva = r.id_reserva" &
            "), 0), 0" &
            ") AS saldo_pendiente, " &
            "r.fecha_hora_checkin, " &
            "er.nombre_estado AS estado_reserva, " &
            "h.id_habitacion, " &
            "h.numero_habitacion, " &
            "th.nombre_tipo AS tipo_habitacion " &
            "FROM reservas r " &
            "INNER JOIN clientes c " &
            "ON r.id_cliente = c.id_cliente " &
            "INNER JOIN estados_reserva er " &
            "ON r.id_estado_reserva = er.id_estado_reserva " &
            "INNER JOIN detalle_reserva dr " &
            "ON r.id_reserva = dr.id_reserva " &
            "INNER JOIN habitaciones h " &
            "ON dr.id_habitacion = h.id_habitacion " &
            "INNER JOIN tipos_habitacion th " &
            "ON h.id_tipo_habitacion = th.id_tipo_habitacion " &
            "WHERE r.id_estado_reserva = 4 " &
            "AND r.fecha_hora_checkin IS NOT NULL " &
            "AND r.fecha_hora_checkout IS NULL " &
            "ORDER BY r.fecha_entrada ASC, r.id_reserva ASC;"

        Using cn As MySqlConnection =
            conexionBD.ObtenerConexion()

            Using cmd As New MySqlCommand(sql, cn)

                cn.Open()

                Using adaptador As New MySqlDataAdapter(cmd)
                    adaptador.Fill(tabla)
                End Using

            End Using

        End Using

        Return tabla

    End Function

    ' ==========================================
    ' REALIZAR CHECK-OUT
    ' ==========================================

    Public Function RealizarCheckOut(
        idReserva As Integer,
        idUsuario As Integer
    ) As Boolean

        Using cn As MySqlConnection =
            conexionBD.ObtenerConexion()

            cn.Open()

            Using transaccion As MySqlTransaction =
                cn.BeginTransaction(IsolationLevel.ReadCommitted)

                Try
                    Using bloqueo As New MySqlCommand("SELECT total FROM reservas WHERE id_reserva=@id FOR UPDATE", cn, transaccion)
                        bloqueo.Parameters.AddWithValue("@id", idReserva)
                        Dim total = bloqueo.ExecuteScalar()
                        If total Is Nothing Then Throw New Exception("La reserva no existe.")
                        Using pagado As New MySqlCommand("SELECT IFNULL(SUM(monto),0) FROM pagos WHERE id_reserva=@id", cn, transaccion)
                            pagado.Parameters.AddWithValue("@id", idReserva)
                            If Convert.ToDecimal(total) > Convert.ToDecimal(pagado.ExecuteScalar()) Then
                                Throw New Exception("No puede realizar check-out con saldo pendiente.")
                            End If
                        End Using
                    End Using


                    ' ==================================
                    ' 1. FINALIZAR LA RESERVA
                    ' ==================================

                    Dim sqlReserva As String =
                        "UPDATE reservas " &
                        "SET id_estado_reserva = 5, " &
                        "fecha_hora_checkout = NOW(), " &
                        "id_usuario_checkout = @usuario " &
                        "WHERE id_reserva = @reserva " &
                        "AND id_estado_reserva = 4 " &
                        "AND fecha_hora_checkin IS NOT NULL " &
                        "AND fecha_hora_checkout IS NULL;"

                    Dim filasReserva As Integer

                    Using cmdReserva As New MySqlCommand(
                        sqlReserva,
                        cn,
                        transaccion
                    )

                        cmdReserva.Parameters.AddWithValue(
                            "@usuario",
                            idUsuario
                        )

                        cmdReserva.Parameters.AddWithValue(
                            "@reserva",
                            idReserva
                        )

                        filasReserva =
                            cmdReserva.ExecuteNonQuery()

                    End Using


                    If filasReserva = 0 Then

                        Throw New Exception(
                            "La reserva no está disponible para realizar Check-out."
                        )

                    End If


                    ' ==================================
                    ' 2. LIBERAR LA HABITACIÓN
                    ' ==================================

                    Dim sqlHabitacion As String =
                        "UPDATE habitaciones h " &
                        "INNER JOIN detalle_reserva dr " &
                        "ON h.id_habitacion = dr.id_habitacion " &
                        "SET h.id_estado_habitacion = 1 " &
                        "WHERE dr.id_reserva = @reserva;"

                    Using cmdHabitacion As New MySqlCommand(
                        sqlHabitacion,
                        cn,
                        transaccion
                    )

                        cmdHabitacion.Parameters.AddWithValue(
                            "@reserva",
                            idReserva
                        )

                        cmdHabitacion.ExecuteNonQuery()

                    End Using


                    ' ==================================
                    ' CONFIRMAR TRANSACCIÓN
                    ' ==================================

                    transaccion.Commit()

                    Return True

                Catch

                    transaccion.Rollback()
                    Throw

                End Try

            End Using

        End Using

    End Function

    ' ==========================================
    ' CONFIRMAR RESERVA
    ' ==========================================

    Public Function ConfirmarReserva(idReserva As Integer) As Boolean

        Using cn As MySqlConnection =
            conexionBD.ObtenerConexion()

            Dim sql As String =
                "UPDATE reservas " &
                "SET id_estado_reserva = 2 " &
                "WHERE id_reserva = @reserva " &
                "AND id_estado_reserva = 1;"

            Using cmd As New MySqlCommand(sql, cn)

                cmd.Parameters.AddWithValue(
                    "@reserva",
                    idReserva
                )

                cn.Open()

                Return cmd.ExecuteNonQuery() > 0

            End Using

        End Using

    End Function

    ' ==========================================
    ' OBTENER DATOS PARA COMPROBANTE DE CHECK-OUT
    ' ==========================================

    Public Function ObtenerComprobanteCheckOut(
    idReserva As Integer
) As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
        "SELECT " &
        "r.id_reserva, " &
        "CONCAT(c.nombre, ' ', c.apellido) AS nombre_cliente, " &
        "r.fecha_entrada, " &
        "r.fecha_salida, " &
        "r.cantidad_huespedes, " &
        "r.subtotal, " &
        "r.descuento, " &
        "r.impuestos, " &
        "r.total AS total_hospedaje, " &
        "r.fecha_hora_checkin, " &
        "r.fecha_hora_checkout, " &
        "h.numero_habitacion, " &
        "th.nombre_tipo AS tipo_habitacion, " &
        "u.nombre_usuario AS usuario_checkout, " &
        "IFNULL((SELECT SUM(ds.subtotal) FROM detalle_servicios ds WHERE ds.id_reserva = r.id_reserva), 0) AS total_servicios, " &
        "r.total AS total_estadia, " &
        "IFNULL((SELECT SUM(p.monto) FROM pagos p WHERE p.id_reserva = r.id_reserva), 0) AS total_pagado " &
        "FROM reservas r " &
        "INNER JOIN clientes c ON r.id_cliente = c.id_cliente " &
        "INNER JOIN detalle_reserva dr ON r.id_reserva = dr.id_reserva " &
        "INNER JOIN habitaciones h ON dr.id_habitacion = h.id_habitacion " &
        "INNER JOIN tipos_habitacion th ON h.id_tipo_habitacion = th.id_tipo_habitacion " &
        "LEFT JOIN usuarios u ON r.id_usuario_checkout = u.id_usuario " &
        "WHERE r.id_reserva = @reserva " &
        "AND r.fecha_hora_checkout IS NOT NULL " &
        "LIMIT 1;"

        Using cn As MySqlConnection =
        conexionBD.ObtenerConexion()

            Using cmd As New MySqlCommand(sql, cn)

                cmd.Parameters.AddWithValue(
                "@reserva",
                idReserva
            )

                cn.Open()

                Using adaptador As New MySqlDataAdapter(cmd)
                    adaptador.Fill(tabla)
                End Using

            End Using

        End Using

        Return tabla

    End Function

    Public Function CancelarReserva(idReserva As Integer, idUsuario As Integer) As Boolean
        Using cn = conexionBD.ObtenerConexion()
            cn.Open()
            Using tx = cn.BeginTransaction(IsolationLevel.ReadCommitted)
                Try
                    Using cmd As New MySqlCommand("SELECT id_estado_reserva FROM reservas WHERE id_reserva=@id FOR UPDATE", cn, tx)
                        cmd.Parameters.AddWithValue("@id", idReserva)
                        Dim estado = cmd.ExecuteScalar()
                        If estado Is Nothing OrElse (Convert.ToInt32(estado) <> 1 AndAlso Convert.ToInt32(estado) <> 2) Then
                            Throw New Exception("Solo se pueden cancelar reservas pendientes o confirmadas sin check-in.")
                        End If
                    End Using
                    Using cmd As New MySqlCommand("SELECT (SELECT COUNT(*) FROM pagos WHERE id_reserva=@id) + (SELECT COUNT(*) FROM detalle_servicios WHERE id_reserva=@id)", cn, tx)
                        cmd.Parameters.AddWithValue("@id", idReserva)
                        If Convert.ToInt32(cmd.ExecuteScalar()) > 0 Then
                            Throw New Exception("No se puede cancelar una reserva con pagos o servicios. Debe resolver sus cargos y devoluciones antes de cancelarla.")
                        End If
                    End Using
                    Using cmd As New MySqlCommand("UPDATE reservas SET id_estado_reserva=3 WHERE id_reserva=@id AND fecha_hora_checkin IS NULL", cn, tx)
                        cmd.Parameters.AddWithValue("@id", idReserva)
                        If cmd.ExecuteNonQuery() <> 1 Then Throw New Exception("La reserva ya tiene check-in.")
                    End Using
                    Using cmd As New MySqlCommand("INSERT INTO auditoria (id_usuario,accion,tabla_afectada,id_registro_afectado,detalle) VALUES (@usuario,'Cancelar reserva','reservas',@id,'Cancelación sin pagos ni servicios')", cn, tx)
                        cmd.Parameters.AddWithValue("@usuario", idUsuario)
                        cmd.Parameters.AddWithValue("@id", idReserva)
                        cmd.ExecuteNonQuery()
                    End Using
                    tx.Commit()
                    Return True
                Catch
                    tx.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Function
End Class
