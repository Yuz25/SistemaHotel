Imports System.Data
Imports System.Web.UI.WebControls

Public Class Reportes
    Inherits System.Web.UI.Page

    Private ReadOnly reporteBL As New ReporteBL()
    Private ReadOnly estadoReservaBL As New EstadoReservaBL()

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load

        If Session("IdUsuario") Is Nothing Then
            Response.Redirect("~/Paginas/Login.aspx")
            Return
        End If

        Dim rol As String = Convert.ToString(Session("Rol"))

        If Not Permisos.PuedeVerReportes(rol) Then
            Response.Redirect("~/Default.aspx")
            Return
        End If

        If Not IsPostBack Then
            CargarEstadosReserva()
            SetFechasDefecto()
            CargarReporteHabitaciones()
            MostrarTab("Habitaciones")
        End If

    End Sub

    ' ─────────────────────────────────────────────
    ' INICIALIZACIÓN
    ' ─────────────────────────────────────────────

    Private Sub CargarEstadosReserva()
        Dim tabla As DataTable = estadoReservaBL.ListarEstadosReserva()
        ddlResEstado.DataSource = tabla
        ddlResEstado.DataTextField = "nombre_estado"
        ddlResEstado.DataValueField = "id_estado_reserva"
        ddlResEstado.DataBind()
        ddlResEstado.Items.Insert(0, New ListItem("-- Todos los estados --", "0"))
    End Sub

    Private Sub SetFechasDefecto()
        ' Fecha actual y primer día del mes para los rangos por defecto
        Dim hoy As DateTime = DateTime.Today
        Dim primeroMes As DateTime = New DateTime(hoy.Year, hoy.Month, 1)

        If String.IsNullOrEmpty(txtIngDesde.Text) Then
            txtIngDesde.Text = primeroMes.ToString("yyyy-MM-dd")
        End If
        If String.IsNullOrEmpty(txtIngHasta.Text) Then
            txtIngHasta.Text = hoy.ToString("yyyy-MM-dd")
        End If
        If String.IsNullOrEmpty(txtOcupDesde.Text) Then
            txtOcupDesde.Text = primeroMes.ToString("yyyy-MM-dd")
        End If
        If String.IsNullOrEmpty(txtOcupHasta.Text) Then
            txtOcupHasta.Text = hoy.ToString("yyyy-MM-dd")
        End If
    End Sub

    ' ─────────────────────────────────────────────
    ' TABS DE NAVEGACIÓN
    ' ─────────────────────────────────────────────

    Protected Sub btnTabHabitaciones_Click(sender As Object, e As EventArgs)
        MostrarTab("Habitaciones")
        CargarReporteHabitaciones()
    End Sub

    Protected Sub btnTabReservas_Click(sender As Object, e As EventArgs)
        MostrarTab("Reservas")
    End Sub

    Protected Sub btnTabIngresos_Click(sender As Object, e As EventArgs)
        MostrarTab("Ingresos")
    End Sub

    Protected Sub btnTabOcupacion_Click(sender As Object, e As EventArgs)
        MostrarTab("Ocupacion")
    End Sub

    Protected Sub btnTabHistorial_Click(sender As Object, e As EventArgs)
        MostrarTab("Historial")
    End Sub

    ''' <summary>
    ''' Muestra solamente el panel correspondiente al tab seleccionado
    ''' y actualiza el estilo visual de los botones de tab.
    ''' </summary>
    Private Sub MostrarTab(nombreTab As String)
        hfTabActivo.Value = nombreTab

        pnlHabitaciones.Visible = (nombreTab = "Habitaciones")
        pnlReservas.Visible     = (nombreTab = "Reservas")
        pnlIngresos.Visible     = (nombreTab = "Ingresos")
        pnlOcupacion.Visible    = (nombreTab = "Ocupacion")
        pnlHistorial.Visible    = (nombreTab = "Historial")

        btnTabHabitaciones.CssClass = If(nombreTab = "Habitaciones", "tab activo", "tab")
        btnTabReservas.CssClass     = If(nombreTab = "Reservas",     "tab activo", "tab")
        btnTabIngresos.CssClass     = If(nombreTab = "Ingresos",     "tab activo", "tab")
        btnTabOcupacion.CssClass    = If(nombreTab = "Ocupacion",    "tab activo", "tab")
        btnTabHistorial.CssClass    = If(nombreTab = "Historial",    "tab activo", "tab")
    End Sub

    ' ─────────────────────────────────────────────
    ' REPORTE 1: HABITACIONES
    ' ─────────────────────────────────────────────

    Private Sub CargarReporteHabitaciones()
        Try
            gvHabitaciones.DataSource = reporteBL.ReporteHabitaciones()
            gvHabitaciones.DataBind()
        Catch ex As Exception
            MostrarMensaje(lblMensajeHab, ex.Message, False)
        End Try
    End Sub

    ' ─────────────────────────────────────────────
    ' REPORTE 2: RESERVAS
    ' ─────────────────────────────────────────────

    Protected Sub btnGenerarReservas_Click(sender As Object, e As EventArgs)
        Try
            Dim tabla As DataTable = reporteBL.ReporteReservas(
                txtResDesde.Text,
                txtResHasta.Text,
                txtResCliente.Text,
                Convert.ToInt32(ddlResEstado.SelectedValue),
                txtResHabitacion.Text
            )
            gvReservas.DataSource = tabla
            gvReservas.DataBind()
        Catch ex As Exception
            MostrarMensaje(lblMensajeRes, ex.Message, False)
        End Try
    End Sub

    Protected Sub btnLimpiarReservas_Click(sender As Object, e As EventArgs)
        txtResDesde.Text = ""
        txtResHasta.Text = ""
        txtResCliente.Text = ""
        txtResHabitacion.Text = ""
        If ddlResEstado.Items.Count > 0 Then ddlResEstado.SelectedIndex = 0
        gvReservas.DataSource = Nothing
        gvReservas.DataBind()
        lblMensajeRes.Text = ""
    End Sub

    ' ─────────────────────────────────────────────
    ' REPORTE 3: INGRESOS
    ' ─────────────────────────────────────────────

    Protected Sub btnGenerarIngresos_Click(sender As Object, e As EventArgs)
        Try
            ' Tabla con detalle diario
            Dim tablaDetalle As DataTable = reporteBL.ReporteIngresos(
                txtIngDesde.Text,
                txtIngHasta.Text
            )
            gvIngresos.DataSource = tablaDetalle
            gvIngresos.DataBind()

            ' Resumen general del período
            Dim tablaResumen As DataTable = reporteBL.ResumenIngresos(
                txtIngDesde.Text,
                txtIngHasta.Text
            )

            If tablaResumen.Rows.Count > 0 Then
                Dim fila As DataRow = tablaResumen.Rows(0)
                lblResumenReservas.Text = fila("reservas_realizadas").ToString()
                lblResumenPagos.Text    = "B/. " & Convert.ToDecimal(fila("pagos_recibidos")).ToString("N2")
                lblResumenSaldos.Text   = "B/. " & Convert.ToDecimal(fila("saldos_pendientes")).ToString("N2")
            End If

        Catch ex As Exception
            MostrarMensaje(lblMensajeIng, ex.Message, False)
        End Try
    End Sub

    ' ─────────────────────────────────────────────
    ' REPORTE 4: OCUPACIÓN
    ' ─────────────────────────────────────────────

    Protected Sub btnGenerarOcupacion_Click(sender As Object, e As EventArgs)
        Try
            Dim tabla As DataTable = reporteBL.ReporteOcupacion(
                txtOcupDesde.Text,
                txtOcupHasta.Text
            )

            If tabla.Rows.Count > 0 Then
                Dim fila As DataRow = tabla.Rows(0)

                Dim total    As Integer = Convert.ToInt32(fila("total_habitaciones"))
                Dim ocupadas As Integer = Convert.ToInt32(fila("noches_ocupadas"))
                Dim pct      As Decimal = Convert.ToDecimal(fila("porcentaje_ocupacion"))

                lblTotalHab.Text   = total.ToString()
                lblHabOcupadas.Text = ocupadas.ToString()
                lblPorcentaje.Text  = pct.ToString("N1") & "%"

                ' Actualizar barra de progreso con estilo inline
                Dim anchoSeguro As Decimal = Math.Min(pct, 100)
                pnlBarra.Style("width") = anchoSeguro.ToString("0.0").Replace(",", ".") & "%"
            End If

        Catch ex As Exception
            MostrarMensaje(lblMensajeOcup, ex.Message, False)
        End Try
    End Sub

    ' ─────────────────────────────────────────────
    ' REPORTE 5: HISTORIAL POR CLIENTE
    ' ─────────────────────────────────────────────

    Protected Sub btnGenerarHistorial_Click(sender As Object, e As EventArgs)
        Try
            gvHistorial.DataSource = reporteBL.HistorialCliente(txtHistCliente.Text)
            gvHistorial.DataBind()
        Catch ex As Exception
            MostrarMensaje(lblMensajeHist, ex.Message, False)
        End Try
    End Sub

    Protected Sub btnVerTodosClientes_Click(sender As Object, e As EventArgs)
        txtHistCliente.Text = ""
        Try
            gvHistorial.DataSource = reporteBL.HistorialCliente("")
            gvHistorial.DataBind()
        Catch ex As Exception
            MostrarMensaje(lblMensajeHist, ex.Message, False)
        End Try
    End Sub

    ' ─────────────────────────────────────────────
    ' UTILIDADES
    ' ─────────────────────────────────────────────

    Private Sub MostrarMensaje(etiqueta As Label, mensaje As String, correcto As Boolean)
        etiqueta.Text = mensaje
        If correcto Then
            etiqueta.ForeColor = System.Drawing.Color.FromArgb(74, 82, 64)
            etiqueta.BackColor = System.Drawing.Color.FromArgb(237, 232, 220)
        Else
            etiqueta.ForeColor = System.Drawing.Color.FromArgb(180, 60, 60)
            etiqueta.BackColor = System.Drawing.Color.FromArgb(253, 236, 236)
        End If
    End Sub

End Class
