Imports System.Data
Imports System.Web.UI.WebControls

Public Class CheckOut
    Inherits System.Web.UI.Page

    Private ReadOnly reservaBL As New ReservaBL()
    Private ReadOnly pagoBL As New PagoBL()


    ' ==========================================
    ' CARGAR PÁGINA
    ' ==========================================

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load

        If Session("IdUsuario") Is Nothing Then
            Response.Redirect("~/Paginas/Login.aspx")
            Return
        End If

        Dim rol As String = Convert.ToString(Session("Rol"))

        If Not Permisos.PuedeRealizarCheckOut(rol) Then
            Response.Redirect("~/Default.aspx")
            Return
        End If

        If Not IsPostBack Then
            CargarReservasParaCheckOut()
        End If

    End Sub

    ' ==========================================
    ' REALIZAR CHECK-OUT DESDE LA TABLA
    ' ==========================================

    Protected Sub gvCheckOut_RowCommand(
    sender As Object,
    e As GridViewCommandEventArgs
)

        If e.CommandName <> "RealizarCheckOut" Then
            Return
        End If

        Try

            Dim idReserva As Integer =
            Convert.ToInt32(e.CommandArgument)

            If Session("IdUsuario") Is Nothing Then
                Response.Redirect("~/Paginas/Login.aspx")
                Return
            End If

            Dim idUsuario As Integer =
    Convert.ToInt32(Session("IdUsuario"))

            ' Verificar que la reserva esté completamente pagada
            Dim saldoPendiente As Decimal =
    pagoBL.ObtenerSaldoReserva(idReserva)

            If saldoPendiente > 0D Then

                MostrarMensaje(
        "No se puede realizar el Check-out de la reserva #" &
        idReserva.ToString() &
        ". Tiene un saldo pendiente de B/. " &
        saldoPendiente.ToString("N2") &
        ". Registre el pago antes de continuar.",
        False
    )
                Response.Redirect(
                "~/Paginas/Pagos.aspx?idReserva=" & idReserva.ToString()
)
                Return

            End If

            Dim resultado As Boolean =
    reservaBL.RealizarCheckOut(
        idReserva,
        idUsuario
    )

            If resultado Then

                Response.Redirect(
        "~/Paginas/Comprobante.aspx?idReserva=" &
        idReserva.ToString()
    )

                Return

            End If

        Catch ex As Exception

            MostrarMensaje(
            "No se pudo realizar el Check-out: " &
            ex.Message,
            False
        )

        End Try

    End Sub


    ' ==========================================
    ' CARGAR RESERVAS PARA CHECK-OUT
    ' ==========================================

    Private Sub CargarReservasParaCheckOut()

        Try

            Dim tabla As DataTable =
                reservaBL.ListarReservasParaCheckOut()

            gvCheckOut.DataSource = tabla
            gvCheckOut.DataBind()

            If tabla.Rows.Count = 0 Then

                MostrarMensaje(
                    "No existen reservas pendientes de Check-out.",
                    False
                )

            Else

                lblMensaje.Text = ""

            End If

        Catch ex As Exception

            MostrarMensaje(
                "Error al cargar las reservas: " &
                ex.Message,
                False
            )

        End Try

    End Sub


    ' ==========================================
    ' MOSTRAR MENSAJE
    ' ==========================================

    Private Sub MostrarMensaje(
        mensaje As String,
        esExito As Boolean
    )

        lblMensaje.Text = mensaje

        If esExito Then
            lblMensaje.ForeColor =
                System.Drawing.Color.Green
        Else
            lblMensaje.ForeColor =
                System.Drawing.Color.Red
        End If

    End Sub

End Class