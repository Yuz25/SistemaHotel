Imports System.Data

Public Class Comprobante
    Inherits System.Web.UI.Page

    Private ReadOnly reservaBL As New ReservaBL()

    Protected Sub Page_Load(
        ByVal sender As Object,
        ByVal e As EventArgs
    ) Handles Me.Load

        If Session("IdUsuario") Is Nothing Then
            Response.Redirect("~/Paginas/Login.aspx")
            Return
        End If

        If Not IsPostBack Then
            CargarComprobante()
        End If

    End Sub


    ' ==========================================
    ' CARGAR COMPROBANTE
    ' ==========================================

    Private Sub CargarComprobante()

        Try

            Dim idReserva As Integer

            If Not Integer.TryParse(
                Request.QueryString("idReserva"),
                idReserva
            ) Then

                MostrarError(
                    "No se especificó una reserva válida."
                )

                Return

            End If


            Dim tabla As DataTable =
                reservaBL.ObtenerComprobanteCheckOut(idReserva)

            If tabla.Rows.Count = 0 Then

                MostrarError(
                    "No se encontró un Check-out finalizado " &
                    "para la reserva indicada."
                )

                Return

            End If


            Dim fila As DataRow = tabla.Rows(0)

            ' ------------------------------------------
            ' DATOS GENERALES
            ' ------------------------------------------

            lblIdReserva.Text =
                fila("id_reserva").ToString()

            lblCliente.Text =
                fila("nombre_cliente").ToString()

            lblHabitacion.Text =
                fila("numero_habitacion").ToString() &
                " - " &
                fila("tipo_habitacion").ToString()

            lblEntrada.Text =
                Convert.ToDateTime(
                    fila("fecha_entrada")
                ).ToString("dd/MM/yyyy")

            lblSalida.Text =
                Convert.ToDateTime(
                    fila("fecha_salida")
                ).ToString("dd/MM/yyyy")

            lblHuespedes.Text =
                fila("cantidad_huespedes").ToString()

            lblFechaCheckout.Text =
                Convert.ToDateTime(
                    fila("fecha_hora_checkout")
                ).ToString("dd/MM/yyyy HH:mm")

            lblUsuario.Text =
                fila("usuario_checkout").ToString()

            ' ------------------------------------------
            ' TOTALES
            ' ------------------------------------------

            Dim totalEstadia As Decimal =
    Convert.ToDecimal(
        fila("total_estadia")
    )

            Dim totalServicios As Decimal =
    Convert.ToDecimal(
        fila("total_servicios")
    )

            Dim totalHospedaje As Decimal =
    Convert.ToDecimal(fila("subtotal")) - totalServicios

            Dim totalPagado As Decimal =
    Convert.ToDecimal(
        fila("total_pagado")
    )

            Dim saldo As Decimal =
    totalEstadia - totalPagado


            lblHospedaje.Text =
    "B/. " & totalHospedaje.ToString("N2")

            lblImpuestos.Text = "B/. " & Convert.ToDecimal(fila("impuestos")).ToString("N2")
            lblDescuento.Text = "B/. " & Convert.ToDecimal(fila("descuento")).ToString("N2")
            lblServicios.Text =
    "B/. " & totalServicios.ToString("N2")

            lblTotal.Text =
    "B/. " & totalEstadia.ToString("N2")

            lblPagado.Text =
    "B/. " & totalPagado.ToString("N2")

            lblSaldo.Text =
    "B/. " & saldo.ToString("N2")


            ' ------------------------------------------
            ' SERVICIOS
            ' ------------------------------------------

            CargarServicios(idReserva)

        Catch ex As Exception

            MostrarError(
                "No se pudo cargar el comprobante: " &
                ex.Message
            )

        End Try

    End Sub


    ' ==========================================
    ' CARGAR SERVICIOS DE LA RESERVA
    ' ==========================================

    Private Sub CargarServicios(
        idReserva As Integer
    )

        Dim servicioBL As New ServicioBL()

        Dim tablaServicios As DataTable =
            servicioBL.ListarServiciosReserva(idReserva)

        gvServicios.DataSource = tablaServicios
        gvServicios.DataBind()

    End Sub


    ' ==========================================
    ' MOSTRAR ERROR
    ' ==========================================

    Private Sub MostrarError(
        mensaje As String
    )

        lblMensaje.Text = mensaje
        lblMensaje.ForeColor =
            System.Drawing.Color.Red

        lblMensaje.Visible = True

    End Sub

End Class