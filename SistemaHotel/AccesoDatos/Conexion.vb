Imports MySql.Data.MySqlClient
Imports System.Configuration

Public Class Conexion

    Private ReadOnly cadenaConexion As String

    Public Sub New()
        cadenaConexion = ConfigurationManager.ConnectionStrings("ConexionHotel").ConnectionString
    End Sub

    Public Function ObtenerConexion() As MySqlConnection
        Return New MySqlConnection(cadenaConexion)
    End Function

End Class