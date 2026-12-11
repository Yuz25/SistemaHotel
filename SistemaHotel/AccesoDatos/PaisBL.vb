Imports System.Data

Public Class PaisBL

    Private ReadOnly paisDAL As New PaisDAL()

    Public Function ListarPaises() As DataTable
        Return paisDAL.ListarPaises()
    End Function

End Class