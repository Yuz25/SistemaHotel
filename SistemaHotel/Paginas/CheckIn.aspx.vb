Imports System.Data
Imports System.Web.UI.WebControls

Public Class CheckIn
    Inherits System.Web.UI.Page

    Private ReadOnly reservaBL As New ReservaBL()


    ' ==========================================
    ' CARGAR PÁGINA
    ' ==========================================

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load

        If Session("IdUsuario") Is Nothing Then
            Response.Redirect("~/Paginas/Login.aspx")
            Return
        End If

        Dim rol As String = Convert.ToString(Session("Rol"))

        If Not Permisos.PuedeRealizarCheckIn(rol) Then
            Response.Redirect("~/Default.aspx")
            Return
        End If

        If Not IsPostBack Then
            CargarReservasParaCheckIn()
        End If

    End Sub


    ' ==========================================
    ' CARGAR RESERVAS PARA CHECK-IN
    ' ==========================================

    Private Sub CargarReservasParaCheckIn()

        Try

            Dim tabla As DataTable =
                reservaBL.ListarReservasParaCheckIn()

            gvCheckIn.DataSource = tabla
            gvCheckIn.DataBind()

            If tabla.Rows.Count = 0 Then

                MostrarMensaje(
                    "No existen reservas pendientes de Check-in.",
                    False
                )

            Else

                lblMensaje.Text = ""

            End If

        Catch ex As Exception

            MostrarMensaje(
                "Error al cargar las reservas: " & ex.Message,
                False
            )

        End Try

    End Sub

    ' ==========================================
    ' REALIZAR CHECK-IN DESDE LA TABLA
    ' ==========================================

    Protected Sub gvCheckIn_RowCommand(
    sender As Object,
    e As GridViewCommandEventArgs
)

        If e.CommandName <> "RealizarCheckIn" Then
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

            Dim resultado As Boolean =
            reservaBL.RealizarCheckIn(
                idReserva,
                idUsuario
            )

            If resultado Then

                CargarReservasParaCheckIn()

                MostrarMensaje(
                "Check-in de la reserva #" &
                idReserva.ToString() &
                " realizado correctamente.",
                True
            )

            End If

        Catch ex As Exception

            MostrarMensaje(
            "No se pudo realizar el Check-in: " &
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