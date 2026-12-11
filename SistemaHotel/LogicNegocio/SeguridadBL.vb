Imports System.Security.Cryptography

Public Class SeguridadBL

    Public Shared Function GenerarHash(contrasena As String) As String

        Dim salt(15) As Byte

        Using rng As New RNGCryptoServiceProvider()
            rng.GetBytes(salt)
        End Using

        Using pbkdf2 As New Rfc2898DeriveBytes(contrasena, salt, 100000)
            Dim hash As Byte() = pbkdf2.GetBytes(32)

            Return Convert.ToBase64String(salt) & ":" &
                   Convert.ToBase64String(hash)
        End Using

    End Function


    Public Shared Function VerificarContrasena(contrasena As String,
                                               valorGuardado As String) As Boolean

        Try
            Dim partes As String() = valorGuardado.Split(":"c)

            If partes.Length <> 2 Then
                Return False
            End If

            Dim salt As Byte() = Convert.FromBase64String(partes(0))
            Dim hashGuardado As Byte() = Convert.FromBase64String(partes(1))

            Using pbkdf2 As New Rfc2898DeriveBytes(contrasena, salt, 100000)

                Dim hashIngresado As Byte() =
                    pbkdf2.GetBytes(hashGuardado.Length)

                Return CompararBytes(hashGuardado, hashIngresado)

            End Using

        Catch
            Return False
        End Try

    End Function


    Private Shared Function CompararBytes(a As Byte(),
                                          b As Byte()) As Boolean

        If a.Length <> b.Length Then
            Return False
        End If

        Dim diferencia As Integer = 0

        For i As Integer = 0 To a.Length - 1
            diferencia = diferencia Or (a(i) Xor b(i))
        Next

        Return diferencia = 0

    End Function

End Class