Imports System.Data
Imports System.Web
Imports System.Web.UI.WebControls

Public Class Usuarios
    Inherits System.Web.UI.Page

    Private ReadOnly usuarioBL As New UsuarioBL()
    Private ReadOnly rolBL As New RolBL()

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load

        If Session("IdUsuario") Is Nothing Then
            Response.Redirect("~/Paginas/Login.aspx")
            Return
        End If

        Dim rol As String = Convert.ToString(Session("Rol"))

        If Not Permisos.PuedeGestionarUsuarios(rol) Then
            Response.Redirect("~/Default.aspx")
            Return
        End If

        If Not IsPostBack Then
            CargarRoles()
            CargarUsuarios()
            PrepararNuevoRegistro()
        End If

    End Sub

    Private Sub CargarRoles()

        ddlRol.DataSource = rolBL.ListarRoles()
        ddlRol.DataTextField = "nombre_rol"
        ddlRol.DataValueField = "id_rol"
        ddlRol.DataBind()
        ddlRol.Items.Insert(0, New ListItem("-- Seleccione un rol --", "0"))

    End Sub

    Private Sub CargarUsuarios()
        gvUsuarios.DataSource = usuarioBL.ListarUsuarios()
        gvUsuarios.DataBind()
    End Sub

    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs)

        Try
            Dim usuario As Usuario = CrearUsuarioDesdeFormulario()

            If usuarioBL.Registrar(
                usuario,
                txtContrasena.Text,
                txtConfirmarContrasena.Text
            ) Then
                MostrarMensaje("Usuario registrado correctamente.", True)
                LimpiarFormulario()
                CargarUsuarios()
            Else
                MostrarMensaje("No se pudo registrar el usuario.", False)
            End If

        Catch ex As Exception
            MostrarMensaje(ex.Message, False)
        End Try

    End Sub

    Protected Sub btnActualizar_Click(sender As Object, e As EventArgs)

        Try
            Dim usuario As Usuario = CrearUsuarioDesdeFormulario()
            usuario.IdUsuario = Convert.ToInt32(hfIdUsuario.Value)

            If usuarioBL.Actualizar(
                usuario,
                txtContrasena.Text,
                txtConfirmarContrasena.Text
            ) Then
                MostrarMensaje("Usuario actualizado correctamente.", True)
                LimpiarFormulario()
                CargarUsuarios()
            Else
                MostrarMensaje("No se pudo actualizar el usuario.", False)
            End If

        Catch ex As Exception
            MostrarMensaje(ex.Message, False)
        End Try

    End Sub

    Private Function CrearUsuarioDesdeFormulario() As Usuario

        Return New Usuario() With {
            .NombreUsuario = txtNombreUsuario.Text.Trim(),
            .PrimerNombre = txtPrimerNombre.Text.Trim(),
            .SegundoNombre = txtSegundoNombre.Text.Trim(),
            .PrimerApellido = txtPrimerApellido.Text.Trim(),
            .SegundoApellido = txtSegundoApellido.Text.Trim(),
            .CorreoElectronico = txtCorreo.Text.Trim(),
            .IdRol = Convert.ToInt32(ddlRol.SelectedValue)
        }

    End Function

    Protected Sub btnBuscar_Click(sender As Object, e As EventArgs)
        Try
            gvUsuarios.DataSource = usuarioBL.BuscarUsuarios(txtBuscar.Text)
            gvUsuarios.DataBind()
        Catch ex As Exception
            MostrarMensaje(ex.Message, False)
        End Try
    End Sub

    Protected Sub btnMostrarInactivos_Click(sender As Object, e As EventArgs)

        Try
            Dim mostrandoInactivos As Boolean = False

            If ViewState("MostrandoInactivos") IsNot Nothing Then
                mostrandoInactivos = Convert.ToBoolean(ViewState("MostrandoInactivos"))
            End If

            If Not mostrandoInactivos Then
                gvUsuarios.DataSource = usuarioBL.ListarUsuariosInactivos()
                gvUsuarios.DataBind()
                ViewState("MostrandoInactivos") = True
                btnMostrarInactivos.Text = "Mostrar activos"
            Else
                CargarUsuarios()
                ViewState("MostrandoInactivos") = False
                btnMostrarInactivos.Text = "Mostrar inactivos"
            End If

            lblMensaje.Text = ""

        Catch ex As Exception
            MostrarMensaje(ex.Message, False)
        End Try

    End Sub

    Protected Sub gvUsuarios_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        Try
            If e.CommandName = "SeleccionarUsuario" Then
                SeleccionarUsuario(Convert.ToInt32(e.CommandArgument))
            End If

            If e.CommandName = "DesactivarUsuario" Then
                If usuarioBL.Desactivar(
                    Convert.ToInt32(e.CommandArgument),
                    Convert.ToInt32(Session("IdUsuario"))
                ) Then
                    MostrarMensaje("Usuario desactivado correctamente.", True)
                    LimpiarFormulario()
                    CargarUsuarios()
                Else
                    MostrarMensaje("No se pudo desactivar el usuario.", False)
                End If
            End If

            If e.CommandName = "ReactivarUsuario" Then
                If usuarioBL.Reactivar(Convert.ToInt32(e.CommandArgument)) Then
                    MostrarMensaje("Usuario reactivado correctamente.", True)
                    LimpiarFormulario()
                    gvUsuarios.DataSource = usuarioBL.ListarUsuariosInactivos()
                    gvUsuarios.DataBind()
                Else
                    MostrarMensaje("No se pudo reactivar el usuario.", False)
                End If
            End If

        Catch ex As Exception
            MostrarMensaje(ex.Message, False)
        End Try

    End Sub

    Private Sub SeleccionarUsuario(idUsuario As Integer)

        Dim tabla As DataTable = usuarioBL.ListarUsuarios()
        Dim filas() As DataRow =
            tabla.Select("id_usuario = " & idUsuario)

        If filas.Length = 0 Then
            Throw New Exception("No se encontraron los datos del usuario.")
        End If

        Dim fila As DataRow = filas(0)

        hfIdUsuario.Value = idUsuario.ToString()
        txtNombreUsuario.Text = fila("nombre_usuario").ToString()
        txtPrimerNombre.Text = fila("primer_nombre").ToString()
        txtSegundoNombre.Text = LimpiarValor(fila("segundo_nombre"))
        txtPrimerApellido.Text = fila("primer_apellido").ToString()
        txtSegundoApellido.Text = LimpiarValor(fila("segundo_apellido"))
        txtCorreo.Text = LimpiarValor(fila("correo_electronico"))

        Dim idRol As String = fila("id_rol").ToString()
        If ddlRol.Items.FindByValue(idRol) IsNot Nothing Then
            ddlRol.SelectedValue = idRol
        End If

        txtContrasena.Text = ""
        txtConfirmarContrasena.Text = ""

        btnGuardar.Enabled = False
        btnActualizar.Enabled = True

        MostrarMensaje(
            "Usuario seleccionado. Deje la contraseña en blanco si no desea cambiarla.",
            True
        )

    End Sub

    Protected Sub btnLimpiar_Click(sender As Object, e As EventArgs)
        LimpiarFormulario()
        lblMensaje.Text = ""
    End Sub

    Private Sub LimpiarFormulario()

        hfIdUsuario.Value = ""
        txtNombreUsuario.Text = ""
        txtPrimerNombre.Text = ""
        txtSegundoNombre.Text = ""
        txtPrimerApellido.Text = ""
        txtSegundoApellido.Text = ""
        txtCorreo.Text = ""
        txtContrasena.Text = ""
        txtConfirmarContrasena.Text = ""

        If ddlRol.Items.Count > 0 Then
            ddlRol.SelectedIndex = 0
        End If

        PrepararNuevoRegistro()

    End Sub

    Private Sub PrepararNuevoRegistro()
        btnGuardar.Enabled = True
        btnActualizar.Enabled = False
    End Sub

    Private Function LimpiarValor(valor As Object) As String
        If valor Is Nothing OrElse Convert.IsDBNull(valor) Then
            Return ""
        End If

        Return HttpUtility.HtmlDecode(valor.ToString())
    End Function

    Private Sub MostrarMensaje(mensaje As String, correcto As Boolean)
        lblMensaje.Text = mensaje
        lblMensaje.ForeColor =
            If(correcto, System.Drawing.Color.Green, System.Drawing.Color.Red)
    End Sub

End Class
