Imports System.Data
Imports System.Web.UI.WebControls

Public Class Pagos
    Inherits System.Web.UI.Page

    Private ReadOnly pagoBL As New PagoBL()

    Protected Sub Page_Load(
    ByVal sender As Object,
    ByVal e As EventArgs
) Handles Me.Load

        If Session("IdUsuario") Is Nothing Then
            Response.Redirect("~/Paginas/Login.aspx")
            Return
        End If

        Dim rol As String = Convert.ToString(Session("Rol"))

        If Not Permisos.PuedeVerPagos(rol) Then
            Response.Redirect("~/Default.aspx")
            Return
        End If

        pnlRegistrarPago.Visible =
        Permisos.PuedeRegistrarPagos(rol)

        If Not IsPostBack Then

            ' El historial puede verlo cualquier rol autorizado
            CargarPagos()

            ' Solo quienes gestionan pagos necesitan estos datos
            If Permisos.PuedeRegistrarPagos(rol) Then

                CargarReservasConSaldo()
                CargarMetodosPago()

                If Request.QueryString("idReserva") IsNot Nothing Then

                    Dim idReserva As Integer

                    If Integer.TryParse(
                    Request.QueryString("idReserva"),
                    idReserva
                ) Then

                        Dim item As ListItem =
                        ddlReserva.Items.FindByValue(
                            idReserva.ToString()
                        )

                        If item IsNot Nothing Then
                            ddlReserva.ClearSelection()
                            item.Selected = True
                        End If

                    End If

                End If

                ActualizarSaldo()

            End If

        End If

    End Sub

    Private Sub VerificarPermisoRegistro()

        Dim rol As String = Convert.ToString(Session("Rol"))

        If Not Permisos.PuedeRegistrarPagos(rol) Then

            Throw New UnauthorizedAccessException(
            "No tiene permisos para registrar pagos."
        )

        End If

    End Sub

    ' ─────────────────────────────────────────────
    ' CARGA DE DATOS
    ' ─────────────────────────────────────────────

    Private Sub CargarReservasConSaldo()
        Dim tabla As DataTable = pagoBL.ListarReservasConSaldo()
        ddlReserva.DataSource = tabla
        ddlReserva.DataTextField = "descripcion_lista"
        ddlReserva.DataValueField = "id_reserva"
        ddlReserva.DataBind()
        ddlReserva.Items.Insert(0, New ListItem("-- Seleccione una reserva --", "0"))
    End Sub

    Private Sub CargarMetodosPago()
        ddlMetodoPago.DataSource = pagoBL.ListarMetodosPago()
        ddlMetodoPago.DataTextField = "nombre_metodo"
        ddlMetodoPago.DataValueField = "id_metodo_pago"
        ddlMetodoPago.DataBind()
        ddlMetodoPago.Items.Insert(0, New ListItem("-- Seleccione método --", "0"))
    End Sub

    Private Sub CargarPagos()
        gvPagos.DataSource = pagoBL.ListarPagos()
        gvPagos.DataBind()
    End Sub

    ' ─────────────────────────────────────────────
    ' SALDO EN TIEMPO REAL AL CAMBIAR RESERVA
    ' ─────────────────────────────────────────────

    Protected Sub ddlReserva_SelectedIndexChanged(sender As Object, e As EventArgs)
        ActualizarSaldo()
    End Sub

    Private Sub ActualizarSaldo()
        Try
            Dim idReserva As Integer = Convert.ToInt32(ddlReserva.SelectedValue)

            If idReserva <= 0 Then
                divSaldo.Visible = False
                Return
            End If

            Dim saldo As Decimal = pagoBL.ObtenerSaldoReserva(idReserva)
            divSaldo.Visible = True
            lblSaldoPendiente.Text = "B/. " & saldo.ToString("N2")

            If saldo <= 0 Then
                lblSaldoPendiente.CssClass = "saldo-monto cero"
            Else
                lblSaldoPendiente.CssClass = "saldo-monto"
            End If

        Catch ex As Exception
            divSaldo.Visible = False
        End Try
    End Sub

    ' ─────────────────────────────────────────────
    ' REGISTRAR PAGO
    ' ─────────────────────────────────────────────

    Protected Sub btnRegistrarPago_Click(sender As Object, e As EventArgs)
        Try

            VerificarPermisoRegistro()

            Dim idReserva As Integer = Convert.ToInt32(ddlReserva.SelectedValue)
            Dim idMetodo As Integer = Convert.ToInt32(ddlMetodoPago.SelectedValue)
            Dim monto As Decimal

            If Not Decimal.TryParse(txtMonto.Text.Trim(), monto) OrElse monto <= 0 Then
                MostrarMensaje("Ingrese un monto válido mayor que cero.", False)
                Return
            End If

            ' Obtener el ID del usuario en sesión para registrarlo como responsable del pago
            Dim idUsuario As Nullable(Of Integer) = Nothing
            If Session("IdUsuario") IsNot Nothing Then
                idUsuario = Convert.ToInt32(Session("IdUsuario"))
            End If

            Dim pago As New Pago() With {
                .IdReserva = idReserva,
                .Monto = monto,
                .IdMetodoPago = idMetodo,
                .IdUsuarioRegistro = idUsuario,
                .JustificacionExcedente = txtJustificacion.Text.Trim()
            }

            If pagoBL.Registrar(pago) Then

                ' Consultar el saldo después de registrar el pago
                Dim saldoRestante As Decimal =
        pagoBL.ObtenerSaldoReserva(idReserva)

                ' Si venimos desde Check-out y la reserva quedó pagada,
                ' regresar automáticamente para completar la salida
                If Request.QueryString("idReserva") IsNot Nothing AndAlso
       saldoRestante <= 0D Then

                    Response.Redirect("~/Paginas/CheckOut.aspx")
                    Return

                End If

                ' Si todavía existe saldo, permanecer en Pagos
                MostrarMensaje(
        "✔ Pago registrado correctamente. Saldo pendiente: B/. " &
        saldoRestante.ToString("N2"),
        True
    )

                CargarReservasConSaldo()
                CargarPagos()

                ' Volver a seleccionar la reserva si todavía tiene saldo
                Dim item As ListItem =
        ddlReserva.Items.FindByValue(idReserva.ToString())

                If item IsNot Nothing Then
                    ddlReserva.ClearSelection()
                    item.Selected = True
                    ActualizarSaldo()
                Else
                    LimpiarFormulario()
                End If

            Else

                MostrarMensaje(
        "No se pudo registrar el pago.",
        False
    )

            End If

        Catch ex As Exception
            MostrarMensaje(ex.Message, False)
        End Try
    End Sub

    ' ─────────────────────────────────────────────
    ' BÚSQUEDA
    ' ─────────────────────────────────────────────

    Protected Sub btnBuscar_Click(sender As Object, e As EventArgs)
        Try
            gvPagos.DataSource = pagoBL.BuscarPagos(txtBuscar.Text)
            gvPagos.DataBind()
        Catch ex As Exception
            MostrarMensaje(ex.Message, False)
        End Try
    End Sub

    Protected Sub btnMostrarTodos_Click(sender As Object, e As EventArgs)
        txtBuscar.Text = ""
        CargarPagos()
        lblMensaje.Text = ""
    End Sub

    ' ─────────────────────────────────────────────
    ' LIMPIAR FORMULARIO
    ' ─────────────────────────────────────────────

    Protected Sub btnLimpiar_Click(sender As Object, e As EventArgs)
        LimpiarFormulario()
        lblMensaje.Text = ""
    End Sub

    Private Sub LimpiarFormulario()
        If ddlReserva.Items.Count > 0 Then ddlReserva.SelectedIndex = 0
        If ddlMetodoPago.Items.Count > 0 Then ddlMetodoPago.SelectedIndex = 0
        txtMonto.Text = ""
        txtJustificacion.Text = ""
        divSaldo.Visible = False
    End Sub

    ' ─────────────────────────────────────────────
    ' UTILIDADES
    ' ─────────────────────────────────────────────

    Private Sub MostrarMensaje(mensaje As String, correcto As Boolean)
        lblMensaje.Text = mensaje
        If correcto Then
            lblMensaje.ForeColor = System.Drawing.Color.FromArgb(74, 82, 64)   ' verde olivo
            lblMensaje.BackColor = System.Drawing.Color.FromArgb(237, 232, 220) ' crema
        Else
            lblMensaje.ForeColor = System.Drawing.Color.FromArgb(180, 60, 60)   ' rojo suave
            lblMensaje.BackColor = System.Drawing.Color.FromArgb(253, 236, 236)
        End If
    End Sub

End Class
