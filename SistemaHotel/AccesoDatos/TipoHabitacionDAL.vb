Imports MySql.Data.MySqlClient
Imports System.Data

Public Class TipoHabitacionDAL

    Private ReadOnly conexionBD As New Conexion()

    Public Function ListarTiposHabitacion() As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
            "SELECT id_tipo_habitacion, nombre_tipo, descripcion, " &
            "capacidad_maxima, precio_base " &
            "FROM tipos_habitacion " &
            "ORDER BY nombre_tipo ASC;"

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

End Class