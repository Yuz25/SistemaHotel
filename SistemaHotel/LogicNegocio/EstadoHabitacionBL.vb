Imports System.Data

Public Class EstadoHabitacionBL

    Private ReadOnly estadoHabitacionDAL As New EstadoHabitacionDAL()

    Public Function ListarEstadosHabitacion() As DataTable
        Return estadoHabitacionDAL.ListarEstadosHabitacion()
    End Function

End Class