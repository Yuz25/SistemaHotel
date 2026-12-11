Imports System.Data
Imports System.Text.RegularExpressions

Public Class UsuarioBL

    Private ReadOnly usuarioDAL As New UsuarioDAL()

    Public Function ListarUsuarios() As DataTable
        Return usuarioDAL.ListarUsuarios()
    End Function

    Public Function ListarUsuariosInactivos() As DataTable
        Return usuarioDAL.ListarUsuariosInactivos()
    End Function

    Public Function BuscarUsuarios(texto As String) As DataTable
        If String.IsNullOrWhiteSpace(texto) Then
            Return usuarioDAL.ListarUsuarios()
        End If

        Return usuarioDAL.BuscarUsuarios(texto.Trim())
    End Function

    Public Function Registrar(
        usuario As Usuario,
        contrasena As String,
        confirmarContrasena As String
    ) As Boolean

        ValidarUsuario(usuario)
        ValidarContrasena(contrasena, confirmarContrasena, True)

        If usuarioDAL.ExisteNombreUsuario(usuario.NombreUsuario) Then
            Throw New Exception("Ya existe un usuario con ese nombre.")
        End If

        If usuarioDAL.ExisteCorreo(usuario.CorreoElectronico) Then
            Throw New Exception("Ya existe un usuario con ese correo.")
        End If

        usuario.ContrasenaHash = SeguridadBL.GenerarHash(contrasena)

        Return usuarioDAL.Insertar(usuario)

    End Function

    Public Function Actualizar(
        usuario As Usuario,
        contrasena As String,
        confirmarContrasena As String
    ) As Boolean

        If usuario.IdUsuario <= 0 Then
            Throw New Exception("Debe seleccionar un usuario antes de actualizar.")
        End If

        ValidarUsuario(usuario)

        If usuarioDAL.ExisteNombreUsuario(usuario.NombreUsuario, usuario.IdUsuario) Then
            Throw New Exception("Ya existe otro usuario con ese nombre.")
        End If

        If usuarioDAL.ExisteCorreo(usuario.CorreoElectronico, usuario.IdUsuario) Then
            Throw New Exception("Ya existe otro usuario con ese correo.")
        End If

        Dim cambiarContrasena As Boolean =
            Not String.IsNullOrWhiteSpace(contrasena) OrElse
            Not String.IsNullOrWhiteSpace(confirmarContrasena)

        If cambiarContrasena Then
            ValidarContrasena(contrasena, confirmarContrasena, False)
            usuario.ContrasenaHash = SeguridadBL.GenerarHash(contrasena)
        End If

        Return usuarioDAL.Actualizar(usuario, cambiarContrasena)

    End Function

    Public Function Desactivar(
        idUsuario As Integer,
        idUsuarioSesion As Integer
    ) As Boolean

        If idUsuario <= 0 Then
            Throw New Exception("El usuario seleccionado no es válido.")
        End If

        If idUsuario = idUsuarioSesion Then
            Throw New Exception("No puede desactivar el usuario con el que inició sesión.")
        End If

        Return usuarioDAL.Desactivar(idUsuario)

    End Function

    Public Function Reactivar(idUsuario As Integer) As Boolean
        If idUsuario <= 0 Then
            Throw New Exception("El usuario seleccionado no es válido.")
        End If

        Return usuarioDAL.Reactivar(idUsuario)
    End Function

    Public Function IniciarSesion(nombreUsuario As String,
                                  contrasena As String) As Usuario

        If String.IsNullOrWhiteSpace(nombreUsuario) Then
            Throw New Exception("Debe ingresar el nombre de usuario.")
        End If

        If String.IsNullOrWhiteSpace(contrasena) Then
            Throw New Exception("Debe ingresar la contraseña.")
        End If

        Dim usuario As Usuario =
            usuarioDAL.ObtenerPorNombreUsuario(nombreUsuario.Trim())

        If usuario Is Nothing Then
            Return Nothing
        End If

        If Not SeguridadBL.VerificarContrasena(
            contrasena,
            usuario.ContrasenaHash) Then

            Return Nothing

        End If

        usuarioDAL.ActualizarUltimoAcceso(usuario.IdUsuario)

        Return usuario

    End Function

    Private Sub ValidarUsuario(usuario As Usuario)

        If usuario Is Nothing Then
            Throw New Exception("Los datos del usuario no son válidos.")
        End If

        If String.IsNullOrWhiteSpace(usuario.NombreUsuario) Then
            Throw New Exception("Debe ingresar el nombre de usuario.")
        End If

        If usuario.NombreUsuario.Trim().Length > 50 Then
            Throw New Exception("El nombre de usuario no puede superar 50 caracteres.")
        End If

        If String.IsNullOrWhiteSpace(usuario.PrimerNombre) Then
            Throw New Exception("Debe ingresar el primer nombre.")
        End If

        If String.IsNullOrWhiteSpace(usuario.PrimerApellido) Then
            Throw New Exception("Debe ingresar el primer apellido.")
        End If

        If usuario.IdRol <= 0 Then
            Throw New Exception("Debe seleccionar un rol.")
        End If

        If Not String.IsNullOrWhiteSpace(usuario.CorreoElectronico) AndAlso
           Not Regex.IsMatch(
               usuario.CorreoElectronico.Trim(),
               "^[^@\s]+@[^@\s]+\.[^@\s]+$"
           ) Then

            Throw New Exception("El correo electrónico no tiene un formato válido.")

        End If

    End Sub

    Private Sub ValidarContrasena(
        contrasena As String,
        confirmarContrasena As String,
        obligatorio As Boolean
    )

        If obligatorio AndAlso String.IsNullOrWhiteSpace(contrasena) Then
            Throw New Exception("Debe ingresar una contraseña.")
        End If

        If String.IsNullOrWhiteSpace(contrasena) AndAlso
           String.IsNullOrWhiteSpace(confirmarContrasena) Then
            Return
        End If

        If contrasena <> confirmarContrasena Then
            Throw New Exception("La confirmación de contraseña no coincide.")
        End If

        If contrasena.Length < 6 Then
            Throw New Exception("La contraseña debe tener al menos 6 caracteres.")
        End If

    End Sub

End Class
