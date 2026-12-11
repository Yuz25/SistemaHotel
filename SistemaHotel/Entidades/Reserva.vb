Public Class Reserva

    Public Property IdReserva As Integer
    Public Property IdCliente As Integer

    Public Property FechaEntrada As DateTime
    Public Property FechaSalida As DateTime

    Public Property CantidadHuespedes As Integer

    Public Property Descuento As Decimal
    Public Property Impuestos As Decimal
    Public Property Subtotal As Decimal
    Public Property Total As Decimal

    Public Property IdEstadoReserva As Integer

    Public Property Observaciones As String

    Public Property FechaCreacion As DateTime
    Public Property IdUsuarioRegistro As Integer

    Public Property FechaHoraCheckin As Nullable(Of DateTime)
    Public Property IdUsuarioCheckin As Nullable(Of Integer)

    Public Property FechaHoraCheckout As Nullable(Of DateTime)
    Public Property IdUsuarioCheckout As Nullable(Of Integer)

    ' Datos para mostrar mediante JOIN
    Public Property NombreCliente As String
    Public Property EstadoReserva As String

End Class