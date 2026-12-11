Imports MySql.Data.MySqlClient
Imports System.Data

Public Class ReporteDAL

    Private ReadOnly conexionBD As New Conexion()

    Public Function ReporteHabitaciones() As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
            "SELECT eh.nombre_estado, COUNT(h.id_habitacion) AS cantidad FROM estados_habitacion eh " &
            "LEFT JOIN habitaciones h ON h.id_estado_habitacion=eh.id_estado_habitacion AND h.activo=1 " &
            "GROUP BY eh.id_estado_habitacion, eh.nombre_estado ORDER BY eh.id_estado_habitacion;"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()
            Using cmd As New MySqlCommand(sql, cn)
                cn.Open()
                Using adaptador As New MySqlDataAdapter(cmd)
                    adaptador.Fill(tabla)
                End Using
            End Using
        End Using

        Return tabla

    End Function

    Public Function ReporteReservas(
        fechaDesde As Nullable(Of DateTime),
        fechaHasta As Nullable(Of DateTime),
        cliente As String,
        idEstado As Integer,
        habitacion As String
    ) As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
            "SELECT r.id_reserva, CONCAT(c.nombre, ' ', c.apellido) AS cliente, " &
            "h.numero_habitacion, r.fecha_entrada, r.fecha_salida, " &
            "er.nombre_estado AS estado_reserva, " &
            "r.total AS total_reserva, " &
            "IFNULL((SELECT SUM(p.monto) FROM pagos p WHERE p.id_reserva = r.id_reserva), 0) AS total_pagado, " &
            "GREATEST(r.total - IFNULL((SELECT SUM(p.monto) FROM pagos p WHERE p.id_reserva = r.id_reserva), 0), 0) AS saldo_pendiente " &
            "FROM reservas r " &
            "INNER JOIN clientes c ON c.id_cliente = r.id_cliente " &
            "INNER JOIN estados_reserva er ON er.id_estado_reserva = r.id_estado_reserva " &
            "LEFT JOIN detalle_reserva dr ON dr.id_reserva = r.id_reserva " &
            "LEFT JOIN habitaciones h ON h.id_habitacion = dr.id_habitacion " &
            "WHERE (@desde IS NULL OR r.fecha_entrada >= @desde) " &
            "AND (@hasta IS NULL OR r.fecha_entrada <= @hasta) " &
            "AND (@cliente = '' OR c.nombre LIKE @clienteLike OR c.apellido LIKE @clienteLike) " &
            "AND (@estado = 0 OR r.id_estado_reserva = @estado) " &
            "AND (@habitacion = '' OR h.numero_habitacion LIKE @habitacionLike) " &
            "ORDER BY r.fecha_entrada DESC, r.id_reserva DESC;"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()
            Using cmd As New MySqlCommand(sql, cn)

                If fechaDesde.HasValue Then
                    cmd.Parameters.AddWithValue("@desde", fechaDesde.Value.Date)
                Else
                    cmd.Parameters.AddWithValue("@desde", DBNull.Value)
                End If

                If fechaHasta.HasValue Then
                    cmd.Parameters.AddWithValue("@hasta", fechaHasta.Value.Date)
                Else
                    cmd.Parameters.AddWithValue("@hasta", DBNull.Value)
                End If

                cmd.Parameters.AddWithValue("@cliente", cliente)
                cmd.Parameters.AddWithValue("@clienteLike", "%" & cliente & "%")
                cmd.Parameters.AddWithValue("@estado", idEstado)
                cmd.Parameters.AddWithValue("@habitacion", habitacion)
                cmd.Parameters.AddWithValue("@habitacionLike", "%" & habitacion & "%")

                cn.Open()
                Using adaptador As New MySqlDataAdapter(cmd)
                    adaptador.Fill(tabla)
                End Using
            End Using
        End Using

        Return tabla

    End Function

    Public Function ReporteIngresos(
        fechaDesde As DateTime,
        fechaHasta As DateTime
    ) As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
            "SELECT DATE(p.fecha_pago) AS fecha, COUNT(*) AS pagos_recibidos, " &
            "SUM(p.monto) AS ingresos " &
            "FROM pagos p " &
            "WHERE DATE(p.fecha_pago) BETWEEN @desde AND @hasta " &
            "GROUP BY DATE(p.fecha_pago) " &
            "ORDER BY fecha ASC;"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()
            Using cmd As New MySqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@desde", fechaDesde.Date)
                cmd.Parameters.AddWithValue("@hasta", fechaHasta.Date)
                cn.Open()
                Using adaptador As New MySqlDataAdapter(cmd)
                    adaptador.Fill(tabla)
                End Using
            End Using
        End Using

        Return tabla

    End Function

    Public Function ResumenIngresos(
        fechaDesde As DateTime,
        fechaHasta As DateTime
    ) As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
            "SELECT " &
            "(SELECT COUNT(*) FROM reservas WHERE fecha_creacion >= @desdeInicio AND fecha_creacion < @hastaFin) AS reservas_realizadas, " &
            "(SELECT IFNULL(SUM(monto), 0) FROM pagos WHERE fecha_pago >= @desdeInicio AND fecha_pago < @hastaFin) AS pagos_recibidos, " &
            "(SELECT IFNULL(SUM(GREATEST(r.total-IFNULL((SELECT SUM(p.monto) FROM pagos p WHERE p.id_reserva=r.id_reserva),0),0)),0) " &
            "FROM reservas r WHERE r.id_estado_reserva<>3 AND r.fecha_creacion>=@desdeInicio AND r.fecha_creacion<@hastaFin) AS saldos_pendientes;"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()
            Using cmd As New MySqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@desdeInicio", fechaDesde.Date)
                cmd.Parameters.AddWithValue("@hastaFin", fechaHasta.Date.AddDays(1))
                cn.Open()
                Using adaptador As New MySqlDataAdapter(cmd)
                    adaptador.Fill(tabla)
                End Using
            End Using
        End Using

        Return tabla

    End Function

    Public Function ReporteOcupacion(fechaDesde As DateTime, fechaHasta As DateTime) As DataTable
        Dim tabla As New DataTable()
        Dim sql As String =
            "WITH RECURSIVE dias AS (SELECT DATE(@desde) AS dia UNION ALL SELECT DATE_ADD(dia, INTERVAL 1 DAY) FROM dias WHERE dia < DATE(@hasta)) " &
            "SELECT COUNT(DISTINCT h.id_habitacion) AS total_habitaciones, COUNT(*) AS noches_disponibles, " &
            "IFNULL(SUM(EXISTS(SELECT 1 FROM detalle_reserva dr INNER JOIN reservas r ON r.id_reserva=dr.id_reserva " &
            "WHERE dr.id_habitacion=h.id_habitacion AND r.id_estado_reserva IN (2,4,5) " &
            "AND r.fecha_entrada <= d.dia AND r.fecha_salida > d.dia)),0) AS noches_ocupadas " &
            "FROM habitaciones h CROSS JOIN dias d WHERE h.activo=1;"
        Using cn = conexionBD.ObtenerConexion()
            Using cmd As New MySqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@desde", fechaDesde.Date)
                cmd.Parameters.AddWithValue("@hasta", fechaHasta.Date)
                cn.Open()
                Using adaptador As New MySqlDataAdapter(cmd)
                    adaptador.Fill(tabla)
                End Using
            End Using
        End Using
        tabla.Columns.Add("porcentaje_ocupacion", GetType(Decimal))
        Dim noches = Convert.ToDecimal(tabla.Rows(0)("noches_disponibles"))
        tabla.Rows(0)("porcentaje_ocupacion") = If(noches = 0, 0D, Math.Round(Convert.ToDecimal(tabla.Rows(0)("noches_ocupadas")) * 100D / If(noches = 0, 1D, noches), 2))
        Return tabla
    End Function

    Public Function HistorialCliente(textoCliente As String) As DataTable

        Dim tabla As New DataTable()

        Dim sql As String =
            "SELECT r.id_reserva, CONCAT(c.nombre, ' ', c.apellido) AS cliente, " &
            "h.numero_habitacion, r.fecha_entrada, r.fecha_salida, " &
            "er.nombre_estado AS estado_reserva, r.total AS total_reserva, " &
            "IFNULL(SUM(p.monto), 0) AS total_pagado, " &
            "GREATEST(r.total - IFNULL(SUM(p.monto), 0), 0) AS saldo_pendiente " &
            "FROM reservas r " &
            "INNER JOIN clientes c ON c.id_cliente = r.id_cliente " &
            "INNER JOIN estados_reserva er ON er.id_estado_reserva = r.id_estado_reserva " &
            "LEFT JOIN detalle_reserva dr ON dr.id_reserva = r.id_reserva " &
            "LEFT JOIN habitaciones h ON h.id_habitacion = dr.id_habitacion " &
            "LEFT JOIN pagos p ON p.id_reserva = r.id_reserva " &
            "WHERE @cliente = '' " &
            "OR c.nombre LIKE @clienteLike " &
            "OR c.apellido LIKE @clienteLike " &
            "OR c.documento_identidad LIKE @clienteLike " &
            "GROUP BY r.id_reserva, c.nombre, c.apellido, h.numero_habitacion, " &
            "r.fecha_entrada, r.fecha_salida, er.nombre_estado, r.total " &
            "ORDER BY r.fecha_entrada DESC, r.id_reserva DESC;"

        Using cn As MySqlConnection = conexionBD.ObtenerConexion()
            Using cmd As New MySqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@cliente", textoCliente)
                cmd.Parameters.AddWithValue("@clienteLike", "%" & textoCliente & "%")
                cn.Open()
                Using adaptador As New MySqlDataAdapter(cmd)
                    adaptador.Fill(tabla)
                End Using
            End Using
        End Using

        Return tabla

    End Function

    Public Function ObtenerDashboard() As DataTable
        Dim sql As String = "SELECT " &
            "(SELECT COUNT(*) FROM habitaciones WHERE activo=1) AS total_habitaciones, " &
            "(SELECT COUNT(*) FROM habitaciones WHERE activo=1 AND id_estado_habitacion=1) AS disponibles, " &
            "(SELECT COUNT(*) FROM habitaciones WHERE activo=1 AND id_estado_habitacion=3) AS ocupadas, " &
            "(SELECT COUNT(*) FROM habitaciones WHERE activo=1 AND id_estado_habitacion=2) AS reservadas, " &
            "(SELECT COUNT(*) FROM habitaciones WHERE activo=1 AND id_estado_habitacion=4) AS mantenimiento, " &
            "(SELECT COUNT(*) FROM reservas WHERE fecha_entrada=CURDATE() AND id_estado_reserva<>3) AS reservas_hoy, " &
            "(SELECT COUNT(*) FROM reservas WHERE id_estado_reserva=1) AS pendientes, " &
            "(SELECT COUNT(*) FROM reservas WHERE id_estado_reserva=2) AS confirmadas, " &
            "(SELECT IFNULL(SUM(monto),0) FROM pagos WHERE fecha_pago>=CURDATE() AND fecha_pago<CURDATE()+INTERVAL 1 DAY) AS ingreso_dia, " &
            "(SELECT IFNULL(SUM(monto),0) FROM pagos WHERE fecha_pago>=DATE_SUB(CURDATE(),INTERVAL WEEKDAY(CURDATE()) DAY) AND fecha_pago<CURDATE()+INTERVAL 1 DAY) AS ingreso_semana, " &
            "(SELECT IFNULL(SUM(monto),0) FROM pagos WHERE fecha_pago>=DATE_FORMAT(CURDATE(),'%Y-%m-01') AND fecha_pago<CURDATE()+INTERVAL 1 DAY) AS ingreso_mes;"
        Dim tabla As New DataTable()
        Using cn = conexionBD.ObtenerConexion()
            Using cmd As New MySqlCommand(sql, cn)
                cn.Open()
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(tabla)
                End Using
            End Using
        End Using
        Return tabla
    End Function
End Class
