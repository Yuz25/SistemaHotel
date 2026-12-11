Public Class Usuario

    Public Property IdUsuario As Integer

    Public Property NombreUsuario As String

    Public Property ContrasenaHash As String

    Public Property PrimerNombre As String

    Public Property SegundoNombre As String

    Public Property PrimerApellido As String

    Public Property SegundoApellido As String

    Public Property CorreoElectronico As String

    Public Property IdRol As Integer

    Public Property NombreRol As String

    Public Property Activo As Boolean

    Public Property FechaCreacion As DateTime

    Public Property UltimoAcceso As Nullable(Of DateTime)

    Public ReadOnly Property NombreCompleto As String
        Get
            Dim partes As New List(Of String)

            If Not String.IsNullOrWhiteSpace(PrimerNombre) Then
                partes.Add(PrimerNombre)
            End If

            If Not String.IsNullOrWhiteSpace(SegundoNombre) Then
                partes.Add(SegundoNombre)
            End If

            If Not String.IsNullOrWhiteSpace(PrimerApellido) Then
                partes.Add(PrimerApellido)
            End If

            If Not String.IsNullOrWhiteSpace(SegundoApellido) Then
                partes.Add(SegundoApellido)
            End If

            Return String.Join(" ", partes)
        End Get
    End Property

End Class