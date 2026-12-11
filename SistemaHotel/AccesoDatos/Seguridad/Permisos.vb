Public NotInheritable Class Permisos

    Private Sub New()
    End Sub

    ' ==========================================
    ' ROLES
    ' ==========================================

    Public Shared Function EsAdministrador(rol As String) As Boolean
        Return rol = "Administrador"
    End Function

    Public Shared Function EsRecepcionista(rol As String) As Boolean
        Return rol = "Recepcionista"
    End Function

    Public Shared Function EsSupervisor(rol As String) As Boolean
        Return rol = "Supervisor"
    End Function


    ' ==========================================
    ' CLIENTES
    ' ==========================================

    Public Shared Function PuedeVerClientes(rol As String) As Boolean
        Return EsAdministrador(rol) OrElse
               EsRecepcionista(rol) OrElse
               EsSupervisor(rol)
    End Function

    Public Shared Function PuedeGestionarClientes(rol As String) As Boolean
        Return EsAdministrador(rol) OrElse
               EsRecepcionista(rol)
    End Function


    ' ==========================================
    ' HABITACIONES
    ' ==========================================

    Public Shared Function PuedeVerHabitaciones(rol As String) As Boolean
        Return EsAdministrador(rol) OrElse
               EsRecepcionista(rol) OrElse
               EsSupervisor(rol)
    End Function

    Public Shared Function PuedeGestionarHabitaciones(rol As String) As Boolean
        Return EsAdministrador(rol) OrElse
               EsRecepcionista(rol)
    End Function


    ' ==========================================
    ' RESERVAS
    ' ==========================================

    Public Shared Function PuedeVerReservas(rol As String) As Boolean
        Return EsAdministrador(rol) OrElse
               EsRecepcionista(rol) OrElse
               EsSupervisor(rol)
    End Function

    Public Shared Function PuedeGestionarReservas(rol As String) As Boolean
        Return EsAdministrador(rol) OrElse
               EsRecepcionista(rol)
    End Function


    ' ==========================================
    ' CHECK-IN / CHECK-OUT
    ' ==========================================

    Public Shared Function PuedeRealizarCheckIn(rol As String) As Boolean
        Return EsAdministrador(rol) OrElse
               EsRecepcionista(rol)
    End Function

    Public Shared Function PuedeRealizarCheckOut(rol As String) As Boolean
        Return EsAdministrador(rol) OrElse
               EsRecepcionista(rol)
    End Function


    ' ==========================================
    ' PAGOS
    ' ==========================================

    Public Shared Function PuedeVerPagos(rol As String) As Boolean
        Return EsAdministrador(rol) OrElse
               EsRecepcionista(rol) OrElse
               EsSupervisor(rol)
    End Function

    Public Shared Function PuedeRegistrarPagos(rol As String) As Boolean
        Return EsAdministrador(rol) OrElse
               EsRecepcionista(rol)
    End Function


    ' ==========================================
    ' SERVICIOS
    ' ==========================================

    Public Shared Function PuedeVerServicios(rol As String) As Boolean
        Return EsAdministrador(rol) OrElse
               EsRecepcionista(rol) OrElse
               EsSupervisor(rol)
    End Function

    Public Shared Function PuedeGestionarServicios(rol As String) As Boolean
        Return EsAdministrador(rol) OrElse
               EsRecepcionista(rol)
    End Function


    ' ==========================================
    ' REPORTES
    ' ==========================================

    Public Shared Function PuedeVerReportes(rol As String) As Boolean
        Return EsAdministrador(rol) OrElse
               EsSupervisor(rol)
    End Function


    ' ==========================================
    ' USUARIOS
    ' ==========================================

    Public Shared Function PuedeGestionarUsuarios(rol As String) As Boolean
        Return EsAdministrador(rol)
    End Function

End Class