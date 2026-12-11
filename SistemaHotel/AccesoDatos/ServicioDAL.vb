Imports MySql.Data.MySqlClient
Imports System.Data

Public Class ServicioDAL

    Private ReadOnly conexionBD As New Conexion()

    Public Function ListarServicios() As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
            "SELECT id_servicio, nombre_servicio, descripcion, precio, activo " &
            "FROM servicios " &
            "WHERE activo = 1 " &
            "ORDER BY nombre_servicio ASC;"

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

    Public Function ListarServiciosInactivos() As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
            "SELECT id_servicio, nombre_servicio, descripcion, precio, activo " &
            "FROM servicios " &
            "WHERE activo = 0 " &
            "ORDER BY nombre_servicio ASC;"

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

    Public Function BuscarServicios(texto As String) As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
            "SELECT id_servicio, nombre_servicio, descripcion, precio, activo " &
            "FROM servicios " &
            "WHERE activo = 1 " &
            "AND (nombre_servicio LIKE @texto OR descripcion LIKE @texto) " &
            "ORDER BY nombre_servicio ASC;"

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

    Public Function ExisteNombreServicio(
        nombreServicio As String,
        Optional idExcluir As Integer = 0
    ) As Boolean

        Dim sql As String =
            "SELECT COUNT(*) " &
            "FROM servicios " &
            "WHERE nombre_servicio = @nombre " &
            "AND (@idExcluir = 0 OR id_servicio <> @idExcluir);"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()
            Using cmd As New MySqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@nombre", nombreServicio)
                cmd.Parameters.AddWithValue("@idExcluir", idExcluir)
                cn.Open()
                Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
            End Using
        End Using

    End Function

    Public Function ObtenerPrecioServicio(idServicio As Integer) As Decimal

        Dim sql As String =
            "SELECT precio " &
            "FROM servicios " &
            "WHERE id_servicio = @servicio AND activo = 1;"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()
            Using cmd As New MySqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@servicio", idServicio)
                cn.Open()

                Dim resultado As Object = cmd.ExecuteScalar()

                If resultado Is Nothing OrElse Convert.IsDBNull(resultado) Then
                    Throw New Exception("El servicio seleccionado no está disponible.")
                End If

                Return Convert.ToDecimal(resultado)
            End Using
        End Using

    End Function

    Public Function ListarReservasActivas() As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
            "SELECT r.id_reserva, CONCAT('Reserva #', r.id_reserva, ' - ', c.nombre, ' ', c.apellido, " &
            "' - ', er.nombre_estado) AS descripcion_lista, er.nombre_estado " &
            "FROM reservas r " &
            "INNER JOIN clientes c ON c.id_cliente = r.id_cliente " &
            "INNER JOIN estados_reserva er ON er.id_estado_reserva = r.id_estado_reserva " &
            "WHERE er.nombre_estado IN ('Pendiente', 'Confirmada', 'En curso') " &
            "ORDER BY r.id_reserva DESC;"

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

    Public Function ListarDetalleServicios() As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
            "SELECT ds.id_detalle_servicio, ds.id_reserva, s.nombre_servicio, " &
            "ds.cantidad, ds.precio_unitario, ds.subtotal, ds.fecha_registro, " &
            "CONCAT(c.nombre, ' ', c.apellido) AS nombre_cliente " &
            "FROM detalle_servicios ds " &
            "INNER JOIN servicios s ON s.id_servicio = ds.id_servicio " &
            "INNER JOIN reservas r ON r.id_reserva = ds.id_reserva " &
            "INNER JOIN clientes c ON c.id_cliente = r.id_cliente " &
            "ORDER BY ds.fecha_registro DESC, ds.id_detalle_servicio DESC;"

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

    ' ==========================================
    ' LISTAR SERVICIOS DE UNA RESERVA
    ' ==========================================

    Public Function ListarServiciosReserva(
    idReserva As Integer
) As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
        "SELECT " &
        "s.nombre_servicio AS servicio, " &
        "ds.cantidad, " &
        "ds.precio_unitario, " &
        "ds.subtotal " &
        "FROM detalle_servicios ds " &
        "INNER JOIN servicios s " &
        "ON s.id_servicio = ds.id_servicio " &
        "WHERE ds.id_reserva = @reserva " &
        "ORDER BY ds.fecha_registro ASC, ds.id_detalle_servicio ASC;"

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

    Public Function Insertar(servicio As Servicio) As Boolean

        Dim sql As String =
            "INSERT INTO servicios " &
            "(nombre_servicio, descripcion, precio, activo) " &
            "VALUES " &
            "(@nombre, @descripcion, @precio, 1);"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()
            Using cmd As New MySqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@nombre", servicio.NombreServicio)
                cmd.Parameters.AddWithValue("@descripcion", servicio.Descripcion)
                cmd.Parameters.AddWithValue("@precio", servicio.Precio)
                cn.Open()
                Return cmd.ExecuteNonQuery() > 0
            End Using
        End Using

    End Function

    Public Function Actualizar(servicio As Servicio) As Boolean

        Dim sql As String =
            "UPDATE servicios SET " &
            "nombre_servicio = @nombre, " &
            "descripcion = @descripcion, " &
            "precio = @precio " &
            "WHERE id_servicio = @id;"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()
            Using cmd As New MySqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@nombre", servicio.NombreServicio)
                cmd.Parameters.AddWithValue("@descripcion", servicio.Descripcion)
                cmd.Parameters.AddWithValue("@precio", servicio.Precio)
                cmd.Parameters.AddWithValue("@id", servicio.IdServicio)
                cn.Open()
                Return cmd.ExecuteNonQuery() > 0
            End Using
        End Using

    End Function

    Public Function Desactivar(idServicio As Integer) As Boolean

        Dim sql As String =
            "UPDATE servicios " &
            "SET activo = 0 " &
            "WHERE id_servicio = @id;"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()
            Using cmd As New MySqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@id", idServicio)
                cn.Open()
                Return cmd.ExecuteNonQuery() > 0
            End Using
        End Using

    End Function

    Public Function Reactivar(idServicio As Integer) As Boolean

        Dim sql As String =
            "UPDATE servicios " &
            "SET activo = 1 " &
            "WHERE id_servicio = @id;"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()
            Using cmd As New MySqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@id", idServicio)
                cn.Open()
                Return cmd.ExecuteNonQuery() > 0
            End Using
        End Using

    End Function

    Public Function AgregarServicioAReserva(detalle As DetalleServicio) As Boolean

        Dim sql As String =
            "INSERT INTO detalle_servicios " &
            "(id_reserva, id_servicio, cantidad, precio_unitario, subtotal) " &
            "VALUES " &
            "(@reserva, @servicio, @cantidad, @precio, @subtotal);"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()
            cn.Open()
            Using tx = cn.BeginTransaction(IsolationLevel.ReadCommitted)
                Try
                    Using bloqueo As New MySqlCommand("SELECT id_estado_reserva FROM reservas WHERE id_reserva=@id FOR UPDATE", cn, tx)
                        bloqueo.Parameters.AddWithValue("@id", detalle.IdReserva)
                        Dim estado = bloqueo.ExecuteScalar()
                        If estado Is Nothing OrElse Not {1, 2, 4}.Contains(Convert.ToInt32(estado)) Then
                            Throw New Exception("La reserva ya no admite pagos ni servicios.")
                        End If
                    End Using
            Using cmd As New MySqlCommand(sql, cn, tx)
                cmd.Parameters.AddWithValue("@reserva", detalle.IdReserva)
                cmd.Parameters.AddWithValue("@servicio", detalle.IdServicio)
                cmd.Parameters.AddWithValue("@cantidad", detalle.Cantidad)
                cmd.Parameters.AddWithValue("@precio", detalle.PrecioUnitario)
                cmd.Parameters.AddWithValue("@subtotal", detalle.Subtotal)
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
