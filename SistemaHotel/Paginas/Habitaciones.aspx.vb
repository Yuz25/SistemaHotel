Imports System.Web
Imports System.Web.UI.WebControls

Public Class Habitaciones
    Inherits System.Web.UI.Page

    Private ReadOnly habitacionBL As New HabitacionBL()
    Private ReadOnly tipoHabitacionBL As New TipoHabitacionBL()
    Private ReadOnly estadoHabitacionBL As New EstadoHabitacionBL()


    Protected Sub Page_Load(ByVal sender As Object,
                        ByVal e As EventArgs) Handles Me.Load

        If Session("IdUsuario") Is Nothing Then
            Response.Redirect("~/Paginas/Login.aspx")
            Return
        End If

        Dim rol As String = Convert.ToString(Session("Rol"))

        If Not Permisos.PuedeVerHabitaciones(rol) Then
            Response.Redirect("~/Default.aspx")
            Return
        End If

        If Not IsPostBack Then

            CargarTiposHabitacion()
            CargarEstadosHabitacion()
            CargarHabitaciones()
            PrepararNuevoRegistro()

            If Not Permisos.PuedeGestionarHabitaciones(rol) Then
                AplicarModoConsulta()
            End If

        End If

        ConfigurarPermisosGrid()

    End Sub

    Private Sub AplicarModoConsulta()

        txtNumeroHabitacion.Enabled = False
        ddlTipoHabitacion.Enabled = False
        txtCapacidad.Enabled = False
        txtPrecioNoche.Enabled = False
        ddlEstadoHabitacion.Enabled = False
        txtDescripcion.Enabled = False

        btnGuardar.Visible = False
        btnActualizar.Visible = False
        btnLimpiar.Visible = False

    End Sub


    Private Sub ConfigurarPermisosGrid()

        Dim rol As String = Convert.ToString(Session("Rol"))
        Dim puedeGestionar As Boolean =
        Permisos.PuedeGestionarHabitaciones(rol)

        ' Última columna = Acciones
        gvHabitaciones.Columns(
        gvHabitaciones.Columns.Count - 1
    ).Visible = puedeGestionar

        btnMostrarInactivas.Visible = puedeGestionar

    End Sub


    Private Sub VerificarPermisoGestion()

        Dim rol As String = Convert.ToString(Session("Rol"))

        If Not Permisos.PuedeGestionarHabitaciones(rol) Then

            Throw New UnauthorizedAccessException(
            "No tiene permisos para modificar habitaciones."
        )

        End If

    End Sub


    ' ==========================================
    ' CARGAR TIPOS DE HABITACIÓN
    ' ==========================================

    Private Sub CargarTiposHabitacion()

        ddlTipoHabitacion.DataSource =
            tipoHabitacionBL.ListarTiposHabitacion()

        ddlTipoHabitacion.DataTextField = "nombre_tipo"
        ddlTipoHabitacion.DataValueField = "id_tipo_habitacion"
        ddlTipoHabitacion.DataBind()

        ddlTipoHabitacion.Items.Insert(
            0,
            New ListItem("-- Seleccione un tipo --", "0")
        )

    End Sub


    ' ==========================================
    ' CARGAR ESTADOS
    ' ==========================================

    Private Sub CargarEstadosHabitacion()

        ddlEstadoHabitacion.DataSource =
            estadoHabitacionBL.ListarEstadosHabitacion()

        ddlEstadoHabitacion.DataTextField = "nombre_estado"
        ddlEstadoHabitacion.DataValueField = "id_estado_habitacion"
        ddlEstadoHabitacion.DataBind()

        ddlEstadoHabitacion.Items.Insert(
            0,
            New ListItem("-- Seleccione un estado --", "0")
        )

    End Sub


    ' ==========================================
    ' CARGAR HABITACIONES
    ' ==========================================

    Private Sub CargarHabitaciones()

        gvHabitaciones.DataSource =
            habitacionBL.ListarHabitaciones()

        gvHabitaciones.DataBind()

    End Sub


    ' ==========================================
    ' GUARDAR HABITACIÓN
    ' ==========================================

    Protected Sub btnGuardar_Click(sender As Object,
                               e As EventArgs)

        Try

            VerificarPermisoGestion()

            ' ==========================================
            ' VALIDAR CAMPOS OBLIGATORIOS
            ' ==========================================

            If String.IsNullOrWhiteSpace(
            txtNumeroHabitacion.Text
        ) Then
                Throw New Exception(
                "Debe ingresar el número de habitación."
            )
            End If

            If ddlTipoHabitacion.SelectedValue = "0" Then
                Throw New Exception(
                "Debe seleccionar un tipo de habitación."
            )
            End If

            If String.IsNullOrWhiteSpace(
            txtCapacidad.Text
        ) Then
                Throw New Exception(
                "Debe ingresar la capacidad de la habitación."
            )
            End If

            If String.IsNullOrWhiteSpace(
            txtPrecioNoche.Text
        ) Then
                Throw New Exception(
                "Debe ingresar el precio por noche."
            )
            End If

            If ddlEstadoHabitacion.SelectedValue = "0" Then
                Throw New Exception(
                "Debe seleccionar un estado para la habitación."
            )
            End If


            ' ==========================================
            ' VALIDAR FORMATOS NUMÉRICOS
            ' ==========================================

            Dim capacidad As Integer

            If Not Integer.TryParse(
            txtCapacidad.Text.Trim(),
            capacidad
        ) Then
                Throw New Exception(
                "La capacidad debe ser un número entero válido."
            )
            End If

            If capacidad <= 0 Then
                Throw New Exception(
                "La capacidad debe ser mayor que cero."
            )
            End If


            Dim precio As Decimal

            If Not Decimal.TryParse(
            txtPrecioNoche.Text.Trim(),
            precio
        ) Then
                Throw New Exception(
                "El precio por noche debe ser un número válido."
            )
            End If

            If precio <= 0 Then
                Throw New Exception(
                "El precio por noche debe ser mayor que cero."
            )
            End If


            ' ==========================================
            ' CREAR HABITACIÓN
            ' ==========================================

            Dim habitacion As New Habitacion() With {
            .NumeroHabitacion =
                txtNumeroHabitacion.Text.Trim(),
            .IdTipoHabitacion =
                Convert.ToInt32(
                    ddlTipoHabitacion.SelectedValue
                ),
            .Capacidad = capacidad,
            .PrecioNoche = precio,
            .IdEstadoHabitacion =
                Convert.ToInt32(
                    ddlEstadoHabitacion.SelectedValue
                ),
            .Descripcion =
                txtDescripcion.Text.Trim()
        }


            ' ==========================================
            ' REGISTRAR
            ' ==========================================

            If habitacionBL.Registrar(habitacion) Then

                MostrarMensaje(
                "Habitación registrada correctamente.",
                True
            )

                LimpiarFormulario()
                CargarHabitaciones()

            Else

                MostrarMensaje(
                "No se pudo registrar la habitación.",
                False
            )

            End If

        Catch ex As Exception

            MostrarMensaje(ex.Message, False)

        End Try

    End Sub


    ' ==========================================
    ' ACTUALIZAR HABITACIÓN
    ' ==========================================

    Protected Sub btnActualizar_Click(sender As Object,
                                      e As EventArgs)

        Try

            VerificarPermisoGestion()

            If String.IsNullOrWhiteSpace(
                hfIdHabitacion.Value
            ) Then
                Throw New Exception(
                    "Debe seleccionar una habitación antes de actualizar."
                )
            End If


            Dim capacidad As Integer
            Dim precio As Decimal

            If Not Integer.TryParse(
                txtCapacidad.Text.Trim(),
                capacidad
            ) Then
                Throw New Exception(
                    "La capacidad debe ser un número válido."
                )
            End If

            If Not Decimal.TryParse(
                txtPrecioNoche.Text.Trim(),
                precio
            ) Then
                Throw New Exception(
                    "El precio por noche debe ser válido."
                )
            End If


            Dim habitacion As New Habitacion() With {
                .IdHabitacion =
                    Convert.ToInt32(
                        hfIdHabitacion.Value
                    ),
                .NumeroHabitacion =
                    txtNumeroHabitacion.Text.Trim(),
                .IdTipoHabitacion =
                    Convert.ToInt32(
                        ddlTipoHabitacion.SelectedValue
                    ),
                .Capacidad = capacidad,
                .PrecioNoche = precio,
                .IdEstadoHabitacion =
                    Convert.ToInt32(
                        ddlEstadoHabitacion.SelectedValue
                    ),
                .Descripcion =
                    txtDescripcion.Text.Trim()
            }


            If habitacionBL.Actualizar(habitacion) Then

                MostrarMensaje(
                    "Habitación actualizada correctamente.",
                    True
                )

                LimpiarFormulario()
                CargarHabitaciones()

            Else

                MostrarMensaje(
                    "No se pudo actualizar la habitación.",
                    False
                )

            End If

        Catch ex As Exception

            MostrarMensaje(ex.Message, False)

        End Try

    End Sub


    ' ==========================================
    ' BUSCAR
    ' ==========================================

    Protected Sub btnBuscar_Click(sender As Object,
                                  e As EventArgs)

        Try

            gvHabitaciones.DataSource =
                habitacionBL.BuscarHabitaciones(
                    txtBuscar.Text
                )

            gvHabitaciones.DataBind()

        Catch ex As Exception

            MostrarMensaje(ex.Message, False)

        End Try

    End Sub


    ' ==========================================
    ' MOSTRAR TODAS
    ' ==========================================

    Protected Sub btnMostrarTodos_Click(
        sender As Object,
        e As EventArgs
    )

        txtBuscar.Text = ""
        CargarHabitaciones()

    End Sub


    ' ==========================================
    ' LIMPIAR
    ' ==========================================

    Protected Sub btnLimpiar_Click(sender As Object,
                                   e As EventArgs)

        LimpiarFormulario()
        lblMensaje.Text = ""

    End Sub


    ' ==========================================
    ' ACCIONES DEL GRIDVIEW
    ' ==========================================

    Protected Sub gvHabitaciones_RowCommand(
    sender As Object,
    e As GridViewCommandEventArgs
)

        Try

            VerificarPermisoGestion()

            ' ------------------------------------------
            ' SELECCIONAR HABITACIÓN
            ' ------------------------------------------

            If e.CommandName =
                "SeleccionarHabitacion" Then

                Dim indice As Integer =
                    Convert.ToInt32(
                        e.CommandArgument
                    )

                Dim fila As GridViewRow =
                    gvHabitaciones.Rows(indice)

                Dim idHabitacion As Integer =
                    Convert.ToInt32(
                        gvHabitaciones.DataKeys(indice).Value
                    )

                hfIdHabitacion.Value =
                    idHabitacion.ToString()


                ' Obtener todos los datos de la habitación
                Dim tabla =
                    habitacionBL.ListarHabitaciones()

                Dim filas() As Data.DataRow =
                    tabla.Select(
                        "id_habitacion = " &
                        idHabitacion
                    )

                If filas.Length = 0 Then
                    Throw New Exception(
                        "No se encontraron los datos de la habitación."
                    )
                End If

                Dim registro As Data.DataRow =
                    filas(0)


                txtNumeroHabitacion.Text =
                    registro(
                        "numero_habitacion"
                    ).ToString()

                txtCapacidad.Text =
                    registro(
                        "capacidad"
                    ).ToString()

                txtPrecioNoche.Text =
                    registro(
                        "precio_noche"
                    ).ToString()

                txtDescripcion.Text =
                    LimpiarValor(
                        registro("descripcion")
                    )


                Dim idTipo As String =
                    registro(
                        "id_tipo_habitacion"
                    ).ToString()

                If ddlTipoHabitacion.Items.FindByValue(
                    idTipo
                ) IsNot Nothing Then

                    ddlTipoHabitacion.SelectedValue =
                        idTipo

                End If


                Dim idEstado As String =
                    registro(
                        "id_estado_habitacion"
                    ).ToString()

                If ddlEstadoHabitacion.Items.FindByValue(
                    idEstado
                ) IsNot Nothing Then

                    ddlEstadoHabitacion.SelectedValue =
                        idEstado

                End If


                btnGuardar.Enabled = False
                btnActualizar.Enabled = True

                MostrarMensaje(
                    "Habitación seleccionada. Puede modificar sus datos.",
                    True
                )

            End If


            ' ------------------------------------------
            ' DESACTIVAR HABITACIÓN
            ' ------------------------------------------

            If e.CommandName =
                "DesactivarHabitacion" Then

                Dim idHabitacion As Integer =
                    Convert.ToInt32(
                        e.CommandArgument
                    )

                If habitacionBL.Desactivar(
                    idHabitacion
                ) Then

                    MostrarMensaje(
                        "Habitación desactivada correctamente.",
                        True
                    )

                    LimpiarFormulario()
                    CargarHabitaciones()

                Else

                    MostrarMensaje(
                        "No se pudo desactivar la habitación.",
                        False
                    )

                End If

            End If

        Catch ex As Exception

            MostrarMensaje(ex.Message, False)

        End Try

        If e.CommandName = "ReactivarHabitacion" Then

            Dim idHabitacion As Integer =
                Convert.ToInt32(e.CommandArgument)

            If habitacionBL.Reactivar(idHabitacion) Then

                lblMensaje.Text =
                    "Habitación reactivada correctamente."

                lblMensaje.ForeColor =
                    System.Drawing.Color.Green

                LimpiarFormulario()

                ' Permanecer mostrando las inactivas
                gvHabitaciones.DataSource =
                    habitacionBL.ListarHabitacionesInactivas()

                gvHabitaciones.DataBind()

            Else

                lblMensaje.Text =
                    "No se pudo reactivar la habitación."

                lblMensaje.ForeColor =
                    System.Drawing.Color.Red

            End If

        End If

    End Sub


    ' ==========================================
    ' LIMPIAR FORMULARIO
    ' ==========================================

    Private Sub LimpiarFormulario()

        hfIdHabitacion.Value = ""

        txtNumeroHabitacion.Text = ""
        txtCapacidad.Text = ""
        txtPrecioNoche.Text = ""
        txtDescripcion.Text = ""

        If ddlTipoHabitacion.Items.Count > 0 Then
            ddlTipoHabitacion.SelectedIndex = 0
        End If

        If ddlEstadoHabitacion.Items.Count > 0 Then
            ddlEstadoHabitacion.SelectedIndex = 0
        End If

        PrepararNuevoRegistro()

    End Sub


    ' ==========================================
    ' MODO NUEVO REGISTRO
    ' ==========================================

    Private Sub PrepararNuevoRegistro()

        btnGuardar.Enabled = True
        btnActualizar.Enabled = False

    End Sub


    ' ==========================================
    ' MENSAJES
    ' ==========================================

    Private Sub MostrarMensaje(
        mensaje As String,
        correcto As Boolean
    )

        lblMensaje.Text = mensaje

        If correcto Then

            lblMensaje.ForeColor =
                System.Drawing.Color.Green

        Else

            lblMensaje.ForeColor =
                System.Drawing.Color.Red

        End If

    End Sub


    ' ==========================================
    ' LIMPIAR VALORES
    ' ==========================================

    Private Function LimpiarValor(
        valor As Object
    ) As String

        If valor Is Nothing OrElse
           Convert.IsDBNull(valor) Then

            Return ""

        End If

        Return valor.ToString()

    End Function

    Protected Sub btnMostrarInactivas_Click(
    sender As Object,
    e As EventArgs
) Handles btnMostrarInactivas.Click

        Try

            Dim mostrandoInactivas As Boolean = False

            If ViewState("MostrandoInactivas") IsNot Nothing Then
                mostrandoInactivas =
                    Convert.ToBoolean(ViewState("MostrandoInactivas"))
            End If

            If Not mostrandoInactivas Then

                ' Mostrar habitaciones INACTIVAS
                gvHabitaciones.DataSource =
                    habitacionBL.ListarHabitacionesInactivas()

                gvHabitaciones.DataBind()

                ViewState("MostrandoInactivas") = True
                btnMostrarInactivas.Text = "Mostrar activas"

            Else

                ' Volver a mostrar habitaciones ACTIVAS
                gvHabitaciones.DataSource =
                    habitacionBL.ListarHabitaciones()

                gvHabitaciones.DataBind()

                ViewState("MostrandoInactivas") = False
                btnMostrarInactivas.Text = "Mostrar inactivas"

            End If

            lblMensaje.Text = ""

        Catch ex As Exception

            lblMensaje.Text = ex.Message
            lblMensaje.ForeColor = System.Drawing.Color.Red

        End Try

    End Sub

End Class