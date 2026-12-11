Imports MySql.Data.MySqlClient
Imports System.Data

Public Class ClienteDAL

    Private ReadOnly conexionBD As New Conexion()

    Public Function ListarClientesInactivos() As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
        "SELECT c.id_cliente, c.nombre, c.apellido, " &
        "c.documento_identidad, c.id_pais, " &
        "p.nombre AS nombre_pais, " &
        "c.telefono, c.correo_electronico, " &
        "c.direccion, c.fecha_registro, c.activo " &
        "FROM clientes c " &
        "LEFT JOIN pais p ON c.id_pais = p.id_pais " &
        "WHERE c.activo = 0 " &
        "ORDER BY c.id_cliente DESC;"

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

    Public Function ObtenerPorDocumento(documento As String) As DataRow

        Dim tabla As New DataTable()

        Dim sql As String =
        "SELECT id_cliente, nombre, apellido, " &
        "documento_identidad, activo " &
        "FROM clientes " &
        "WHERE documento_identidad = @documento " &
        "LIMIT 1;"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()

            Using cmd As New MySqlCommand(sql, cn)

                cmd.Parameters.AddWithValue(
                "@documento",
                documento
            )

                cn.Open()

                Using adaptador As New MySqlDataAdapter(cmd)
                    adaptador.Fill(tabla)
                End Using

            End Using

        End Using

        If tabla.Rows.Count > 0 Then
            Return tabla.Rows(0)
        End If

        Return Nothing

    End Function


    Public Function Reactivar(idCliente As Integer) As Boolean

        Dim sql As String =
        "UPDATE clientes " &
        "SET activo = 1 " &
        "WHERE id_cliente = @id;"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()

            Using cmd As New MySqlCommand(sql, cn)

                cmd.Parameters.AddWithValue(
                "@id",
                idCliente
            )

                cn.Open()

                Return cmd.ExecuteNonQuery() > 0

            End Using

        End Using

    End Function


    Public Function ListarClientes() As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
            "SELECT c.id_cliente, c.nombre, c.apellido, " &
            "c.documento_identidad, c.id_pais, " &
            "p.nombre AS nombre_pais, " &
            "c.telefono, c.correo_electronico, " &
            "c.direccion, c.fecha_registro, c.activo " &
            "FROM clientes c " &
            "LEFT JOIN pais p ON c.id_pais = p.id_pais " &
            "WHERE c.activo = 1 " &
            "ORDER BY c.id_cliente DESC;"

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


    Public Function BuscarClientes(texto As String) As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
            "SELECT c.id_cliente, c.nombre, c.apellido, " &
            "c.documento_identidad, c.id_pais, " &
            "p.nombre AS nombre_pais, " &
            "c.telefono, c.correo_electronico, " &
            "c.direccion, c.fecha_registro, c.activo " &
            "FROM clientes c " &
            "LEFT JOIN pais p ON c.id_pais = p.id_pais " &
            "WHERE c.activo = 1 " &
            "AND (" &
            "c.nombre LIKE @texto " &
            "OR c.apellido LIKE @texto " &
            "OR c.documento_identidad LIKE @texto " &
            "OR c.correo_electronico LIKE @texto " &
            "OR p.nombre LIKE @texto" &
            ") " &
            "ORDER BY c.id_cliente DESC;"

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


    Public Function Insertar(cliente As Cliente) As Boolean

        Dim sql As String =
            "INSERT INTO clientes " &
            "(nombre, apellido, documento_identidad, id_pais, " &
            "telefono, correo_electronico, direccion, activo) " &
            "VALUES " &
            "(@nombre, @apellido, @documento, @idPais, " &
            "@telefono, @correo, @direccion, 1);"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()

            Using cmd As New MySqlCommand(sql, cn)

                cmd.Parameters.AddWithValue("@nombre", cliente.Nombre)
                cmd.Parameters.AddWithValue("@apellido", cliente.Apellido)
                cmd.Parameters.AddWithValue("@documento", cliente.DocumentoIdentidad)
                cmd.Parameters.AddWithValue("@idPais", cliente.IdPais)
                cmd.Parameters.AddWithValue("@telefono", cliente.Telefono)
                cmd.Parameters.AddWithValue("@correo", cliente.CorreoElectronico)
                cmd.Parameters.AddWithValue("@direccion", cliente.Direccion)

                cn.Open()

                Return cmd.ExecuteNonQuery() > 0

            End Using

        End Using

    End Function


    Public Function Actualizar(cliente As Cliente) As Boolean

        Dim sql As String =
            "UPDATE clientes SET " &
            "nombre = @nombre, " &
            "apellido = @apellido, " &
            "documento_identidad = @documento, " &
            "id_pais = @idPais, " &
            "telefono = @telefono, " &
            "correo_electronico = @correo, " &
            "direccion = @direccion " &
            "WHERE id_cliente = @id;"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()

            Using cmd As New MySqlCommand(sql, cn)

                cmd.Parameters.AddWithValue("@nombre", cliente.Nombre)
                cmd.Parameters.AddWithValue("@apellido", cliente.Apellido)
                cmd.Parameters.AddWithValue("@documento", cliente.DocumentoIdentidad)
                cmd.Parameters.AddWithValue("@idPais", cliente.IdPais)
                cmd.Parameters.AddWithValue("@telefono", cliente.Telefono)
                cmd.Parameters.AddWithValue("@correo", cliente.CorreoElectronico)
                cmd.Parameters.AddWithValue("@direccion", cliente.Direccion)
                cmd.Parameters.AddWithValue("@id", cliente.IdCliente)

                cn.Open()

                Return cmd.ExecuteNonQuery() > 0

            End Using

        End Using

    End Function


    Public Function Desactivar(idCliente As Integer) As Boolean

        Dim sql As String =
            "UPDATE clientes " &
            "SET activo = 0 " &
            "WHERE id_cliente = @id;"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()

            Using cmd As New MySqlCommand(sql, cn)

                cmd.Parameters.AddWithValue("@id", idCliente)

                cn.Open()

                Return cmd.ExecuteNonQuery() > 0

            End Using

        End Using

    End Function

End Class