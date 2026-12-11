Imports System.Data

Public Class ServicioBL

    Private ReadOnly servicioDAL As New ServicioDAL()

    Public Function ListarServicios() As DataTable
        Return servicioDAL.ListarServicios()
    End Function

    Public Function ListarServiciosInactivos() As DataTable
        Return servicioDAL.ListarServiciosInactivos()
    End Function

    Public Function BuscarServicios(texto As String) As DataTable
        If String.IsNullOrWhiteSpace(texto) Then
            Return servicioDAL.ListarServicios()
        End If

        Return servicioDAL.BuscarServicios(texto.Trim())
    End Function

    Public Function ListarReservasActivas() As DataTable
        Return servicioDAL.ListarReservasActivas()
    End Function

    Public Function ListarDetalleServicios() As DataTable
        Return servicioDAL.ListarDetalleServicios()
    End Function

    Public Function ListarServiciosReserva(
    idReserva As Integer
) As DataTable

        If idReserva <= 0 Then
            Throw New Exception(
            "El identificador de la reserva no es válido."
        )
        End If

        Return servicioDAL.ListarServiciosReserva(idReserva)

    End Function

    Public Function ObtenerPrecioServicio(idServicio As Integer) As Decimal
        If idServicio <= 0 Then
            Throw New Exception("Debe seleccionar un servicio.")
        End If

        Return servicioDAL.ObtenerPrecioServicio(idServicio)
    End Function

    Public Function Registrar(servicio As Servicio) As Boolean

        ValidarServicio(servicio)

        If servicioDAL.ExisteNombreServicio(servicio.NombreServicio) Then
            Throw New Exception("Ya existe un servicio con ese nombre.")
        End If

        Return servicioDAL.Insertar(servicio)

    End Function

    Public Function Actualizar(servicio As Servicio) As Boolean

        If servicio.IdServicio <= 0 Then
            Throw New Exception("Debe seleccionar un servicio antes de actualizar.")
        End If

        ValidarServicio(servicio)

        If servicioDAL.ExisteNombreServicio(
            servicio.NombreServicio,
            servicio.IdServicio
        ) Then
            Throw New Exception("Ya existe otro servicio con ese nombre.")
        End If

        Return servicioDAL.Actualizar(servicio)

    End Function

    Public Function Desactivar(idServicio As Integer) As Boolean
        If idServicio <= 0 Then
            Throw New Exception("El servicio seleccionado no es válido.")
        End If

        Return servicioDAL.Desactivar(idServicio)
    End Function

    Public Function Reactivar(idServicio As Integer) As Boolean
        If idServicio <= 0 Then
            Throw New Exception("El servicio seleccionado no es válido.")
        End If

        Return servicioDAL.Reactivar(idServicio)
    End Function

    Public Function AgregarServicioAReserva(detalle As DetalleServicio) As Boolean

        If detalle Is Nothing Then
            Throw New Exception("Los datos del servicio adicional no son válidos.")
        End If

        If detalle.IdReserva <= 0 Then
            Throw New Exception("Debe seleccionar una reserva.")
        End If

        If detalle.IdServicio <= 0 Then
            Throw New Exception("Debe seleccionar un servicio.")
        End If

        If detalle.Cantidad <= 0 Then
            Throw New Exception("La cantidad debe ser mayor que cero.")
        End If

        detalle.PrecioUnitario =
            servicioDAL.ObtenerPrecioServicio(detalle.IdServicio)

        detalle.Subtotal =
            detalle.PrecioUnitario * detalle.Cantidad

        Return servicioDAL.AgregarServicioAReserva(detalle)

    End Function

    Private Sub ValidarServicio(servicio As Servicio)

        If servicio Is Nothing Then
            Throw New Exception("Los datos del servicio no son válidos.")
        End If

        If String.IsNullOrWhiteSpace(servicio.NombreServicio) Then
            Throw New Exception("Debe ingresar el nombre del servicio.")
        End If

        If servicio.NombreServicio.Trim().Length > 50 Then
            Throw New Exception("El nombre del servicio no puede superar 50 caracteres.")
        End If

        If Not String.IsNullOrWhiteSpace(servicio.Descripcion) AndAlso
           servicio.Descripcion.Trim().Length > 255 Then

            Throw New Exception("La descripción no puede superar 255 caracteres.")

        End If

        If servicio.Precio <= 0 Then
            Throw New Exception("El precio del servicio debe ser mayor que cero.")
        End If

    End Sub

End Class
