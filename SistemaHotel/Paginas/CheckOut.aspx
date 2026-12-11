<%@ Page Language="vb" AutoEventWireup="false"
    CodeBehind="CheckOut.aspx.vb"
    Inherits="SistemaHotel.CheckOut" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">

    <meta charset="utf-8" />

    <title>Check-out | HOTEL AUTUM</title>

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

        .boton {
            padding: 8px 16px;
            border: none;
            border-radius: 6px;
            cursor: pointer;
            font-size: 13px;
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

        .mensaje {
            display: block;
            margin-top: 18px;
            font-weight: 600;
            padding: 9px 14px;
            border-radius: 7px;
        }

    </style>

</head>

<body>

<form id="form1" runat="server">

<div class="contenedor">

    <div class="encabezado">

        <div>
            <h1>Check-out</h1>
            <p>
                Registro de salida de huéspedes actualmente hospedados.
            </p>
        </div>

        <a href="../Default.aspx"
           class="btn-volver">
            Volver al panel
        </a>

    </div>


    <div class="panel">

        <h2>Reservas pendientes de Check-out</h2>

        <div class="tabla-contenedor">

            <asp:GridView
                ID="gvCheckOut"
                runat="server"
                AutoGenerateColumns="False"
                CssClass="tabla"
                GridLines="None"
                DataKeyNames="id_reserva"
                OnRowCommand="gvCheckOut_RowCommand">
                <Columns>

                    <asp:BoundField
                        DataField="id_reserva"
                        HeaderText="Reserva" />

                    <asp:BoundField
                        DataField="nombre_cliente"
                        HeaderText="Cliente" />

                    <asp:BoundField
                        DataField="numero_habitacion"
                        HeaderText="Habitación" />

                    <asp:BoundField
                        DataField="tipo_habitacion"
                        HeaderText="Tipo" />

                    <asp:BoundField
                        DataField="fecha_entrada"
                        HeaderText="Entrada"
                        DataFormatString="{0:dd/MM/yyyy}" />

                    <asp:BoundField
                        DataField="fecha_salida"
                        HeaderText="Salida"
                        DataFormatString="{0:dd/MM/yyyy}" />

                    <asp:BoundField
                        DataField="fecha_hora_checkin"
                        HeaderText="Check-in"
                        DataFormatString="{0:dd/MM/yyyy HH:mm}" />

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

                    <asp:BoundField
                        DataField="estado_reserva"
                        HeaderText="Estado" />

                    <asp:TemplateField HeaderText="Acciones">

                        <ItemTemplate>

                            <asp:Button
                                ID="btnRealizarCheckOut"
                                runat="server"
                                Text="Realizar Check-out"
                                CssClass="boton btn-principal"
                                CommandName="RealizarCheckOut"
                                CommandArgument='<%# Eval("id_reserva") %>'
                                CausesValidation="false" />

                        </ItemTemplate>

                    </asp:TemplateField>

                </Columns>

            </asp:GridView>

        </div>

        <asp:Label
            ID="lblMensaje"
            runat="server"
            CssClass="mensaje">
        </asp:Label>

    </div>

</div>

</form>

</body>

</html>
