Imports System.Data
Imports System.Text.RegularExpressions

Public Class ClienteBL

    Private ReadOnly clienteDAL As New ClienteDAL()


    Public Function ListarClientes() As DataTable
        Return clienteDAL.ListarClientes()
    End Function

    Public Function ListarClientesInactivos() As DataTable
        Return clienteDAL.ListarClientesInactivos()
    End Function


    Public Function BuscarClientes(texto As String) As DataTable

        If String.IsNullOrWhiteSpace(texto) Then
            Return clienteDAL.ListarClientes()
        End If

        Return clienteDAL.BuscarClientes(texto.Trim())

    End Function


    Public Function Registrar(cliente As Cliente) As Boolean

        ValidarCliente(cliente)

        Dim clienteExistente As DataRow =
        clienteDAL.ObtenerPorDocumento(
            cliente.DocumentoIdentidad
        )

        If clienteExistente IsNot Nothing Then

            Dim activo As Boolean =
            Convert.ToBoolean(
                clienteExistente("activo")
            )

            If activo Then

                Throw New Exception(
                "Ya existe un cliente activo con el documento de identidad " &
                cliente.DocumentoIdentidad & "."
            )

            Else

                Throw New Exception(
                "Este cliente ya está registrado, pero se encuentra desactivado."
            )

            End If

        End If

        Return clienteDAL.Insertar(cliente)

    End Function


    Public Function Actualizar(cliente As Cliente) As Boolean

        ValidarCliente(cliente)
        If cliente.IdCliente <= 0 Then
            Throw New Exception("El cliente seleccionado no es válido.")
        End If

        Dim existente = clienteDAL.ObtenerPorDocumento(cliente.DocumentoIdentidad)
        If existente IsNot Nothing AndAlso Convert.ToInt32(existente("id_cliente")) <> cliente.IdCliente Then
            Throw New Exception("Ya existe otro cliente con ese documento de identidad.")
        End If
        Return clienteDAL.Actualizar(cliente)

    End Function


    Public Function Desactivar(idCliente As Integer) As Boolean

        If idCliente <= 0 Then
            Throw New Exception("El cliente seleccionado no es válido.")
        End If

        Return clienteDAL.Desactivar(idCliente)

    End Function

    Public Function Reactivar(idCliente As Integer) As Boolean

        If idCliente <= 0 Then
            Throw New Exception(
            "El cliente seleccionado no es válido."
        )
        End If

        Return clienteDAL.Reactivar(idCliente)

    End Function


    Private Sub ValidarCliente(cliente As Cliente)

        If cliente Is Nothing Then
            Throw New Exception("Los datos del cliente no son válidos.")
        End If

        If String.IsNullOrWhiteSpace(cliente.Nombre) Then
            Throw New Exception("Debe ingresar el nombre.")
        End If

        If String.IsNullOrWhiteSpace(cliente.Apellido) Then
            Throw New Exception("Debe ingresar el apellido.")
        End If

        If String.IsNullOrWhiteSpace(cliente.DocumentoIdentidad) Then
            Throw New Exception("Debe ingresar el documento de identidad.")
        End If

        If cliente.IdPais <= 0 Then
            Throw New Exception("Debe seleccionar un país.")
        End If

        cliente.Nombre = cliente.Nombre.Trim()
        cliente.Apellido = cliente.Apellido.Trim()
        cliente.DocumentoIdentidad = cliente.DocumentoIdentidad.Trim()
        cliente.Telefono = If(cliente.Telefono, "").Trim()
        cliente.CorreoElectronico = If(cliente.CorreoElectronico, "").Trim()
        cliente.Direccion = If(cliente.Direccion, "").Trim()

        If cliente.Nombre.Length > 15 OrElse cliente.Apellido.Length > 20 OrElse
           cliente.DocumentoIdentidad.Length > 24 OrElse cliente.Telefono.Length > 15 OrElse
           cliente.CorreoElectronico.Length > 60 OrElse cliente.Direccion.Length > 100 Then

            Throw New Exception("Revise la longitud: nombre 15, apellido 20, documento 20, teléfono 15, correo 60 y dirección 100 caracteres.")

        End If

        If Not Regex.IsMatch(cliente.Nombre, "^[A-Za-zÁÉÍÓÚáéíóúÑñÜü\s]+$") Then
            Throw New Exception("El nombre solo puede contener letras y espacios.")
        End If

        If Not Regex.IsMatch(cliente.Apellido, "^[A-Za-zÁÉÍÓÚáéíóúÑñÜü\s]+$") Then
            Throw New Exception("El apellido solo puede contener letras y espacios.")
        End If

        ValidarDocumento(cliente.DocumentoIdentidad)

        If cliente.CorreoElectronico <> "" AndAlso
           Not Regex.IsMatch(cliente.CorreoElectronico, "^[^@\s]+@[^@\s]+\.[^@\s]+$") Then
            Throw New Exception("El correo electrónico no tiene un formato válido.")
        End If
        If cliente.Telefono <> "" AndAlso
           (Not Regex.IsMatch(cliente.Telefono, "^\+?[0-9 ()-]+$") OrElse
            Regex.Replace(cliente.Telefono, "\D", "").Length < 7 OrElse
            Regex.Replace(cliente.Telefono, "\D", "").Length > 15) Then
            Throw New Exception("El teléfono debe contener entre 7 y 15 dígitos; puede incluir +, espacios, paréntesis y guiones.")
        End If
    End Sub

    Private Sub ValidarDocumento(documento As String)

        If documento.StartsWith("CED-", StringComparison.OrdinalIgnoreCase) Then

            Dim cedula As String = documento.Substring(4)

            If cedula.Length < 4 OrElse cedula.Length > 20 OrElse
               Not Regex.IsMatch(cedula, "^[A-Z0-9-]+$") Then

                Throw New Exception("La cédula debe tener entre 4 y 20 caracteres; solo letras, números y guiones.")

            End If

            Return

        End If

        If documento.StartsWith("PAS-", StringComparison.OrdinalIgnoreCase) Then

            Dim pasaporte As String = documento.Substring(4)

            If pasaporte.Length < 6 OrElse pasaporte.Length > 15 OrElse
               Not Regex.IsMatch(pasaporte, "^[A-Z0-9]+$") Then

                Throw New Exception("El pasaporte debe tener entre 6 y 15 caracteres alfanuméricos, sin símbolos.")

            End If

            Return

        End If

        Throw New Exception("Debe indicar si el documento es cédula o pasaporte.")

    End Sub

End Class
