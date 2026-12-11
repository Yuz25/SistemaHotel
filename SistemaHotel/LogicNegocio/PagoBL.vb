Imports System.Data

Public Class PagoBL

    Private ReadOnly pagoDAL As New PagoDAL()

    Public Function ListarReservasConSaldo() As DataTable
        Return pagoDAL.ListarReservasConSaldo()
    End Function

    Public Function ListarMetodosPago() As DataTable
        Return pagoDAL.ListarMetodosPago()
    End Function

    Public Function ListarPagos() As DataTable
        Return pagoDAL.ListarPagos()
    End Function

    Public Function BuscarPagos(texto As String) As DataTable
        If String.IsNullOrWhiteSpace(texto) Then
            Return pagoDAL.ListarPagos()
        End If

        Return pagoDAL.BuscarPagos(texto.Trim())
    End Function

    Public Function ObtenerSaldoReserva(idReserva As Integer) As Decimal
        If idReserva <= 0 Then
            Throw New Exception("Debe seleccionar una reserva válida.")
        End If

        Return pagoDAL.ObtenerSaldoReserva(idReserva)
    End Function

    Public Function Registrar(pago As Pago) As Boolean

        ValidarPago(pago)

        Dim saldo As Decimal =
    Math.Round(
        pagoDAL.ObtenerSaldoReserva(pago.IdReserva),
        2
    )

        Dim montoPago As Decimal =
    Math.Round(
        pago.Monto,
        2
    )

        If montoPago > saldo AndAlso
   String.IsNullOrWhiteSpace(
       pago.JustificacionExcedente
   ) Then

            Throw New Exception(
        "El pago supera el saldo pendiente. " &
        "Debe escribir una justificación."
    )

        End If

        Return pagoDAL.Insertar(pago)

    End Function

    Private Sub ValidarPago(pago As Pago)

        If pago Is Nothing Then
            Throw New Exception("Los datos del pago no son válidos.")
        End If

        If pago.IdReserva <= 0 Then
            Throw New Exception("Debe seleccionar una reserva.")
        End If

        If pago.IdMetodoPago <= 0 Then
            Throw New Exception("Debe seleccionar un método de pago.")
        End If

        If pago.Monto <= 0 Then
            Throw New Exception("El monto del pago debe ser mayor que cero.")
        End If

        If Not String.IsNullOrWhiteSpace(pago.JustificacionExcedente) AndAlso
           pago.JustificacionExcedente.Trim().Length > 255 Then

            Throw New Exception("La justificación no puede superar 255 caracteres.")

        End If

    End Sub

End Class
