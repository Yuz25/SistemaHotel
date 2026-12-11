Imports MySql.Data.MySqlClient
Imports System.Data

Public Class EstadoHabitacionDAL

    Private ReadOnly conexionBD As New Conexion()

    Public Function ListarEstadosHabitacion() As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
            "SELECT id_estado_habitacion, nombre_estado " &
            "FROM estados_habitacion " &
            "ORDER BY id_estado_habitacion ASC;"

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

End Class