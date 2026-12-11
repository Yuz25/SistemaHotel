Imports System.Web
Imports System.Web.UI.WebControls

Public Class Clientes
    Inherits System.Web.UI.Page

    Private ReadOnly clienteBL As New ClienteBL()
    Private ReadOnly paisBL As New PaisBL()


    Protected Sub Page_Load(ByVal sender As Object,
                        ByVal e As EventArgs) Handles Me.Load

        If Session("IdUsuario") Is Nothing Then
            Response.Redirect("~/Paginas/Login.aspx")
            Return
        End If

        Dim rol As String = Convert.ToString(Session("Rol"))

        ' Verificar que el usuario pueda acceder al módulo
        If Not Permisos.PuedeVerClientes(rol) Then
            Response.Redirect("~/Default.aspx")
            Return
        End If

        If Not IsPostBack Then
            CargarPaises()
            CargarClientes()
            PrepararNuevoRegistro()

            If Not Permisos.PuedeGestionarClientes(rol) Then
                AplicarModoConsulta()
            End If
        End If

        ConfigurarPermisosGrid()

    End Sub

    Private Sub AplicarModoConsulta()

        ' No puede registrar ni modificar clientes
        txtNombre.Enabled = False
        txtApellido.Enabled = False
        ddlTipoDocumento.Enabled = False
        txtDocumento.Enabled = False
        ddlPais.Enabled = False
        txtTelefono.Enabled = False
        txtCorreo.Enabled = False
        txtDireccion.Enabled = False

        btnGuardar.Visible = False
        btnActualizar.Visible = False
        btnLimpiar.Visible = False

    End Sub

    Protected Sub btnMostrarInactivos_Click(
    sender As Object,
    e As EventArgs
)

        Try

            Dim mostrandoInactivos As Boolean = False

            If ViewState("MostrandoInactivos") IsNot Nothing Then
                mostrandoInactivos =
                Convert.ToBoolean(ViewState("MostrandoInactivos"))
            End If

            If Not mostrandoInactivos Then

                ' Mostrar INACTIVOS
                gvClientes.DataSource =
                clienteBL.ListarClientesInactivos()

                gvClientes.DataBind()

                ViewState("MostrandoInactivos") = True
                btnMostrarInactivos.Text = "Mostrar activos"

            Else

                ' Mostrar ACTIVOS
                gvClientes.DataSource =
                clienteBL.ListarClientes()

                gvClientes.DataBind()

                ViewState("MostrandoInactivos") = False
                btnMostrarInactivos.Text = "Mostrar inactivos"

            End If

            lblMensaje.Text = ""

        Catch ex As Exception

            lblMensaje.Text = ex.Message
            lblMensaje.ForeColor = System.Drawing.Color.Red

        End Try

    End Sub


    ' ==========================================
    ' CARGAR PAÍSES
    ' ==========================================

    Private Sub CargarPaises()

        ddlPais.DataSource = paisBL.ListarPaises()
        ddlPais.DataTextField = "nombre"
        ddlPais.DataValueField = "id_pais"
        ddlPais.DataBind()

        ddlPais.Items.Insert(
            0,
            New ListItem("-- Seleccione un país --", "0")
        )

    End Sub


    ' ==========================================
    ' CARGAR CLIENTES
    ' ==========================================

    Private Sub CargarClientes()

        gvClientes.DataSource = clienteBL.ListarClientes()
        gvClientes.DataBind()

    End Sub


    ' ==========================================
    ' GUARDAR CLIENTE
    ' ==========================================

    Protected Sub btnGuardar_Click(sender As Object,
                                   e As EventArgs)

        Try
            VerificarPermisoGestion()

            Dim cliente As New Cliente() With {
                .Nombre = txtNombre.Text.Trim(),
                .Apellido = txtApellido.Text.Trim(),
                .DocumentoIdentidad = ConstruirDocumentoIdentidad(),
                .IdPais = Convert.ToInt32(ddlPais.SelectedValue),
                .Telefono = txtTelefono.Text.Trim(),
                .CorreoElectronico = txtCorreo.Text.Trim(),
                .Direccion = txtDireccion.Text.Trim()
            }

            If clienteBL.Registrar(cliente) Then

                MostrarMensaje(
                    "Cliente registrado correctamente.",
                    True
                )

                LimpiarFormulario()
                CargarClientes()

            Else

                MostrarMensaje(
                    "No se pudo registrar el cliente.",
                    False
                )

            End If

        Catch ex As Exception

            MostrarMensaje(ex.Message, False)

        End Try

    End Sub


    ' ==========================================
    ' ACTUALIZAR CLIENTE
    ' ==========================================

    Protected Sub btnActualizar_Click(sender As Object,
                                      e As EventArgs)

        Try
            VerificarPermisoGestion()

            If String.IsNullOrWhiteSpace(hfIdCliente.Value) Then
                Throw New Exception(
                    "Debe seleccionar un cliente antes de actualizar."
                )
            End If

            Dim cliente As New Cliente() With {
                .IdCliente = Convert.ToInt32(hfIdCliente.Value),
                .Nombre = txtNombre.Text.Trim(),
                .Apellido = txtApellido.Text.Trim(),
                .DocumentoIdentidad = ConstruirDocumentoIdentidad(),
                .IdPais = Convert.ToInt32(ddlPais.SelectedValue),
                .Telefono = txtTelefono.Text.Trim(),
                .CorreoElectronico = txtCorreo.Text.Trim(),
                .Direccion = txtDireccion.Text.Trim()
            }

            If clienteBL.Actualizar(cliente) Then

                MostrarMensaje(
                    "Cliente actualizado correctamente.",
                    True
                )

                LimpiarFormulario()
                CargarClientes()

            Else

                MostrarMensaje(
                    "No se pudo actualizar el cliente.",
                    False
                )

            End If

        Catch ex As Exception

            MostrarMensaje(ex.Message, False)

        End Try

    End Sub


    ' ==========================================
    ' BUSCAR
    ' ==========================================

    Protected Sub btnBuscar_Click(sender As Object,
                                  e As EventArgs)

        Try

            gvClientes.DataSource =
                clienteBL.BuscarClientes(txtBuscar.Text)

            gvClientes.DataBind()

        Catch ex As Exception

            MostrarMensaje(ex.Message, False)

        End Try

    End Sub


    ' ==========================================
    ' MOSTRAR TODOS
    ' ==========================================

    Protected Sub btnMostrarTodos_Click(sender As Object,
                                        e As EventArgs)

        txtBuscar.Text = ""
        CargarClientes()

    End Sub


    ' ==========================================
    ' LIMPIAR FORMULARIO
    ' ==========================================

    Protected Sub btnLimpiar_Click(sender As Object,
                                   e As EventArgs)

        LimpiarFormulario()
        lblMensaje.Text = ""

    End Sub


    ' ==========================================
    ' ACCIONES DEL GRIDVIEW
    ' ==========================================

    Protected Sub gvClientes_RowCommand(sender As Object,
                                        e As GridViewCommandEventArgs)

        Try

            VerificarPermisoGestion()

            ' ------------------------------------------
            ' SELECCIONAR CLIENTE
            ' ------------------------------------------

            If e.CommandName = "SeleccionarCliente" Then

                Dim indice As Integer =
                    Convert.ToInt32(e.CommandArgument)

                Dim fila As GridViewRow =
                    gvClientes.Rows(indice)

                hfIdCliente.Value =
                    gvClientes.DataKeys(indice).Value.ToString()

                txtNombre.Text =
                    HttpUtility.HtmlDecode(fila.Cells(1).Text)

                txtApellido.Text =
                    HttpUtility.HtmlDecode(fila.Cells(2).Text)

                CargarDocumentoEnFormulario(
                    HttpUtility.HtmlDecode(fila.Cells(3).Text)
                )

                txtTelefono.Text =
                    LimpiarValorGrid(fila.Cells(5).Text)

                txtCorreo.Text =
                    LimpiarValorGrid(fila.Cells(6).Text)

                ' Obtener el ID del país del cliente seleccionado
                Dim tabla = clienteBL.ListarClientes()

                Dim filas() As Data.DataRow =
                    tabla.Select(
                        "id_cliente = " & hfIdCliente.Value
                    )

                If filas.Length > 0 Then
                    txtDireccion.Text = Convert.ToString(filas(0)("direccion"))
                End If
                If filas.Length > 0 AndAlso
                   Not Convert.IsDBNull(filas(0)("id_pais")) Then

                    Dim idPais As String =
                        filas(0)("id_pais").ToString()

                    If ddlPais.Items.FindByValue(idPais) IsNot Nothing Then
                        ddlPais.SelectedValue = idPais
                    End If

                End If

                btnGuardar.Enabled = False
                btnActualizar.Enabled = True

                MostrarMensaje(
                    "Cliente seleccionado. Puede modificar sus datos.",
                    True
                )

            End If


            ' ------------------------------------------
            ' DESACTIVAR CLIENTE
            ' ------------------------------------------

            If e.CommandName = "DesactivarCliente" Then

                Dim idCliente As Integer =
                    Convert.ToInt32(e.CommandArgument)

                If clienteBL.Desactivar(idCliente) Then

                    MostrarMensaje(
                        "Cliente desactivado correctamente.",
                        True
                    )

                    LimpiarFormulario()
                    CargarClientes()

                Else

                    MostrarMensaje(
                        "No se pudo desactivar el cliente.",
                        False
                    )

                End If

            End If

            ' ------------------------------------------
            ' REACTIVAR CLIENTE
            ' ------------------------------------------

            If e.CommandName = "ReactivarCliente" Then

                Dim idCliente As Integer =
                    Convert.ToInt32(e.CommandArgument)

                If clienteBL.Reactivar(idCliente) Then

                    MostrarMensaje(
                        "Cliente reactivado correctamente.",
                        True
                    )

                    LimpiarFormulario()
                    CargarClientes()

                Else

                    MostrarMensaje(
                        "No se pudo reactivar el cliente.",
                        False
                    )

                End If

            End If

        Catch ex As Exception

            MostrarMensaje(ex.Message, False)

        End Try

    End Sub


    ' ==========================================
    ' LIMPIAR CAMPOS
    ' ==========================================

    Private Sub LimpiarFormulario()

        hfIdCliente.Value = ""

        txtNombre.Text = ""
        txtApellido.Text = ""
        txtDocumento.Text = ""
        If ddlTipoDocumento.Items.Count > 0 Then
            ddlTipoDocumento.SelectedIndex = 0
        End If

        If ddlPais.Items.Count > 0 Then
            ddlPais.SelectedIndex = 0
        End If

        txtTelefono.Text = ""
        txtCorreo.Text = ""
        txtDireccion.Text = ""

        PrepararNuevoRegistro()

    End Sub


    ' ==========================================
    ' MODO NUEVO REGISTRO
    ' ==========================================

    Private Sub PrepararNuevoRegistro()

        btnGuardar.Enabled = True
        btnActualizar.Enabled = False

    End Sub


    ' ==========================================
    ' MOSTRAR MENSAJES
    ' ==========================================

    Private Sub MostrarMensaje(mensaje As String,
                               correcto As Boolean)

        lblMensaje.Text = mensaje

        If correcto Then
            lblMensaje.ForeColor =
                System.Drawing.Color.Green
        Else
            lblMensaje.ForeColor =
                System.Drawing.Color.Red
        End If

    End Sub


    ' ==========================================
    ' LIMPIAR VALORES DEL GRIDVIEW
    ' ==========================================

    Private Function LimpiarValorGrid(valor As String) As String

        If valor = "&nbsp;" Then
            Return ""
        End If

        Return HttpUtility.HtmlDecode(valor)

    End Function

    Private Function ConstruirDocumentoIdentidad() As String

        Dim tipoDocumento As String =
            Convert.ToString(ddlTipoDocumento.SelectedValue).Trim().ToUpperInvariant()

        Dim numeroDocumento As String =
            txtDocumento.Text.Trim().ToUpperInvariant()

        numeroDocumento =
            numeroDocumento.Replace("CED-", "").Replace("PAS-", "")

        If tipoDocumento <> "CED" AndAlso tipoDocumento <> "PAS" Then
            Throw New Exception("Debe seleccionar si el documento es cédula o pasaporte.")
        End If

        If String.IsNullOrWhiteSpace(numeroDocumento) Then
            Throw New Exception("Debe ingresar el número de documento.")
        End If

        Return tipoDocumento & "-" & numeroDocumento

    End Function

    Private Sub CargarDocumentoEnFormulario(documentoGuardado As String)

        Dim documento As String =
            If(documentoGuardado, "").Trim()

        If documento.StartsWith("PAS-", StringComparison.OrdinalIgnoreCase) Then
            ddlTipoDocumento.SelectedValue = "PAS"
            txtDocumento.Text = documento.Substring(4)
        ElseIf documento.StartsWith("CED-", StringComparison.OrdinalIgnoreCase) Then
            ddlTipoDocumento.SelectedValue = "CED"
            txtDocumento.Text = documento.Substring(4)
        Else
            ddlTipoDocumento.SelectedValue = "CED"
            txtDocumento.Text = documento
        End If

    End Sub

    Private Sub ConfigurarPermisosGrid()

        Dim rol As String = Convert.ToString(Session("Rol"))
        Dim puedeGestionar As Boolean = Permisos.PuedeGestionarClientes(rol)

        ' La última columna del GridView es "Acciones"
        gvClientes.Columns(gvClientes.Columns.Count - 1).Visible = puedeGestionar

        ' El botón de inactivos también es administrativo
        btnMostrarInactivos.Visible = puedeGestionar

    End Sub

    Private Sub VerificarPermisoGestion()

        Dim rol As String = Convert.ToString(Session("Rol"))

        If Not Permisos.PuedeGestionarClientes(rol) Then
            Throw New UnauthorizedAccessException(
                "No tiene permisos para modificar clientes."
            )
        End If

    End Sub

End Class
