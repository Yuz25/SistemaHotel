Imports MySql.Data.MySqlClient
Imports System.Data

Public Class HabitacionDAL

    Public Function ExisteNumeroHabitacion(
    numeroHabitacion As String,
    Optional idExcluir As Integer = 0
) As Boolean

        Dim sql As String =
        "SELECT COUNT(*) " &
        "FROM habitaciones " &
        "WHERE numero_habitacion = @numero " &
        "AND (@idExcluir = 0 OR id_habitacion <> @idExcluir);"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()

            Using cmd As New MySqlCommand(sql, cn)

                cmd.Parameters.AddWithValue(
                "@numero",
                numeroHabitacion
            )

                cmd.Parameters.AddWithValue(
                "@idExcluir",
                idExcluir
            )

                cn.Open()

                Dim cantidad As Integer =
                Convert.ToInt32(cmd.ExecuteScalar())

                Return cantidad > 0

            End Using

        End Using

    End Function

    Private ReadOnly conexionBD As New Conexion()


    Public Function ListarHabitaciones() As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
            "SELECT h.id_habitacion, h.numero_habitacion, " &
            "h.id_tipo_habitacion, th.nombre_tipo AS tipo_habitacion, " &
            "h.capacidad, h.precio_noche, " &
            "h.id_estado_habitacion, eh.nombre_estado AS estado_habitacion, " &
            "h.activo, h.descripcion " &
            "FROM habitaciones h " &
            "INNER JOIN tipos_habitacion th " &
            "ON h.id_tipo_habitacion = th.id_tipo_habitacion " &
            "INNER JOIN estados_habitacion eh " &
            "ON h.id_estado_habitacion = eh.id_estado_habitacion " &
            "WHERE h.activo = 1 " &
            "ORDER BY h.numero_habitacion ASC;"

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


    Public Function BuscarHabitaciones(texto As String) As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
            "SELECT h.id_habitacion, h.numero_habitacion, " &
            "h.id_tipo_habitacion, th.nombre_tipo AS tipo_habitacion, " &
            "h.capacidad, h.precio_noche, " &
            "h.id_estado_habitacion, eh.nombre_estado AS estado_habitacion, " &
            "h.activo, h.descripcion " &
            "FROM habitaciones h " &
            "INNER JOIN tipos_habitacion th " &
            "ON h.id_tipo_habitacion = th.id_tipo_habitacion " &
            "INNER JOIN estados_habitacion eh " &
            "ON h.id_estado_habitacion = eh.id_estado_habitacion " &
            "WHERE h.activo = 1 " &
            "AND (" &
            "h.numero_habitacion LIKE @texto " &
            "OR th.nombre_tipo LIKE @texto " &
            "OR eh.nombre_estado LIKE @texto " &
            "OR h.descripcion LIKE @texto" &
            ") " &
            "ORDER BY h.numero_habitacion ASC;"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()

            Using cmd As New MySqlCommand(sql, cn)

                cmd.Parameters.AddWithValue(
                    "@texto",
                    "%" & texto & "%"
                )

                cn.Open()

                Using adaptador As New MySqlDataAdapter(cmd)
                    adaptador.Fill(tabla)
                End Using

            End Using

        End Using

        Return tabla

    End Function

    ' ==========================================
    ' HABITACIONES DISPONIBLES POR FECHAS
    ' ==========================================

    Public Function ListarHabitacionesDisponibles(
    fechaEntrada As DateTime,
    fechaSalida As DateTime
) As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
        "SELECT h.id_habitacion, h.numero_habitacion, " &
        "h.id_tipo_habitacion, " &
        "th.nombre_tipo AS tipo_habitacion, " &
        "h.capacidad, h.precio_noche, " &
        "h.id_estado_habitacion, " &
        "eh.nombre_estado AS estado_habitacion, " &
        "h.descripcion " &
        "FROM habitaciones h " &
        "INNER JOIN tipos_habitacion th " &
        "ON h.id_tipo_habitacion = th.id_tipo_habitacion " &
        "INNER JOIN estados_habitacion eh " &
        "ON h.id_estado_habitacion = eh.id_estado_habitacion " &
        "WHERE h.activo = 1 " &
        "AND eh.nombre_estado <> 'En mantenimiento' " &
        "AND NOT EXISTS (" &
        "SELECT 1 " &
        "FROM detalle_reserva dr " &
        "INNER JOIN reservas r " &
        "ON dr.id_reserva = r.id_reserva " &
        "INNER JOIN estados_reserva er " &
        "ON r.id_estado_reserva = er.id_estado_reserva " &
        "WHERE dr.id_habitacion = h.id_habitacion " &
        "AND er.nombre_estado IN " &
        "('Pendiente', 'Confirmada', 'En curso') " &
        "AND r.fecha_entrada < @fechaSalida " &
        "AND r.fecha_salida > @fechaEntrada" &
        ") " &
        "ORDER BY h.numero_habitacion ASC;"

        Using cn As MySqlConnection =
        conexionBD.ObtenerConexion()

            Using cmd As New MySqlCommand(sql, cn)

                cmd.Parameters.AddWithValue(
                "@fechaEntrada",
                fechaEntrada.Date
            )

                cmd.Parameters.AddWithValue(
                "@fechaSalida",
                fechaSalida.Date
            )

                cn.Open()

                Using adaptador As New MySqlDataAdapter(cmd)
                    adaptador.Fill(tabla)
                End Using

            End Using

        End Using

        Return tabla

    End Function

    Public Function Insertar(habitacion As Habitacion) As Boolean

        Dim sql As String =
            "INSERT INTO habitaciones " &
            "(numero_habitacion, id_tipo_habitacion, capacidad, " &
            "precio_noche, id_estado_habitacion, activo, descripcion) " &
            "VALUES " &
            "(@numero, @tipo, @capacidad, @precio, @estado, 1, @descripcion);"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()

            Using cmd As New MySqlCommand(sql, cn)

                cmd.Parameters.AddWithValue(
                    "@numero",
                    habitacion.NumeroHabitacion
                )

                cmd.Parameters.AddWithValue(
                    "@tipo",
                    habitacion.IdTipoHabitacion
                )

                cmd.Parameters.AddWithValue(
                    "@capacidad",
                    habitacion.Capacidad
                )

                cmd.Parameters.AddWithValue(
                    "@precio",
                    habitacion.PrecioNoche
                )

                cmd.Parameters.AddWithValue(
                    "@estado",
                    habitacion.IdEstadoHabitacion
                )

                cmd.Parameters.AddWithValue(
                    "@descripcion",
                    habitacion.Descripcion
                )

                cn.Open()

                Return cmd.ExecuteNonQuery() > 0

            End Using

        End Using

    End Function


    Public Function Actualizar(habitacion As Habitacion) As Boolean

        Dim sql As String =
            "UPDATE habitaciones SET " &
            "numero_habitacion = @numero, " &
            "id_tipo_habitacion = @tipo, " &
            "capacidad = @capacidad, " &
            "precio_noche = @precio, " &
            "id_estado_habitacion = @estado, " &
            "descripcion = @descripcion " &
            "WHERE id_habitacion = @id;"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()

            Using cmd As New MySqlCommand(sql, cn)

                cmd.Parameters.AddWithValue(
                    "@numero",
                    habitacion.NumeroHabitacion
                )

                cmd.Parameters.AddWithValue(
                    "@tipo",
                    habitacion.IdTipoHabitacion
                )

                cmd.Parameters.AddWithValue(
                    "@capacidad",
                    habitacion.Capacidad
                )

                cmd.Parameters.AddWithValue(
                    "@precio",
                    habitacion.PrecioNoche
                )

                cmd.Parameters.AddWithValue(
                    "@estado",
                    habitacion.IdEstadoHabitacion
                )

                cmd.Parameters.AddWithValue(
                    "@descripcion",
                    habitacion.Descripcion
                )

                cmd.Parameters.AddWithValue(
                    "@id",
                    habitacion.IdHabitacion
                )

                cn.Open()

                Return cmd.ExecuteNonQuery() > 0

            End Using

        End Using

    End Function


    Public Function Desactivar(idHabitacion As Integer) As Boolean

        Dim sql As String =
            "UPDATE habitaciones " &
            "SET activo = 0 " &
            "WHERE id_habitacion = @id;"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()

            Using cmd As New MySqlCommand(sql, cn)

                cmd.Parameters.AddWithValue(
                    "@id",
                    idHabitacion
                )

                cn.Open()

                Return cmd.ExecuteNonQuery() > 0

            End Using

        End Using

    End Function

    Public Function ListarHabitacionesInactivas() As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
            "SELECT h.id_habitacion, h.numero_habitacion, " &
            "h.id_tipo_habitacion, th.nombre_tipo AS tipo_habitacion, " &
            "h.capacidad, h.precio_noche, " &
            "h.id_estado_habitacion, eh.nombre_estado AS estado_habitacion, " &
            "h.activo, h.descripcion " &
            "FROM habitaciones h " &
            "INNER JOIN tipos_habitacion th " &
            "ON h.id_tipo_habitacion = th.id_tipo_habitacion " &
            "INNER JOIN estados_habitacion eh " &
            "ON h.id_estado_habitacion = eh.id_estado_habitacion " &
            "WHERE h.activo = 0 " &
            "ORDER BY h.numero_habitacion ASC;"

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


    Public Function Reactivar(idHabitacion As Integer) As Boolean

        Dim sql As String =
            "UPDATE habitaciones " &
            "SET activo = 1 " &
            "WHERE id_habitacion = @id;"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()

            Using cmd As New MySqlCommand(sql, cn)

                cmd.Parameters.AddWithValue("@id", idHabitacion)

                cn.Open()

                Return cmd.ExecuteNonQuery() > 0

            End Using

        End Using

    End Function

End Class