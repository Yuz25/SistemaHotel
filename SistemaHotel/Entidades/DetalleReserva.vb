Public Class DetalleReserva

    Public Property IdDetalleReserva As Integer
    Public Property IdReserva As Integer
    Public Property IdHabitacion As Integer

    Public Property TarifaNoche As Decimal
    Public Property CantidadNoches As Integer
    Public Property SubtotalHabitacion As Decimal

    ' Datos para mostrar mediante JOIN
    Public Property NumeroHabitacion As String
    Public Property TipoHabitacion As String

End Class