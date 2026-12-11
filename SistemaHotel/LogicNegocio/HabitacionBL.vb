Imports System.Data

Public Class HabitacionBL



    Private ReadOnly habitacionDAL As New HabitacionDAL()


    Public Function ListarHabitaciones() As DataTable
        Return habitacionDAL.ListarHabitaciones()
    End Function

    Public Function ListarHabitacionesInactivas() As DataTable
        Return habitacionDAL.ListarHabitacionesInactivas()
    End Function


    Public Function Reactivar(idHabitacion As Integer) As Boolean

        If idHabitacion <= 0 Then
            Throw New Exception(
            "La habitación seleccionada no es válida."
        )
        End If

        Return habitacionDAL.Reactivar(idHabitacion)

    End Function


    Public Function BuscarHabitaciones(texto As String) As DataTable

        If String.IsNullOrWhiteSpace(texto) Then
            Return habitacionDAL.ListarHabitaciones()
        End If

        Return habitacionDAL.BuscarHabitaciones(texto.Trim())

    End Function


    ' ==========================================
    ' HABITACIONES DISPONIBLES POR FECHAS
    ' ==========================================

    Public Function ListarHabitacionesDisponibles(
    fechaEntrada As DateTime,
    fechaSalida As DateTime
) As DataTable

        If fechaSalida.Date <= fechaEntrada.Date Then
            Throw New Exception(
            "La fecha de salida debe ser posterior a la fecha de entrada."
        )
        End If

        Return habitacionDAL.ListarHabitacionesDisponibles(
        fechaEntrada,
        fechaSalida
    )

    End Function



    Public Function Registrar(habitacion As Habitacion) As Boolean

        ValidarHabitacion(habitacion)

        If habitacionDAL.ExisteNumeroHabitacion(
        habitacion.NumeroHabitacion
    ) Then

            Throw New Exception(
            "Ya existe una habitación registrada con el número " &
            habitacion.NumeroHabitacion & "."
        )

        End If

        Return habitacionDAL.Insertar(habitacion)

    End Function


    Public Function Actualizar(habitacion As Habitacion) As Boolean

        If habitacion.IdHabitacion <= 0 Then
            Throw New Exception(
            "La habitación seleccionada no es válida."
        )
        End If

        ValidarHabitacion(habitacion)

        If habitacionDAL.ExisteNumeroHabitacion(
        habitacion.NumeroHabitacion,
        habitacion.IdHabitacion
    ) Then

            Throw New Exception(
            "Ya existe otra habitación registrada con el número " &
            habitacion.NumeroHabitacion & "."
        )

        End If

        Return habitacionDAL.Actualizar(habitacion)

    End Function


    Public Function Desactivar(idHabitacion As Integer) As Boolean

        If idHabitacion <= 0 Then
            Throw New Exception(
                "La habitación seleccionada no es válida."
            )
        End If

        Return habitacionDAL.Desactivar(idHabitacion)

    End Function




    Private Sub ValidarHabitacion(habitacion As Habitacion)

        If habitacion Is Nothing Then
            Throw New Exception(
                "Los datos de la habitación no son válidos."
            )
        End If

        If String.IsNullOrWhiteSpace(
            habitacion.NumeroHabitacion
        ) Then
            Throw New Exception(
                "Debe ingresar el número de habitación."
            )
        End If

        If habitacion.IdTipoHabitacion <= 0 Then
            Throw New Exception(
                "Debe seleccionar un tipo de habitación."
            )
        End If

        If habitacion.Capacidad <= 0 Then
            Throw New Exception(
                "La capacidad debe ser mayor que cero."
            )
        End If

        If habitacion.PrecioNoche <= 0 Then
            Throw New Exception(
                "El precio por noche debe ser mayor que cero."
            )
        End If

        If habitacion.IdEstadoHabitacion <= 0 Then
            Throw New Exception(
                "Debe seleccionar un estado para la habitación."
            )
        End If

    End Sub


End Class