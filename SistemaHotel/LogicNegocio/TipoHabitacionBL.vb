Imports System.Data

Public Class TipoHabitacionBL

    Private ReadOnly tipoHabitacionDAL As New TipoHabitacionDAL()

    Public Function ListarTiposHabitacion() As DataTable
        Return tipoHabitacionDAL.ListarTiposHabitacion()
    End Function

End Class