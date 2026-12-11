<%@ Page Language="vb" AutoEventWireup="false"
    CodeBehind="Reservas.aspx.vb"
    Inherits="SistemaHotel.Reservas" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">

    <meta charset="utf-8" />

    <title>Gestión de Reservas | HOTEL AUTUM</title>

    <style>
        /* ========== PALETA: VERDE OLIVO / DORADO / BLANCO ARENA ========== */
        :root {
            --olivo:        #4A5240;
            --olivo-claro:  #6B7A5A;
            --dorado:       #C9A84C;
            --dorado-hover: #B08C38;
            --arena:        #F5F0E8;
            --crema:        #EDE8DC;
            --texto:        #2D2D2D;
            --borde:        #D5CCBA;
            --sombra:       rgba(74,82,64,.10);
        }

        * {
            box-sizing: border-box;
        }

        body {
            margin: 0;
            font-family: 'Segoe UI', Arial, sans-serif;
            background: var(--arena);
            color: var(--texto);
        }

        .contenedor {
            width: 92%;
            max-width: 1250px;
            margin: 35px auto;
        }

        .encabezado {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 25px;
        }

        .encabezado h1 {
            margin: 0 0 5px 0;
            font-size: 28px;
            font-weight: 700;
            color: var(--olivo);
        }

        .encabezado p {
            margin: 0;
            color: var(--olivo-claro);
            font-size: 14px;
        }

        .btn-volver {
            display: inline-block;
            padding: 10px 18px;
            background: var(--olivo);
            color: white;
            text-decoration: none;
            border-radius: 7px;
            font-weight: 600;
            transition: background .2s;
        }

        .btn-volver:hover {
            background: var(--olivo-claro);
            text-decoration: none;
            color: white;
        }

        .panel {
            background: white;
            border: 1px solid var(--borde);
            border-radius: 10px;
            padding: 25px;
            margin-bottom: 25px;
            box-shadow: 0 3px 10px var(--sombra);
        }

        .panel h2 {
            margin-top: 0;
            margin-bottom: 20px;
            font-size: 18px;
            color: var(--olivo);
            font-weight: 700;
            padding-bottom: 12px;
            border-bottom: 2px solid var(--crema);
        }

        .form-grid {
            display: grid;
            grid-template-columns: repeat(2, 1fr);
            gap: 18px;
        }

        .grupo {
            display: flex;
            flex-direction: column;
        }

        .grupo label {
            font-weight: 600;
            margin-bottom: 7px;
            font-size: 13px;
            color: var(--olivo);
        }

        .entrada {
            width: 100%;
            padding: 10px 12px;
            border: 1.5px solid var(--borde);
            border-radius: 7px;
            font-size: 14px;
            background: white;
            color: var(--texto);
            transition: border-color .2s;
        }

        .entrada:focus {
            outline: none;
            border-color: var(--olivo-claro);
            box-shadow: 0 0 0 3px rgba(107,122,90,.15);
        }

        .campo-completo {
            grid-column: 1 / -1;
        }

        .acciones {
            display: flex;
            gap: 10px;
            margin-top: 22px;
            flex-wrap: wrap;
        }

        .boton {
            padding: 10px 20px;
            border: none;
            border-radius: 7px;
            cursor: pointer;
            font-size: 14px;
            font-weight: 700;
            transition: all .2s;
        }

        .btn-principal {
            background: var(--olivo);
            color: white;
        }

        .btn-principal:hover {
            background: var(--olivo-claro);
        }

        .btn-secundario {
            background: var(--crema);
            color: var(--texto);
            border: 1px solid var(--borde);
        }

        .btn-secundario:hover {
            background: var(--borde);
        }

        .mensaje {
            display: block;
            margin-top: 18px;
            font-weight: 600;
            padding: 9px 14px;
            border-radius: 7px;
        }

        .resumen {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 15px;
            margin-top: 20px;
        }

        .resumen-item {
            background: var(--crema);
            border: 1px solid var(--borde);
            border-radius: 8px;
            padding: 16px;
        }

        .resumen-titulo {
            color: var(--olivo-claro);
            font-size: 12px;
            font-weight: 600;
            text-transform: uppercase;
            letter-spacing: .5px;
            margin-bottom: 6px;
        }

        .resumen-valor {
            font-size: 22px;
            font-weight: 800;
            color: var(--olivo);
        }

        .tabla-contenedor {
            overflow-x: auto;
        }

        .tabla {
            width: 100%;
            border-collapse: collapse;
        }

        .tabla th {
            background: var(--olivo);
            color: white;
            padding: 11px 12px;
            text-align: left;
            font-size: 13px;
            font-weight: 600;
        }

        .tabla th:first-child {
            border-radius: 6px 0 0 0;
        }

        .tabla th:last-child {
            border-radius: 0 6px 0 0;
        }

        .tabla td {
            padding: 11px 12px;
            border-bottom: 1px solid var(--crema);
            font-size: 13px;
        }

        .tabla tr:hover td {
            background: var(--arena);
        }

        @media (max-width: 750px) {

            .form-grid,
            .resumen {
                grid-template-columns: 1fr;
            }

            .campo-completo {
                grid-column: auto;
            }

            .encabezado {
                flex-direction: column;
                align-items: flex-start;
                gap: 15px;
            }

        }

    </style>

</head>

<body>

<form id="form1" runat="server">

<div class="contenedor">

    <!-- ENCABEZADO -->

    <div class="encabezado">

        <div>

            <h1>Gestión de Reservas</h1>

            <p>
                Registro y administración de reservas del hotel.
            </p>

        </div>

        <a href="../Default.aspx"
           class="btn-volver">
            Volver al panel
        </a>

    </div>


    <!-- DATOS DE LA RESERVA -->

    <asp:Panel ID="pnlNuevaReserva"
               runat="server"
               CssClass="panel">

        <h2>Nueva reserva</h2>

        <div class="form-grid">


            <!-- CLIENTE -->

            <div class="grupo">

                <label>Cliente *</label>

                <asp:DropDownList
                    ID="ddlCliente"
                    runat="server"
                    CssClass="entrada">
                </asp:DropDownList>

            </div>


            <!-- ESTADO -->

            <div class="grupo">

                <label>Estado de la reserva *</label>

                <asp:DropDownList
                    ID="ddlEstadoReserva"
                    runat="server"
                    CssClass="entrada">
                </asp:DropDownList>

            </div>


            <!-- FECHA ENTRADA -->

            <div class="grupo">

                <label>Fecha de entrada *</label>

            <asp:TextBox
                ID="txtFechaEntrada"
                runat="server"
                TextMode="Date"
                CssClass="entrada"
                AutoPostBack="true">
            </asp:TextBox>

            </div>


            <!-- FECHA SALIDA -->

            <div class="grupo">

                <label>Fecha de salida *</label>

            <asp:TextBox
                ID="txtFechaSalida"
                runat="server"
                TextMode="Date"
                CssClass="entrada"
                AutoPostBack="true">
            </asp:TextBox>

            </div>


            <!-- HUÉSPEDES -->

            <div class="grupo">

                <label>Cantidad de huéspedes *</label>

                <asp:TextBox
                    ID="txtCantidadHuespedes"
                    runat="server"
                    TextMode="Number"
                    CssClass="entrada">
                </asp:TextBox>

            </div>


            <!-- HABITACIÓN -->

            <div class="grupo">

                <label>Habitación disponible *</label>

                <asp:DropDownList
                    ID="ddlHabitacion"
                    runat="server"
                    CssClass="entrada"
                    AutoPostBack="true"
                    OnSelectedIndexChanged="ddlHabitacion_SelectedIndexChanged">
                </asp:DropDownList>



            </div>


            <!-- TARIFA -->

            <div class="grupo">

                <label>Tarifa por noche</label>

            <asp:TextBox
                ID="txtTarifaNoche"
                runat="server"
                CssClass="entrada"
                ReadOnly="true">
            </asp:TextBox>

            </div>


            <!-- OBSERVACIONES -->

            <div class="grupo campo-completo">

                <label>Observaciones</label>

                <asp:TextBox
                    ID="txtObservaciones"
                    runat="server"
                    CssClass="entrada"
                    TextMode="MultiLine"
                    Rows="3">
                </asp:TextBox>

            </div>

        </div>


        <div class="grupo">
            <label>Descuento en B/. (máximo subtotal de hospedaje)</label>
            <asp:TextBox ID="txtDescuento" runat="server" CssClass="entrada" Text="0.00"
                AutoPostBack="true" OnTextChanged="txtDescuento_TextChanged" MaxLength="12" />
            <p>Se aplica un descuento fijo. El impuesto del 7% se calcula sobre el subtotal antes del descuento.</p>
        </div>
        <!-- RESUMEN -->

        <div class="resumen">

            <div class="resumen-item">

                <div class="resumen-titulo">
                    Noches
                </div>

                <div class="resumen-valor">

                    <asp:Label
                        ID="lblNoches"
                        runat="server"
                        Text="0">
                    </asp:Label>

                </div>

            </div>


            <div class="resumen-item">

                <div class="resumen-titulo">
                    Subtotal habitación
                </div>

                <div class="resumen-valor">

                    B/.
                    <asp:Label
                        ID="lblSubtotal"
                        runat="server"
                        Text="0.00">
                    </asp:Label>

                </div>

            </div>


            <div class="resumen-item">

                <div class="resumen-titulo">
                    Total estimado
                </div>

                <div class="resumen-valor">

                    B/.
                    <asp:Label
                        ID="lblTotal"
                        runat="server"
                        Text="0.00">
                    </asp:Label>

                </div>

            </div>

        </div>


        <div class="acciones">

            <asp:Button
                ID="btnRegistrarReserva"
                runat="server"
                Text="Registrar reserva"
                CssClass="boton btn-principal"
                OnClick="btnRegistrarReserva_Click" />

            <asp:Button
                ID="btnLimpiar"
                runat="server"
                Text="Limpiar"
                CssClass="boton btn-secundario"
                CausesValidation="false"
                OnClick="btnLimpiar_Click" />

        </div>


        <asp:Label
            ID="lblMensaje"
            runat="server"
            CssClass="mensaje">
        </asp:Label>

    </asp:Panel>


    <!-- RESERVAS REGISTRADAS -->

    <div class="panel">

        <h2>Reservas registradas</h2>

        <div class="tabla-contenedor">

            <asp:GridView
                ID="gvReservas"
                runat="server"
                AutoGenerateColumns="False"
                CssClass="tabla"
                GridLines="None"
                DataKeyNames="id_reserva"
                OnRowCommand="gvReservas_RowCommand">

                <Columns>

                    <asp:BoundField
                        DataField="id_reserva"
                        HeaderText="Reserva" />

                    <asp:BoundField
                        DataField="nombre_cliente"
                        HeaderText="Cliente" />

                    <asp:BoundField
                        DataField="fecha_entrada"
                        HeaderText="Entrada"
                        DataFormatString="{0:dd/MM/yyyy}" />

                    <asp:BoundField
                        DataField="fecha_salida"
                        HeaderText="Salida"
                        DataFormatString="{0:dd/MM/yyyy}" />

                    <asp:BoundField
                        DataField="cantidad_huespedes"
                        HeaderText="Huéspedes" />

                    <asp:BoundField
                        DataField="estado_reserva"
                        HeaderText="Estado" />

                    <asp:BoundField
                        DataField="total_reserva"
                        HeaderText="Total"
                        DataFormatString="B/. {0:N2}" />

                    <asp:BoundField
                        DataField="total_pagado"
                        HeaderText="Pagado"
                        DataFormatString="B/. {0:N2}" />

                    <asp:BoundField
                        DataField="saldo_pendiente"
                        HeaderText="Saldo"
                        DataFormatString="B/. {0:N2}" />

                    <asp:TemplateField HeaderText="Acciones">
                    <ItemTemplate>

                        <asp:Button
                            ID="btnConfirmar"
                            runat="server"
                            Text="Confirmar"
                            CssClass="boton btn-principal"
                            CommandName="ConfirmarReserva"
                            CommandArgument='<%# Eval("id_reserva") %>'
                            Visible='<%# Eval("id_estado_reserva").ToString() = "1" %>' />

                        <asp:Button ID="btnCancelar" runat="server" Text="Cancelar"
                            CssClass="boton btn-secundario" CommandName="CancelarReserva"
                            CommandArgument='<%# Eval("id_reserva") %>'
                            Visible='<%# Eval("id_estado_reserva").ToString() = "1" OrElse Eval("id_estado_reserva").ToString() = "2" %>'
                            OnClientClick="return confirm('¿Cancelar esta reserva? Solo se permite si no tiene pagos ni servicios.');" />
                    </ItemTemplate>
                </asp:TemplateField>

                </Columns>

            </asp:GridView>

        </div>

    </div>

</div>

    <script src="../Scripts/restricciones-campos.js"></script>
</form>

</body>
</html>
