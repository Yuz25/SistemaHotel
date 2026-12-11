Public Class Login
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object,
                            ByVal e As EventArgs) Handles Me.Load

        If Not IsPostBack Then

            If Session("IdUsuario") IsNot Nothing Then
                Response.Redirect("~/Default.aspx")
            End If

        End If

    End Sub


    Protected Sub btnIniciarSesion_Click(sender As Object,
                                         e As EventArgs)

        Try

            Dim usuarioBL As New UsuarioBL()

            Dim usuario As Usuario =
                usuarioBL.IniciarSesion(
                    txtUsuario.Text,
                    txtContrasena.Text
                )

            If usuario Is Nothing Then

                lblMensaje.Text = "Usuario o contraseña incorrectos."
                Return

            End If

            'Guardar información del usuario autenticado
            Session("IdUsuario") = usuario.IdUsuario
            Session("NombreUsuario") = usuario.NombreUsuario
            Session("NombreCompleto") = usuario.NombreCompleto

            Session("IdRol") = usuario.IdRol
            Session("Rol") = usuario.NombreRol

            Response.Redirect("~/Default.aspx")

        Catch ex As Exception

            lblMensaje.Text = ex.Message

        End Try

    End Sub

End Class