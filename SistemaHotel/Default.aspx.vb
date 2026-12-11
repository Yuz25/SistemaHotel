Public Class _Default
    Inherits Page

    Protected Sub Page_Load(ByVal sender As Object,
                            ByVal e As EventArgs) Handles Me.Load


        'Verificar que exista una sesión iniciada
        If Session("IdUsuario") Is Nothing Then
            Response.Redirect("~/Paginas/Login.aspx")
            Return
        End If

        Dim rol = Convert.ToString(Session("Rol"))
        lnkCheckIn.Visible = Permisos.PuedeRealizarCheckIn(rol)
        lnkCheckOut.Visible = Permisos.PuedeRealizarCheckOut(rol)
        lnkReportes.Visible = Permisos.PuedeVerReportes(rol)
        lnkUsuarios.Visible = Permisos.PuedeGestionarUsuarios(rol)
        If Not IsPostBack Then

            lblNombreUsuario.Text = If(Session("NombreCompleto") IsNot Nothing, Session("NombreCompleto").ToString(), "Usuario")
            lblRol.Text = If(Session("Rol") IsNot Nothing, Session("Rol").ToString(), "")

            CargarResumenHabitaciones()

        End If

    End Sub

    Private Sub CargarResumenHabitaciones()
        Try
            Dim fila = New ReporteBL().ObtenerDashboard().Rows(0)
            lblTotalHabitaciones.Text = fila("total_habitaciones").ToString()
            lblDisponibles.Text = fila("disponibles").ToString()
            lblOcupadas.Text = fila("ocupadas").ToString()
            lblReservadas.Text = fila("reservadas").ToString()
            lblMantenimiento.Text = fila("mantenimiento").ToString()
            lblReservasHoy.Text = fila("reservas_hoy").ToString()
            lblPendientes.Text = fila("pendientes").ToString()
            lblConfirmadas.Text = fila("confirmadas").ToString()
            lblIngresoDia.Text = "B/. " & Convert.ToDecimal(fila("ingreso_dia")).ToString("N2")
            lblIngresoSemana.Text = "B/. " & Convert.ToDecimal(fila("ingreso_semana")).ToString("N2")
            lblIngresoMes.Text = "B/. " & Convert.ToDecimal(fila("ingreso_mes")).ToString("N2")
        Catch ex As Exception
            lblErrorDashboard.Text = "No se pudo consultar el resumen. Verifique la conexión e inténtelo nuevamente."
        End Try
    End Sub

    Protected Sub btnCerrarSesion_Click(sender As Object,
                                        e As EventArgs)

        Session.Clear()
        Session.Abandon()

        Response.Redirect("~/Paginas/Login.aspx")

    End Sub

End Class