Imports System.Data
Imports System.Web
Imports System.Web.UI.WebControls

Public Class Servicios
    Inherits System.Web.UI.Page

    Private ReadOnly servicioBL As New ServicioBL()

    Protected Sub Page_Load(
    ByVal sender As Object,
    ByVal e As EventArgs
) Handles Me.Load

        If Session("IdUsuario") Is Nothing Then
            Response.Redirect("~/Paginas/Login.aspx")
            Return
        End If

        Dim rol As String = Convert.ToString(Session("Rol"))

        If Not Permisos.PuedeVerServicios(rol) Then
            Response.Redirect("~/Default.aspx")
            Return
        End If

        If Not IsPostBack Then

            CargarServicios()
            CargarDetalleServicios()

            If Permisos.PuedeGestionarServicios(rol) Then

                CargarReservasActivas()
                CargarServiciosParaReserva()
                PrepararNuevoRegistro()

            End If

        End If

        ConfigurarPermisos()

    End Sub

    Private Sub ConfigurarPermisos()

        Dim rol As String = Convert.ToString(Session("Rol"))
        Dim puedeGestionar As Boolean =
        Permisos.PuedeGestionarServicios(rol)

        pnlGestionServicio.Visible = puedeGestionar
        pnlAgregarServicioReserva.Visible = puedeGestionar

        ' Última columna = Acciones
        gvServicios.Columns(
        gvServicios.Columns.Count - 1
    ).Visible = puedeGestionar

        btnMostrarInactivos.Visible = puedeGestionar

    End Sub


    Private Sub VerificarPermisoGestion()

        Dim rol As String = Convert.ToString(Session("Rol"))

        If Not Permisos.PuedeGestionarServicios(rol) Then

            Throw New UnauthorizedAccessException(
            "No tiene permisos para gestionar servicios."
        )

        End If

    End Sub

    Private Sub CargarServicios()
        gvServicios.DataSource = servicioBL.ListarServicios()
        gvServicios.DataBind()
    End Sub

    Private Sub CargarReservasActivas()
        ddlReservaServicio.DataSource = servicioBL.ListarReservasActivas()
        ddlReservaServicio.DataTextField = "descripcion_lista"
        ddlReservaServicio.DataValueField = "id_reserva"
        ddlReservaServicio.DataBind()
        ddlReservaServicio.Items.Insert(0, New ListItem("-- Seleccione una reserva --", "0"))
    End Sub

    Private Sub CargarServiciosParaReserva()
        ddlServicioReserva.DataSource = servicioBL.ListarServicios()
        ddlServicioReserva.DataTextField = "nombre_servicio"
        ddlServicioReserva.DataValueField = "id_servicio"
        ddlServicioReserva.DataBind()
        ddlServicioReserva.Items.Insert(0, New ListItem("-- Seleccione un servicio --", "0"))
    End Sub

    Private Sub CargarDetalleServicios()
        gvDetalleServicios.DataSource = servicioBL.ListarDetalleServicios()
        gvDetalleServicios.DataBind()
    End Sub

    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs)

        Try

            VerificarPermisoGestion()

            Dim precio As Decimal

            If Not Decimal.TryParse(txtPrecio.Text.Trim(), precio) Then
                Throw New Exception("Debe ingresar un precio válido.")
            End If

            Dim servicio As New Servicio() With {
            .NombreServicio = txtNombreServicio.Text.Trim(),
            .Descripcion = txtDescripcion.Text.Trim(),
            .Precio = precio
        }

            If servicioBL.Registrar(servicio) Then

                MostrarMensaje("Servicio registrado correctamente.", True)
                LimpiarFormulario()
                CargarServicios()
                CargarServiciosParaReserva()

            Else

                MostrarMensaje("No se pudo registrar el servicio.", False)

            End If

        Catch ex As Exception

            MostrarMensaje(ex.Message, False)

        End Try

    End Sub

    Protected Sub btnActualizar_Click(sender As Object, e As EventArgs)

        Try
            VerificarPermisoGestion()

            Dim precio As Decimal

            If Not Decimal.TryParse(txtPrecio.Text.Trim(), precio) Then
                Throw New Exception("Debe ingresar un precio válido.")
            End If

            Dim servicio As New Servicio() With {
                .IdServicio = Convert.ToInt32(hfIdServicio.Value),
                .NombreServicio = txtNombreServicio.Text.Trim(),
                .Descripcion = txtDescripcion.Text.Trim(),
                .Precio = precio
            }

            If servicioBL.Actualizar(servicio) Then
                MostrarMensaje("Servicio actualizado correctamente.", True)
                LimpiarFormulario()
                CargarServicios()
                CargarServiciosParaReserva()
            Else
                MostrarMensaje("No se pudo actualizar el servicio.", False)
            End If

        Catch ex As Exception
            MostrarMensaje(ex.Message, False)
        End Try

    End Sub

    Protected Sub ddlServicioReserva_SelectedIndexChanged(sender As Object, e As EventArgs)
        ActualizarPrecioServicio()
    End Sub

    Private Sub ActualizarPrecioServicio()

        Try
            If ddlServicioReserva.SelectedValue = "0" Then
                txtPrecioUnitario.Text = ""
                lblSubtotalServicio.Text = "0.00"
                Return
            End If

            Dim precio As Decimal =
                servicioBL.ObtenerPrecioServicio(Convert.ToInt32(ddlServicioReserva.SelectedValue))

            txtPrecioUnitario.Text = precio.ToString("N2")

            Dim cantidad As Integer
            If Integer.TryParse(txtCantidad.Text.Trim(), cantidad) AndAlso cantidad > 0 Then
                lblSubtotalServicio.Text = (precio * cantidad).ToString("N2")
            Else
                lblSubtotalServicio.Text = "0.00"
            End If

        Catch ex As Exception
            MostrarMensaje(ex.Message, False)
        End Try

    End Sub

    Protected Sub btnAgregarServicioReserva_Click(sender As Object, e As EventArgs)

        Try
            VerificarPermisoGestion()

            Dim cantidad As Integer

            If Not Integer.TryParse(txtCantidad.Text.Trim(), cantidad) Then
                Throw New Exception("La cantidad debe ser un número válido.")
            End If

            Dim detalle As New DetalleServicio() With {
                .IdReserva = Convert.ToInt32(ddlReservaServicio.SelectedValue),
                .IdServicio = Convert.ToInt32(ddlServicioReserva.SelectedValue),
                .Cantidad = cantidad
            }

            If servicioBL.AgregarServicioAReserva(detalle) Then
                MostrarMensaje("Servicio agregado a la reserva correctamente.", True)
                txtCantidad.Text = "1"
                txtPrecioUnitario.Text = ""
                lblSubtotalServicio.Text = "0.00"
                ddlReservaServicio.SelectedIndex = 0
                ddlServicioReserva.SelectedIndex = 0
                CargarDetalleServicios()
            Else
                MostrarMensaje("No se pudo agregar el servicio a la reserva.", False)
            End If

        Catch ex As Exception
            MostrarMensaje(ex.Message, False)
        End Try

    End Sub

    Protected Sub btnBuscar_Click(sender As Object, e As EventArgs)
        Try
            gvServicios.DataSource = servicioBL.BuscarServicios(txtBuscar.Text)
            gvServicios.DataBind()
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
                gvServicios.DataSource = servicioBL.ListarServiciosInactivos()
                gvServicios.DataBind()
                ViewState("MostrandoInactivos") = True
                btnMostrarInactivos.Text = "Mostrar activos"
            Else
                CargarServicios()
                ViewState("MostrandoInactivos") = False
                btnMostrarInactivos.Text = "Mostrar inactivos"
            End If

            lblMensaje.Text = ""

        Catch ex As Exception
            MostrarMensaje(ex.Message, False)
        End Try

    End Sub

    Protected Sub gvServicios_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        Try

            VerificarPermisoGestion()

            If e.CommandName = "SeleccionarServicio" Then
                Dim indice As Integer = Convert.ToInt32(e.CommandArgument)
                Dim fila As GridViewRow = gvServicios.Rows(indice)

                hfIdServicio.Value = gvServicios.DataKeys(indice).Value.ToString()
                txtNombreServicio.Text = HttpUtility.HtmlDecode(fila.Cells(0).Text)
                txtDescripcion.Text = LimpiarValorGrid(fila.Cells(1).Text)
                txtPrecio.Text = LimpiarValorGrid(fila.Cells(2).Text)

                btnGuardar.Enabled = False
                btnActualizar.Enabled = True

                MostrarMensaje("Servicio seleccionado. Puede modificar sus datos.", True)
            End If

            If e.CommandName = "DesactivarServicio" Then
                If servicioBL.Desactivar(Convert.ToInt32(e.CommandArgument)) Then
                    MostrarMensaje("Servicio desactivado correctamente.", True)
                    LimpiarFormulario()
                    CargarServicios()
                    CargarServiciosParaReserva()
                Else
                    MostrarMensaje("No se pudo desactivar el servicio.", False)
                End If
            End If

            If e.CommandName = "ReactivarServicio" Then
                If servicioBL.Reactivar(Convert.ToInt32(e.CommandArgument)) Then
                    MostrarMensaje("Servicio reactivado correctamente.", True)
                    LimpiarFormulario()
                    gvServicios.DataSource = servicioBL.ListarServiciosInactivos()
                    gvServicios.DataBind()
                    CargarServiciosParaReserva()
                Else
                    MostrarMensaje("No se pudo reactivar el servicio.", False)
                End If
            End If

        Catch ex As Exception
            MostrarMensaje(ex.Message, False)
        End Try

    End Sub

    Protected Sub btnLimpiar_Click(sender As Object, e As EventArgs)
        LimpiarFormulario()
        lblMensaje.Text = ""
    End Sub

    Private Sub LimpiarFormulario()
        hfIdServicio.Value = ""
        txtNombreServicio.Text = ""
        txtDescripcion.Text = ""
        txtPrecio.Text = ""
        PrepararNuevoRegistro()
    End Sub

    Private Sub PrepararNuevoRegistro()
        btnGuardar.Enabled = True
        btnActualizar.Enabled = False
    End Sub

    Private Function LimpiarValorGrid(valor As String) As String
        If valor = "&nbsp;" Then
            Return ""
        End If

        Return HttpUtility.HtmlDecode(valor)
    End Function

    Private Sub MostrarMensaje(mensaje As String, correcto As Boolean)
        lblMensaje.Text = mensaje
        lblMensaje.ForeColor =
            If(correcto, System.Drawing.Color.Green, System.Drawing.Color.Red)
    End Sub

End Class
