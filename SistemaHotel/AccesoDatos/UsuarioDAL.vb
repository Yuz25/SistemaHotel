Imports MySql.Data.MySqlClient

Imports System.Data

Public Class UsuarioDAL

    Private ReadOnly conexionBD As New Conexion()

    Public Function ListarUsuarios() As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
            "SELECT u.id_usuario, u.nombre_usuario, u.primer_nombre, " &
            "u.segundo_nombre, u.primer_apellido, u.segundo_apellido, " &
            "u.correo_electronico, u.id_rol, r.nombre_rol, u.activo, " &
            "u.fecha_creacion, u.ultimo_acceso " &
            "FROM usuarios u " &
            "INNER JOIN roles r ON r.id_rol = u.id_rol " &
            "WHERE u.activo = 1 " &
            "ORDER BY u.primer_nombre ASC, u.primer_apellido ASC;"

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

    Public Function ListarUsuariosInactivos() As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
            "SELECT u.id_usuario, u.nombre_usuario, u.primer_nombre, " &
            "u.segundo_nombre, u.primer_apellido, u.segundo_apellido, " &
            "u.correo_electronico, u.id_rol, r.nombre_rol, u.activo, " &
            "u.fecha_creacion, u.ultimo_acceso " &
            "FROM usuarios u " &
            "INNER JOIN roles r ON r.id_rol = u.id_rol " &
            "WHERE u.activo = 0 " &
            "ORDER BY u.primer_nombre ASC, u.primer_apellido ASC;"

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

    Public Function BuscarUsuarios(texto As String) As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
            "SELECT u.id_usuario, u.nombre_usuario, u.primer_nombre, " &
            "u.segundo_nombre, u.primer_apellido, u.segundo_apellido, " &
            "u.correo_electronico, u.id_rol, r.nombre_rol, u.activo, " &
            "u.fecha_creacion, u.ultimo_acceso " &
            "FROM usuarios u " &
            "INNER JOIN roles r ON r.id_rol = u.id_rol " &
            "WHERE u.activo = 1 " &
            "AND (u.nombre_usuario LIKE @texto " &
            "OR u.primer_nombre LIKE @texto " &
            "OR u.primer_apellido LIKE @texto " &
            "OR u.correo_electronico LIKE @texto " &
            "OR r.nombre_rol LIKE @texto) " &
            "ORDER BY u.primer_nombre ASC, u.primer_apellido ASC;"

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

    Public Function ExisteNombreUsuario(
        nombreUsuario As String,
        Optional idExcluir As Integer = 0
    ) As Boolean

        Dim sql As String =
            "SELECT COUNT(*) " &
            "FROM usuarios " &
            "WHERE nombre_usuario = @usuario " &
            "AND (@idExcluir = 0 OR id_usuario <> @idExcluir);"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()
            Using cmd As New MySqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@usuario", nombreUsuario)
                cmd.Parameters.AddWithValue("@idExcluir", idExcluir)
                cn.Open()
                Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
            End Using
        End Using

    End Function

    Public Function ExisteCorreo(
        correo As String,
        Optional idExcluir As Integer = 0
    ) As Boolean

        If String.IsNullOrWhiteSpace(correo) Then
            Return False
        End If

        Dim sql As String =
            "SELECT COUNT(*) " &
            "FROM usuarios " &
            "WHERE correo_electronico = @correo " &
            "AND (@idExcluir = 0 OR id_usuario <> @idExcluir);"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()
            Using cmd As New MySqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@correo", correo)
                cmd.Parameters.AddWithValue("@idExcluir", idExcluir)
                cn.Open()
                Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
            End Using
        End Using

    End Function

    Public Function Insertar(usuario As Usuario) As Boolean

        Dim sql As String =
            "INSERT INTO usuarios " &
            "(nombre_usuario, contrasena_hash, primer_nombre, segundo_nombre, " &
            "primer_apellido, segundo_apellido, correo_electronico, id_rol, activo) " &
            "VALUES " &
            "(@usuario, @contrasena, @primerNombre, @segundoNombre, " &
            "@primerApellido, @segundoApellido, @correo, @rol, 1);"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()
            Using cmd As New MySqlCommand(sql, cn)
                AgregarParametrosUsuario(cmd, usuario)
                cmd.Parameters.AddWithValue("@contrasena", usuario.ContrasenaHash)
                cn.Open()
                Return cmd.ExecuteNonQuery() > 0
            End Using
        End Using

    End Function

    Public Function Actualizar(
        usuario As Usuario,
        cambiarContrasena As Boolean
    ) As Boolean

        Dim sql As String =
            "UPDATE usuarios SET " &
            "nombre_usuario = @usuario, " &
            "primer_nombre = @primerNombre, " &
            "segundo_nombre = @segundoNombre, " &
            "primer_apellido = @primerApellido, " &
            "segundo_apellido = @segundoApellido, " &
            "correo_electronico = @correo, " &
            "id_rol = @rol "

        If cambiarContrasena Then
            sql &= ", contrasena_hash = @contrasena "
        End If

        sql &= "WHERE id_usuario = @id;"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()
            Using cmd As New MySqlCommand(sql, cn)
                AgregarParametrosUsuario(cmd, usuario)
                cmd.Parameters.AddWithValue("@id", usuario.IdUsuario)

                If cambiarContrasena Then
                    cmd.Parameters.AddWithValue("@contrasena", usuario.ContrasenaHash)
                End If

                cn.Open()
                Return cmd.ExecuteNonQuery() > 0
            End Using
        End Using

    End Function

    Public Function Desactivar(idUsuario As Integer) As Boolean

        Dim sql As String =
            "UPDATE usuarios " &
            "SET activo = 0 " &
            "WHERE id_usuario = @id;"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()
            Using cmd As New MySqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@id", idUsuario)
                cn.Open()
                Return cmd.ExecuteNonQuery() > 0
            End Using
        End Using

    End Function

    Public Function Reactivar(idUsuario As Integer) As Boolean

        Dim sql As String =
            "UPDATE usuarios " &
            "SET activo = 1 " &
            "WHERE id_usuario = @id;"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()
            Using cmd As New MySqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@id", idUsuario)
                cn.Open()
                Return cmd.ExecuteNonQuery() > 0
            End Using
        End Using

    End Function

    Public Function ActualizarUltimoAcceso(idUsuario As Integer) As Boolean

        Dim sql As String =
            "UPDATE usuarios " &
            "SET ultimo_acceso = NOW() " &
            "WHERE id_usuario = @id;"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()
            Using cmd As New MySqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@id", idUsuario)
                cn.Open()
                Return cmd.ExecuteNonQuery() > 0
            End Using
        End Using

    End Function

    Public Function ObtenerPorNombreUsuario(nombreUsuario As String) As Usuario

        Dim usuarioEncontrado As Usuario = Nothing

        Dim sql As String =
            "SELECT " &
            "u.id_usuario, " &
            "u.nombre_usuario, " &
            "u.contrasena_hash, " &
            "u.primer_nombre, " &
            "u.segundo_nombre, " &
            "u.primer_apellido, " &
            "u.segundo_apellido, " &
            "u.correo_electronico, " &
            "u.id_rol, " &
            "u.activo, " &
            "u.fecha_creacion, " &
            "u.ultimo_acceso, " &
            "r.nombre_rol " &
            "FROM usuarios u " &
            "INNER JOIN roles r ON u.id_rol = r.id_rol " &
            "WHERE u.nombre_usuario = @usuario " &
            "AND u.activo = 1 " &
            "LIMIT 1;"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()

            Using cmd As New MySqlCommand(sql, cn)

                cmd.Parameters.AddWithValue("@usuario", nombreUsuario)

                cn.Open()

                Using reader As MySqlDataReader = cmd.ExecuteReader()

                    If reader.Read() Then

                        usuarioEncontrado = New Usuario() With {
                            .IdUsuario = Convert.ToInt32(reader("id_usuario")),
                            .NombreUsuario = reader("nombre_usuario").ToString(),
                            .ContrasenaHash = reader("contrasena_hash").ToString(),
                            .PrimerNombre = reader("primer_nombre").ToString(),
                            .SegundoNombre = reader("segundo_nombre").ToString(),
                            .PrimerApellido = reader("primer_apellido").ToString(),
                            .SegundoApellido = reader("segundo_apellido").ToString(),
                            .CorreoElectronico = reader("correo_electronico").ToString(),
                            .IdRol = Convert.ToInt32(reader("id_rol")),
                            .NombreRol = reader("nombre_rol").ToString(),
                            .Activo = Convert.ToBoolean(reader("activo")),
                            .FechaCreacion = Convert.ToDateTime(reader("fecha_creacion"))
                        }

                        ' ultimo_acceso puede ser NULL
                        If Not Convert.IsDBNull(reader("ultimo_acceso")) Then
                            usuarioEncontrado.UltimoAcceso =
                                Convert.ToDateTime(reader("ultimo_acceso"))
                        End If

                    End If

                End Using

            End Using

        End Using

        Return usuarioEncontrado

    End Function

    Private Sub AgregarParametrosUsuario(
        cmd As MySqlCommand,
        usuario As Usuario
    )

        cmd.Parameters.AddWithValue("@usuario", usuario.NombreUsuario)
        cmd.Parameters.AddWithValue("@primerNombre", usuario.PrimerNombre)

        If String.IsNullOrWhiteSpace(usuario.SegundoNombre) Then
            cmd.Parameters.AddWithValue("@segundoNombre", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@segundoNombre", usuario.SegundoNombre)
        End If

        cmd.Parameters.AddWithValue("@primerApellido", usuario.PrimerApellido)

        If String.IsNullOrWhiteSpace(usuario.SegundoApellido) Then
            cmd.Parameters.AddWithValue("@segundoApellido", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@segundoApellido", usuario.SegundoApellido)
        End If

        If String.IsNullOrWhiteSpace(usuario.CorreoElectronico) Then
            cmd.Parameters.AddWithValue("@correo", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@correo", usuario.CorreoElectronico)
        End If

        cmd.Parameters.AddWithValue("@rol", usuario.IdRol)

    End Sub

End Class
