Public Class SiteMaster
    Inherits MasterPage
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load

        If Session("IdUsuario") Is Nothing Then
            Return
        End If

        Dim rol As String = Convert.ToString(Session("Rol"))

        ' Módulos de consulta
        navClientes.Visible = Permisos.PuedeVerClientes(rol)
        navHabitaciones.Visible = Permisos.PuedeVerHabitaciones(rol)
        navReservas.Visible = Permisos.PuedeVerReservas(rol)
        navPagos.Visible = Permisos.PuedeVerPagos(rol)
        navServicios.Visible = Permisos.PuedeVerServicios(rol)

        ' Operaciones
        navCheckIn.Visible = Permisos.PuedeRealizarCheckIn(rol)
        navCheckOut.Visible = Permisos.PuedeRealizarCheckOut(rol)

        ' Administración y supervisión
        navReportes.Visible = Permisos.PuedeVerReportes(rol)
        navUsuarios.Visible = Permisos.PuedeGestionarUsuarios(rol)

    End Sub
End Class