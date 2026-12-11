Imports System.Data

Public Class ReservaBL

    Private ReadOnly reservaDAL As New ReservaDAL()

    ' ==========================================
    ' LISTAR RESERVAS PARA CHECK-IN
    ' ==========================================

    Public Function ListarReservasParaCheckIn() As DataTable

        Return reservaDAL.ListarReservasParaCheckIn()

    End Function


    Public Function ListarReservas() As DataTable
        Return reservaDAL.ListarReservas()
    End Function

    ' ==========================================
    ' REALIZAR CHECK-IN
    ' ==========================================

    Public Function RealizarCheckIn(
    idReserva As Integer,
    idUsuario As Integer
) As Boolean

        If idReserva <= 0 Then
            Throw New Exception(
            "La reserva seleccionada no es válida."
        )
        End If

        If idUsuario <= 0 Then
            Throw New Exception(
            "El usuario que realiza el Check-in no es válido."
        )
        End If

        Return reservaDAL.RealizarCheckIn(
        idReserva,
        idUsuario
    )

    End Function


    Public Function Registrar(
        reserva As Reserva,
        detalle As DetalleReserva
    ) As Integer

        ValidarReserva(reserva, detalle)

        ' Calcular cantidad de noches
        detalle.CantidadNoches =
            CInt(
                (reserva.FechaSalida.Date -
                 reserva.FechaEntrada.Date).TotalDays
            )

        ' Calcular subtotal de la habitación
        detalle.SubtotalHabitacion =
            detalle.TarifaNoche *
            detalle.CantidadNoches

        If reserva.Descuento < 0D OrElse reserva.Descuento > detalle.SubtotalHabitacion OrElse
           reserva.Descuento <> Math.Round(reserva.Descuento, 2) Then
            Throw New Exception("El descuento debe tener hasta dos decimales y estar entre cero y el subtotal de hospedaje.")
        End If
        Return reservaDAL.RegistrarReserva(
            reserva,
            detalle
        )

    End Function


    Private Sub ValidarReserva(
        reserva As Reserva,
        detalle As DetalleReserva
    )

        If reserva Is Nothing Then
            Throw New Exception(
                "Los datos de la reserva no son válidos."
            )
        End If

        If reserva.IdCliente <= 0 Then
            Throw New Exception(
                "Debe seleccionar un cliente."
            )
        End If

        If reserva.FechaSalida.Date <=
           reserva.FechaEntrada.Date Then

            Throw New Exception(
                "La fecha de salida debe ser posterior a la fecha de entrada."
            )

        End If

        If reserva.CantidadHuespedes <= 0 Then
            Throw New Exception(
                "La cantidad de huéspedes debe ser mayor que cero."
            )
        End If

        If reserva.IdEstadoReserva <> 1 AndAlso reserva.IdEstadoReserva <> 2 Then
            Throw New Exception(
                "Una reserva nueva debe estar Pendiente o Confirmada."
            )
        End If

        If reserva.IdUsuarioRegistro <= 0 Then
            Throw New Exception(
                "No se pudo identificar al usuario que registra la reserva."
            )
        End If


        ' ==========================================
        ' VALIDAR DETALLE / HABITACIÓN
        ' ==========================================

        If detalle Is Nothing Then
            Throw New Exception(
                "Debe seleccionar una habitación."
            )
        End If

        If detalle.IdHabitacion <= 0 Then
            Throw New Exception(
                "Debe seleccionar una habitación."
            )
        End If

        If If(reserva.Observaciones, "").Length > 500 Then
            Throw New Exception("Las observaciones no pueden superar 500 caracteres.")
        End If
        If detalle.TarifaNoche <= 0 Then
            Throw New Exception(
                "La tarifa de la habitación no es válida."
            )
        End If

    End Sub

    ' ==========================================
    ' LISTAR RESERVAS PARA CHECK-OUT
    ' ==========================================

    Public Function ListarReservasParaCheckOut() As DataTable

        Return reservaDAL.ListarReservasParaCheckOut()

    End Function

    ' ==========================================
    ' REALIZAR CHECK-OUT
    ' ==========================================

    Public Function RealizarCheckOut(
        idReserva As Integer,
        idUsuario As Integer
    ) As Boolean

        If idReserva <= 0 Then
            Throw New Exception(
                "La reserva seleccionada no es válida."
            )
        End If

        If idUsuario <= 0 Then
            Throw New Exception(
                "El usuario que realiza el Check-out no es válido."
            )
        End If

        Return reservaDAL.RealizarCheckOut(
            idReserva,
            idUsuario
        )

    End Function

    Public Function ConfirmarReserva(idReserva As Integer) As Boolean

        If idReserva <= 0 Then
            Throw New Exception(
                "La reserva seleccionada no es válida."
            )
        End If

        Return reservaDAL.ConfirmarReserva(idReserva)

    End Function

    ' ==========================================
    ' OBTENER COMPROBANTE DE CHECK-OUT
    ' ==========================================

    Public Function ObtenerComprobanteCheckOut(
        idReserva As Integer
    ) As DataTable

        If idReserva <= 0 Then
            Throw New Exception(
                "El identificador de la reserva no es válido."
            )
        End If

        Return reservaDAL.ObtenerComprobanteCheckOut(idReserva)

    End Function

    Public Function CancelarReserva(idReserva As Integer, idUsuario As Integer) As Boolean
        If idReserva <= 0 OrElse idUsuario <= 0 Then
            Throw New Exception("La reserva y el usuario deben ser válidos.")
        End If
        Return reservaDAL.CancelarReserva(idReserva, idUsuario)
    End Function
End Class