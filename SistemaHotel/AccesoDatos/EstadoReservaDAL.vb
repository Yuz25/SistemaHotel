Imports MySql.Data.MySqlClient
Imports System.Data

Public Class EstadoReservaDAL

    Private ReadOnly conexionBD As New Conexion()

    Public Function ListarEstadosReserva() As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
            "SELECT id_estado_reserva, nombre_estado " &
            "FROM estados_reserva " &
            "ORDER BY id_estado_reserva ASC;"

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