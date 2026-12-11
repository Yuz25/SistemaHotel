Imports MySql.Data.MySqlClient
Imports System.Data

Public Class PagoDAL

    Private ReadOnly conexionBD As New Conexion()

    Public Function ListarReservasConSaldo() As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
    "SELECT " &
    "r.id_reserva, " &
    "c.nombre, " &
    "c.apellido, " &
    "r.total, " &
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
    "er.nombre_estado AS estado_reserva, " &
    "CONCAT(" &
    "'Reserva #', r.id_reserva, " &
    "' - ', c.nombre, ' ', c.apellido, " &
    "' - Saldo B/.', FORMAT(" &
    "GREATEST(" &
    "r.total - IFNULL((" &
    "SELECT SUM(p.monto) " &
    "FROM pagos p " &
    "WHERE p.id_reserva = r.id_reserva" &
    "), 0), 0), 2)" &
    ") AS descripcion_lista " &
    "FROM reservas r " &
    "INNER JOIN clientes c " &
    "ON c.id_cliente = r.id_cliente " &
    "INNER JOIN estados_reserva er " &
    "ON er.id_estado_reserva = r.id_estado_reserva " &
    "WHERE er.nombre_estado <> 'Cancelada' " &
    "AND (r.total - IFNULL((" &
    "SELECT SUM(p.monto) " &
    "FROM pagos p " &
    "WHERE p.id_reserva = r.id_reserva" &
    "), 0)) > 0.00 " &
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

    Public Function ListarMetodosPago() As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
            "SELECT id_metodo_pago, nombre_metodo " &
            "FROM metodos_pago " &
            "ORDER BY nombre_metodo ASC;"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()
            Using cmd As New MySqlCommand(sql, cn)
                cn.Open()
                Using adaptador As New MySqlDataAdapter(cmd)
                    adaptador.Fill(tabla)
                End Using
            End Using
        End Using

        Return tabla

    End Function

    Public Function ListarPagos() As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
            "SELECT p.id_pago, p.id_reserva, p.fecha_pago, p.monto, " &
            "mp.nombre_metodo, p.justificacion_excedente, " &
            "CONCAT(c.nombre, ' ', c.apellido) AS nombre_cliente, " &
            "u.nombre_usuario AS usuario_registro " &
            "FROM pagos p " &
            "INNER JOIN reservas r ON r.id_reserva = p.id_reserva " &
            "INNER JOIN clientes c ON c.id_cliente = r.id_cliente " &
            "INNER JOIN metodos_pago mp ON mp.id_metodo_pago = p.id_metodo_pago " &
            "LEFT JOIN usuarios u ON u.id_usuario = p.id_usuario_registro " &
            "ORDER BY p.fecha_pago DESC, p.id_pago DESC;"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()
            Using cmd As New MySqlCommand(sql, cn)
                cn.Open()
                Using adaptador As New MySqlDataAdapter(cmd)
                    adaptador.Fill(tabla)
                End Using
            End Using
        End Using

        Return tabla

    End Function

    Public Function BuscarPagos(texto As String) As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
            "SELECT p.id_pago, p.id_reserva, p.fecha_pago, p.monto, " &
            "mp.nombre_metodo, p.justificacion_excedente, " &
            "CONCAT(c.nombre, ' ', c.apellido) AS nombre_cliente, " &
            "u.nombre_usuario AS usuario_registro " &
            "FROM pagos p " &
            "INNER JOIN reservas r ON r.id_reserva = p.id_reserva " &
            "INNER JOIN clientes c ON c.id_cliente = r.id_cliente " &
            "INNER JOIN metodos_pago mp ON mp.id_metodo_pago = p.id_metodo_pago " &
            "LEFT JOIN usuarios u ON u.id_usuario = p.id_usuario_registro " &
            "WHERE CAST(p.id_pago AS CHAR) LIKE @texto " &
            "OR CAST(p.id_reserva AS CHAR) LIKE @texto " &
            "OR c.nombre LIKE @texto " &
            "OR c.apellido LIKE @texto " &
            "OR mp.nombre_metodo LIKE @texto " &
            "ORDER BY p.fecha_pago DESC, p.id_pago DESC;"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()
            Using cmd As New MySqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@texto", "%" & texto & "%")
                cn.Open()
                Using adaptador As New MySqlDataAdapter(cmd)
                    adaptador.Fill(tabla)
                End Using
            End Using
        End Using

        Return tabla

    End Function

    Public Function ObtenerSaldoReserva(idReserva As Integer) As Decimal

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()

            Dim sql As String =
            "SELECT GREATEST(" &
            "r.total - IFNULL((" &
            "SELECT SUM(p.monto) " &
            "FROM pagos p " &
            "WHERE p.id_reserva = r.id_reserva" &
            "), 0), 0) AS saldo_pendiente " &
            "FROM reservas r " &
            "WHERE r.id_reserva = @reserva;"

            Using cmd As New MySqlCommand(sql, cn)

                cmd.Parameters.AddWithValue("@reserva", idReserva)

                cn.Open()

                Dim resultado As Object = cmd.ExecuteScalar()

                If resultado Is Nothing OrElse
               Convert.IsDBNull(resultado) Then

                    Throw New Exception(
                    "No se encontró la reserva seleccionada."
                )

                End If

                Return Convert.ToDecimal(resultado)

            End Using

        End Using

    End Function

    Public Function Insertar(pago As Pago) As Boolean

        Dim sql As String =
            "INSERT INTO pagos " &
            "(id_reserva, monto, id_metodo_pago, id_usuario_registro, justificacion_excedente) " &
            "VALUES " &
            "(@reserva, @monto, @metodo, @usuario, @justificacion);"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()
            cn.Open()
            Using tx = cn.BeginTransaction(IsolationLevel.ReadCommitted)
                Try
                    Using bloqueo As New MySqlCommand("SELECT id_estado_reserva FROM reservas WHERE id_reserva=@id FOR UPDATE", cn, tx)
                        bloqueo.Parameters.AddWithValue("@id", pago.IdReserva)
                        Dim estado = bloqueo.ExecuteScalar()
                        If estado Is Nothing OrElse Not {1, 2, 4}.Contains(Convert.ToInt32(estado)) Then
                            Throw New Exception("La reserva ya no admite pagos ni servicios.")
                        End If
                    End Using
            Using cmd As New MySqlCommand(sql, cn, tx)
                cmd.Parameters.AddWithValue("@reserva", pago.IdReserva)
                cmd.Parameters.AddWithValue("@monto", pago.Monto)
                cmd.Parameters.AddWithValue("@metodo", pago.IdMetodoPago)

                If pago.IdUsuarioRegistro.HasValue Then
                    cmd.Parameters.AddWithValue("@usuario", pago.IdUsuarioRegistro.Value)
                Else
                    cmd.Parameters.AddWithValue("@usuario", DBNull.Value)
                End If

                If String.IsNullOrWhiteSpace(pago.JustificacionExcedente) Then
                    cmd.Parameters.AddWithValue("@justificacion", DBNull.Value)
                Else
                    cmd.Parameters.AddWithValue("@justificacion", pago.JustificacionExcedente.Trim())
                End If

                Dim resultado = cmd.ExecuteNonQuery() > 0
                tx.Commit()
                Return resultado
            End Using
                Catch
                    tx.Rollback()
                    Throw
                End Try
            End Using
        End Using

    End Function

End Class
