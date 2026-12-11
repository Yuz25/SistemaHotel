Imports System.Data

Public Class EstadoReservaBL

    Private ReadOnly estadoReservaDAL As New EstadoReservaDAL()

    Public Function ListarEstadosReserva() As DataTable
        Return estadoReservaDAL.ListarEstadosReserva()
    End Function

End Class