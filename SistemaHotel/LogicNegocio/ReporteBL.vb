Imports System.Data

Public Class ReporteBL

    Private ReadOnly reporteDAL As New ReporteDAL()

    Public Function ReporteHabitaciones() As DataTable
        Return reporteDAL.ReporteHabitaciones()
    End Function

    Public Function ReporteReservas(
        fechaDesdeTexto As String,
        fechaHastaTexto As String,
        cliente As String,
        idEstado As Integer,
        habitacion As String
    ) As DataTable

        Dim fechaDesde As Nullable(Of DateTime) = Nothing
        Dim fechaHasta As Nullable(Of DateTime) = Nothing
        Dim fechaTemporal As DateTime

        If Not String.IsNullOrWhiteSpace(fechaDesdeTexto) Then
            If Not DateTime.TryParse(fechaDesdeTexto, fechaTemporal) Then
                Throw New Exception("La fecha desde no es válida.")
            End If
            fechaDesde = fechaTemporal
        End If

        If Not String.IsNullOrWhiteSpace(fechaHastaTexto) Then
            If Not DateTime.TryParse(fechaHastaTexto, fechaTemporal) Then
                Throw New Exception("La fecha hasta no es válida.")
            End If
            fechaHasta = fechaTemporal
        End If

        If fechaDesde.HasValue AndAlso fechaHasta.HasValue AndAlso
           fechaHasta.Value.Date < fechaDesde.Value.Date Then

            Throw New Exception("La fecha hasta no puede ser anterior a la fecha desde.")

        End If

        Return reporteDAL.ReporteReservas(
            fechaDesde,
            fechaHasta,
            If(cliente, "").Trim(),
            idEstado,
            If(habitacion, "").Trim()
        )

    End Function

    Public Function ReporteIngresos(
        fechaDesdeTexto As String,
        fechaHastaTexto As String
    ) As DataTable

        Dim fechas = ValidarRangoObligatorio(fechaDesdeTexto, fechaHastaTexto)
        Return reporteDAL.ReporteIngresos(fechas.Item1, fechas.Item2)

    End Function

    Public Function ResumenIngresos(
        fechaDesdeTexto As String,
        fechaHastaTexto As String
    ) As DataTable

        Dim fechas = ValidarRangoObligatorio(fechaDesdeTexto, fechaHastaTexto)
        Return reporteDAL.ResumenIngresos(fechas.Item1, fechas.Item2)

    End Function

    Public Function ReporteOcupacion(
        fechaDesdeTexto As String,
        fechaHastaTexto As String
    ) As DataTable

        Dim fechas = ValidarRangoObligatorio(fechaDesdeTexto, fechaHastaTexto)

        If (fechas.Item2 - fechas.Item1).TotalDays > 365 Then
            Throw New Exception("Seleccione un período de hasta 366 días para ocupación.")
        End If
        Return reporteDAL.ReporteOcupacion(fechas.Item1, fechas.Item2)

    End Function

    Public Function HistorialCliente(textoCliente As String) As DataTable
        Return reporteDAL.HistorialCliente(If(textoCliente, "").Trim())
    End Function

    Private Function ValidarRangoObligatorio(
        fechaDesdeTexto As String,
        fechaHastaTexto As String
    ) As Tuple(Of DateTime, DateTime)

        Dim fechaDesde As DateTime
        Dim fechaHasta As DateTime

        If Not DateTime.TryParse(fechaDesdeTexto, fechaDesde) Then
            Throw New Exception("Debe ingresar una fecha desde válida.")
        End If

        If Not DateTime.TryParse(fechaHastaTexto, fechaHasta) Then
            Throw New Exception("Debe ingresar una fecha hasta válida.")
        End If

        If fechaHasta.Date < fechaDesde.Date Then
            Throw New Exception("La fecha hasta no puede ser anterior a la fecha desde.")
        End If

        Return Tuple.Create(fechaDesde.Date, fechaHasta.Date)

    End Function

    Public Function ObtenerDashboard() As DataTable
        Return reporteDAL.ObtenerDashboard()
    End Function
End Class
