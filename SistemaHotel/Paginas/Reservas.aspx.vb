Imports System.Data
Imports System.Web.UI.WebControls

Public Class Reservas
    Inherits System.Web.UI.Page

    Private ReadOnly reservaBL As New ReservaBL()
    Private ReadOnly habitacionBL As New HabitacionBL()
    Private ReadOnly estadoReservaBL As New EstadoReservaBL()
    Private ReadOnly clienteBL As New ClienteBL()


    Protected Sub Page_Load(
    ByVal sender As Object,
    ByVal e As EventArgs
) Handles Me.Load

        If Session("IdUsuario") Is Nothing Then
            Response.Redirect("~/Paginas/Login.aspx")
            Return
        End If

        Dim rol As String = Convert.ToString(Session("Rol"))

        If Not Permisos.PuedeVerReservas(rol) Then
            Response.Redirect("~/Default.aspx")
            Return
        End If

        If Not IsPostBack Then

            CargarReservas()

            If Permisos.PuedeGestionarReservas(rol) Then

                CargarClientes()
                CargarEstadosReserva()
                PrepararFormulario()
                BuscarDisponibilidad(Nothing, EventArgs.Empty)

            End If

        End If

        ConfigurarPermisos()

    End Sub

    Private Sub ConfigurarPermisos()

        Dim rol As String = Convert.ToString(Session("Rol"))
        Dim puedeGestionar As Boolean =
        Permisos.PuedeGestionarReservas(rol)

        ' Formulario de nueva reserva
        pnlNuevaReserva.Visible = puedeGestionar

        ' Última columna = Acciones
        gvReservas.Columns(
        gvReservas.Columns.Count - 1
    ).Visible = puedeGestionar

    End Sub


    Private Sub VerificarPermisoGestion()

        Dim rol As String = Convert.ToString(Session("Rol"))

        If Not Permisos.PuedeGestionarReservas(rol) Then

            Throw New UnauthorizedAccessException(
            "No tiene permisos para gestionar reservas."
        )

        End If

    End Sub


    ' ==========================================
    ' CARGAR CLIENTES
    ' ==========================================

    Private Sub CargarClientes()

        Dim tabla As DataTable =
            clienteBL.ListarClientes()

        ' Solo clientes activos
        Dim vista As New DataView(tabla)
        vista.RowFilter = "activo = True"

        ddlCliente.DataSource = vista

        ' Creamos una columna visual:
        ' Nombre + Apellido + Documento
        ddlCliente.DataTextField = "nombre_completo"
        ddlCliente.DataValueField = "id_cliente"

        ' Como ListarClientes no trae nombre_completo,
        ' creamos la columna antes de enlazar.
        If Not tabla.Columns.Contains("nombre_completo") Then

            tabla.Columns.Add(
                "nombre_completo",
                GetType(String)
            )

            For Each fila As DataRow In tabla.Rows

                fila("nombre_completo") =
                    fila("nombre").ToString() &
                    " " &
                    fila("apellido").ToString() &
                    " - " &
                    fila("documento_identidad").ToString()

            Next

        End If

        ' Recreamos la vista después de agregar la columna
        vista = New DataView(tabla)
        vista.RowFilter = "activo = True"

        ddlCliente.DataSource = vista
        ddlCliente.DataTextField = "nombre_completo"
        ddlCliente.DataValueField = "id_cliente"

        ddlCliente.DataBind()

        ddlCliente.Items.Insert(
            0,
            New ListItem(
                "-- Seleccione un cliente --",
                "0"
            )
        )

    End Sub


    ' ==========================================
    ' CARGAR ESTADOS DE RESERVA
    ' ==========================================

    Private Sub CargarEstadosReserva()

        Dim tabla As DataTable =
            estadoReservaBL.ListarEstadosReserva()

        Dim iniciales As New DataView(tabla)
        iniciales.RowFilter = "id_estado_reserva IN (1, 2)"
        ddlEstadoReserva.DataSource = iniciales
        ddlEstadoReserva.DataTextField = "nombre_estado"
        ddlEstadoReserva.DataValueField = "id_estado_reserva"

        ddlEstadoReserva.DataBind()

        ddlEstadoReserva.Items.Insert(
            0,
            New ListItem(
                "-- Seleccione un estado --",
                "0"
            )
        )

    End Sub


    ' ==========================================
    ' PREPARAR FORMULARIO
    ' ==========================================

    Private Sub PrepararFormulario()

        txtFechaEntrada.Text =
            DateTime.Today.ToString("yyyy-MM-dd")

        txtFechaSalida.Text =
            DateTime.Today.AddDays(1).ToString("yyyy-MM-dd")

        txtCantidadHuespedes.Text = "1"
        txtDescuento.Text = "0.00"

        ddlHabitacion.Items.Clear()

        ddlHabitacion.Items.Add(
            New ListItem(
                "-- Primero busque disponibilidad --",
                "0"
            )
        )

        txtTarifaNoche.Text = ""

        lblNoches.Text = "0"
        lblSubtotal.Text = "0.00"
        lblTotal.Text = "0.00"

        txtObservaciones.Text = ""

        lblMensaje.Text = ""

    End Sub


    ' ==========================================
    ' BUSCAR HABITACIONES DISPONIBLES
    ' ==========================================

    Protected Sub BuscarDisponibilidad(
            sender As Object,
            e As EventArgs
        ) Handles txtFechaEntrada.TextChanged,
                  txtFechaSalida.TextChanged

        Try

            lblMensaje.Text = ""

            Dim fechaEntrada As DateTime
            Dim fechaSalida As DateTime

            If Not DateTime.TryParse(
                txtFechaEntrada.Text,
                fechaEntrada
            ) Then

                MostrarError(
                    "Debe ingresar una fecha de entrada válida."
                )

                Return

            End If


            If Not DateTime.TryParse(
                txtFechaSalida.Text,
                fechaSalida
            ) Then

                MostrarError(
                    "Debe ingresar una fecha de salida válida."
                )

                Return

            End If


            If fechaSalida.Date <= fechaEntrada.Date Then

                MostrarError(
                    "La fecha de salida debe ser posterior a la fecha de entrada."
                )

                Return

            End If


            Dim tabla As DataTable =
                habitacionBL.ListarHabitacionesDisponibles(
                    fechaEntrada,
                    fechaSalida
                )


            ddlHabitacion.Items.Clear()


            If tabla.Rows.Count = 0 Then

                ddlHabitacion.Items.Add(
                    New ListItem(
                        "-- No hay habitaciones disponibles --",
                        "0"
                    )
                )

                MostrarError(
                    "No existen habitaciones disponibles para las fechas seleccionadas."
                )

                LimpiarResumen()

                Return

            End If


            ' Crear texto descriptivo para el ComboBox
            tabla.Columns.Add(
                "descripcion_lista",
                GetType(String)
            )

            For Each fila As DataRow In tabla.Rows

                fila("descripcion_lista") =
                    "Hab. " &
                    fila("numero_habitacion").ToString() &
                    " - " &
                    fila("tipo_habitacion").ToString() &
                    " - B/." &
                    Convert.ToDecimal(
                        fila("precio_noche")
                    ).ToString("N2")

            Next


            ddlHabitacion.DataSource = tabla

            ddlHabitacion.DataTextField =
                "descripcion_lista"

            ddlHabitacion.DataValueField =
                "id_habitacion"

            ddlHabitacion.DataBind()


            ddlHabitacion.Items.Insert(
                0,
                New ListItem(
                    "-- Seleccione una habitación --",
                    "0"
                )
            )


            ' Guardamos la tabla temporalmente
            ' para recuperar después la tarifa.
            ViewState("HabitacionesDisponibles") = tabla

            CalcularResumen()

        Catch ex As Exception

            MostrarError(ex.Message)

        End Try

    End Sub


    ' ==========================================
    ' SELECCIONAR HABITACIÓN
    ' ==========================================

    Protected Sub ddlHabitacion_SelectedIndexChanged(
        sender As Object,
        e As EventArgs
    )

        Try

            If ddlHabitacion.SelectedValue = "0" Then

                txtTarifaNoche.Text = ""
                LimpiarResumen()

                Return

            End If


            Dim tabla As DataTable =
                TryCast(
                    ViewState("HabitacionesDisponibles"),
                    DataTable
                )


            If tabla Is Nothing Then
                Return
            End If


            Dim filas() As DataRow =
                tabla.Select(
                    "id_habitacion = " &
                    ddlHabitacion.SelectedValue
                )


            If filas.Length > 0 Then

                Dim tarifa As Decimal =
                    Convert.ToDecimal(
                        filas(0)("precio_noche")
                    )

                txtTarifaNoche.Text =
                    tarifa.ToString("0.00")

                CalcularResumen()

            End If

        Catch ex As Exception

            MostrarError(ex.Message)

        End Try

    End Sub

    ' ==========================================
    ' CONFIRMAR RESERVA
    ' ==========================================

    Protected Sub gvReservas_RowCommand(
    sender As Object,
    e As GridViewCommandEventArgs
)

        If e.CommandName = "CancelarReserva" Then
            Try
                VerificarPermisoGestion()
                reservaBL.CancelarReserva(Convert.ToInt32(e.CommandArgument), Convert.ToInt32(Session("IdUsuario")))
                CargarReservas()
                MostrarExito("Reserva cancelada correctamente.")
            Catch ex As Exception
                MostrarError(ex.Message)
            End Try
            Return
        End If
        If e.CommandName <> "ConfirmarReserva" Then
            Return
        End If

        Try

            VerificarPermisoGestion()

            Dim idReserva As Integer =
            Convert.ToInt32(e.CommandArgument)

            ' resto del código actual...

            If reservaBL.ConfirmarReserva(idReserva) Then

                CargarReservas()

                MostrarExito(
                "Reserva #" &
                idReserva.ToString() &
                " confirmada correctamente."
            )

            Else

                MostrarError(
                "No se pudo confirmar la reserva. " &
                "Verifique que todavía se encuentre pendiente."
            )

            End If

        Catch ex As Exception

            MostrarError(
            "No se pudo confirmar la reserva: " &
            ex.Message
        )

        End Try

    End Sub


    ' ==========================================
    ' CALCULAR RESUMEN
    ' ==========================================

    Private Sub CalcularResumen()

        Dim fechaEntrada As DateTime
        Dim fechaSalida As DateTime
        Dim tarifa As Decimal


        If Not DateTime.TryParse(
            txtFechaEntrada.Text,
            fechaEntrada
        ) Then

            LimpiarResumen()
            Return

        End If


        If Not DateTime.TryParse(
            txtFechaSalida.Text,
            fechaSalida
        ) Then

            LimpiarResumen()
            Return

        End If


        If fechaSalida.Date <= fechaEntrada.Date Then

            LimpiarResumen()
            Return

        End If


        Dim noches As Integer =
            CInt(
                (fechaSalida.Date -
                 fechaEntrada.Date).TotalDays
            )


        lblNoches.Text =
            noches.ToString()


        If Decimal.TryParse(
            txtTarifaNoche.Text,
            tarifa
        ) Then

            Dim subtotal As Decimal =
                tarifa * noches

            ' La BD utiliza impuesto del 7 %
            Dim impuestos As Decimal =
                subtotal * 0.07D

            Dim descuento As Decimal
            If Not Decimal.TryParse(txtDescuento.Text, descuento) OrElse descuento < 0 OrElse descuento > subtotal Then
                lblTotal.Text = "—"
                MostrarError("El descuento debe estar entre cero y el subtotal de hospedaje.")
                Return
            End If
            Dim total As Decimal = subtotal + Math.Round(impuestos, 2, MidpointRounding.AwayFromZero) - descuento


            lblSubtotal.Text =
                subtotal.ToString("N2")

            lblTotal.Text =
                total.ToString("N2")

        Else

            lblSubtotal.Text = "0.00"
            lblTotal.Text = "0.00"

        End If

    End Sub


    ' ==========================================
    ' REGISTRAR RESERVA
    ' ==========================================

    Protected Sub btnRegistrarReserva_Click(
        sender As Object,
        e As EventArgs
    )

        Try
            VerificarPermisoGestion()

            lblMensaje.Text = ""


            Dim fechaEntrada As DateTime
            Dim fechaSalida As DateTime
            Dim cantidadHuespedes As Integer
            Dim tarifa As Decimal


            If Not DateTime.TryParse(
                txtFechaEntrada.Text,
                fechaEntrada
            ) Then

                MostrarError(
                    "Debe ingresar una fecha de entrada válida."
                )

                Return

            End If


            If Not DateTime.TryParse(
                txtFechaSalida.Text,
                fechaSalida
            ) Then

                MostrarError(
                    "Debe ingresar una fecha de salida válida."
                )

                Return

            End If


            If Not Integer.TryParse(
                txtCantidadHuespedes.Text,
                cantidadHuespedes
            ) Then

                MostrarError(
                    "La cantidad de huéspedes debe ser un número válido."
                )

                Return

            End If


            If Not Decimal.TryParse(
                txtTarifaNoche.Text,
                tarifa
            ) Then

                MostrarError(
                    "Debe seleccionar una habitación disponible."
                )

                Return

            End If


            Dim descuento As Decimal
            If Not Decimal.TryParse(txtDescuento.Text, descuento) Then
                Throw New Exception("Debe ingresar un descuento numérico válido.")
            End If
            Dim reserva As New Reserva()
            reserva.Descuento = descuento

            reserva.IdCliente =
            Convert.ToInt32(ddlCliente.SelectedValue)

            reserva.FechaEntrada =
            fechaEntrada

            reserva.FechaSalida =
            fechaSalida

            reserva.CantidadHuespedes =
            cantidadHuespedes

            reserva.IdEstadoReserva =
            Convert.ToInt32(ddlEstadoReserva.SelectedValue)

            reserva.Observaciones =
            txtObservaciones.Text.Trim()

            reserva.IdUsuarioRegistro =
            Convert.ToInt32(Session("IdUsuario"))


            Dim detalle As New DetalleReserva()

            detalle.IdHabitacion =
            Convert.ToInt32(ddlHabitacion.SelectedValue)

            detalle.TarifaNoche =
            tarifa


            Dim idReserva As Integer =
                        reservaBL.Registrar(
                            reserva,
                            detalle
                        )

            CargarReservas()

            ' Limpiamos después de registrar,
            ' pero conservamos el mensaje.
            LimpiarFormularioDespuesDeRegistrar()


            MostrarExito(
                        "Reserva #" &
                        idReserva.ToString() &
                        " registrada correctamente."
                    )


        Catch ex As Exception

            MostrarError(ex.Message)

        End Try

    End Sub


    ' ==========================================
    ' LISTAR RESERVAS
    ' ==========================================

    Private Sub CargarReservas()

        gvReservas.DataSource =
            reservaBL.ListarReservas()

        gvReservas.DataBind()

    End Sub


    ' ==========================================
    ' LIMPIAR
    ' ==========================================

    Protected Sub btnLimpiar_Click(
        sender As Object,
        e As EventArgs
    )

        PrepararFormulario()

        ddlCliente.SelectedIndex = 0
        ddlEstadoReserva.SelectedIndex = 0

        ViewState("HabitacionesDisponibles") = Nothing

    End Sub


    Private Sub LimpiarFormularioDespuesDeRegistrar()

        ddlCliente.SelectedIndex = 0
        ddlEstadoReserva.SelectedIndex = 0

        txtFechaEntrada.Text =
            DateTime.Today.ToString("yyyy-MM-dd")

        txtFechaSalida.Text =
            DateTime.Today.AddDays(1).ToString("yyyy-MM-dd")

        txtCantidadHuespedes.Text = "1"
        txtDescuento.Text = "0.00"
        txtObservaciones.Text = ""

        txtTarifaNoche.Text = ""

        LimpiarResumen()

        ViewState("HabitacionesDisponibles") = Nothing

        BuscarDisponibilidad(Nothing, EventArgs.Empty)

    End Sub


    Private Sub LimpiarResumen()

        lblNoches.Text = "0"
        lblSubtotal.Text = "0.00"
        lblTotal.Text = "0.00"

    End Sub


    ' ==========================================
    ' MENSAJES
    ' ==========================================

    Private Sub MostrarError(mensaje As String)

        lblMensaje.Text = mensaje
        lblMensaje.ForeColor =
            System.Drawing.Color.Red

    End Sub


    Private Sub MostrarExito(mensaje As String)

        lblMensaje.Text = mensaje
        lblMensaje.ForeColor =
            System.Drawing.Color.Green

    End Sub

    Protected Sub txtDescuento_TextChanged(sender As Object, e As EventArgs)
        CalcularResumen()
    End Sub
End Class