Imports System.Data

Public Class RolBL

    Private ReadOnly rolDAL As New RolDAL()

    Public Function ListarRoles() As DataTable
        Return rolDAL.ListarRoles()
    End Function

End Class
