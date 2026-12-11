Imports MySql.Data.MySqlClient
Imports System.Data

Public Class RolDAL

    Private ReadOnly conexionBD As New Conexion()

    Public Function ListarRoles() As DataTable

        Dim tabla As New DataTable()
        Dim sql As String =
            "SELECT id_rol, nombre_rol, descripcion " &
            "FROM roles " &
            "ORDER BY nombre_rol ASC;"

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
