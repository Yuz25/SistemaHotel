<%@ Page Language="vb" AutoEventWireup="false"
    CodeBehind="Comprobante.aspx.vb"
    Inherits="SistemaHotel.Comprobante" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Comprobante de Check-out | HOTEL AUTUM</title>

    <style>
        :root {
            --olivo: #4A5240;
            --olivo-claro: #6B7A5A;
            --dorado: #C9A84C;
            --arena: #F5F0E8;
            --crema: #EDE8DC;
            --texto: #2D2D2D;
            --borde: #D5CCBA;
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
            max-width: 850px;
            margin: 35px auto;
        }

        .comprobante {
            background: white;
            border: 1px solid var(--borde);
            border-radius: 10px;
            padding: 35px;
            box-shadow: 0 3px 12px rgba(74,82,64,.12);
        }

        .encabezado {
            text-align: center;
            border-bottom: 2px solid var(--dorado);
            padding-bottom: 20px;
            margin-bottom: 25px;
        }

        .encabezado h1 {
            margin: 0;
            color: var(--olivo);
            font-size: 27px;
        }

        .encabezado h2 {
            margin: 8px 0 0;
            font-size: 16px;
            font-weight: 500;
            color: var(--olivo-claro);
        }

        .numero {
            margin-top: 10px;
            font-size: 13px;
            color: #777;
        }

        .seccion {
            margin-bottom: 25px;
        }

        .seccion h3 {
            color: var(--olivo);
            font-size: 15px;
            margin: 0 0 12px;
            padding-bottom: 7px;
            border-bottom: 1px solid var(--crema);
        }

        .datos-grid {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 12px 25px;
        }

        .dato {
            font-size: 14px;
        }

        .dato strong {
            color: var(--olivo);
        }

        .tabla {
            width: 100%;
            border-collapse: collapse;
            font-size: 14px;
        }

        .tabla th {
            background: var(--olivo);
            color: white;
            padding: 10px;
            text-align: left;
        }

        .tabla td {
            padding: 10px;
            border-bottom: 1px solid var(--crema);
        }

        .derecha {
            text-align: right !important;
        }

        .totales {
            margin-left: auto;
            width: 330px;
            margin-top: 20px;
        }

        .fila-total {
            display: flex;
            justify-content: space-between;
            padding: 7px 0;
            font-size: 14px;
        }

        .total-final {
            margin-top: 6px;
            padding-top: 12px;
            border-top: 2px solid var(--dorado);
            font-size: 18px;
            font-weight: 700;
            color: var(--olivo);
        }

        .saldo {
            font-weight: 700;
        }

        .acciones {
            display: flex;
            justify-content: center;
            gap: 12px;
            margin-top: 25px;
        }

        .boton {
            border: none;
            border-radius: 7px;
            padding: 11px 22px;
            font-weight: 600;
            cursor: pointer;
            text-decoration: none;
            font-size: 14px;
        }

        .btn-imprimir {
            background: var(--olivo);
            color: white;
        }

        .btn-volver {
            background: var(--dorado);
            color: #222;
        }

        .mensaje {
            display: block;
            padding: 10px;
            margin-bottom: 20px;
            border-radius: 6px;
            text-align: center;
            font-weight: 600;
        }

        @media print {
            body {
                background: white;
            }

            .contenedor {
                width: 100%;
                max-width: none;
                margin: 0;
            }

            .comprobante {
                border: none;
                box-shadow: none;
            }

            .acciones {
                display: none;
            }
        }

        @media (max-width: 650px) {
            .datos-grid {
                grid-template-columns: 1fr;
            }

            .totales {
                width: 100%;
            }
        }
    </style>
</head>

<body>
<form id="form1" runat="server">

    <div class="contenedor">

        <asp:Label ID="lblMensaje" runat="server"
            CssClass="mensaje"
            Visible="false">
        </asp:Label>

        <div class="comprobante">

            <div class="encabezado">
                <h1>HOTEL AUTUM</h1>
                <h2>Comprobante de Check-out</h2>

                <div class="numero">
                    Reserva #
                    <asp:Label ID="lblIdReserva" runat="server" Text="—" />
                </div>
            </div>

            <!-- DATOS DEL HUÉSPED -->
            <div class="seccion">

                <h3>Datos de la estadía</h3>

                <div class="datos-grid">

                    <div class="dato">
                        <strong>Cliente:</strong>
                        <asp:Label ID="lblCliente" runat="server" Text="—" />
                    </div>

                    <div class="dato">
                        <strong>Habitación:</strong>
                        <asp:Label ID="lblHabitacion" runat="server" Text="—" />
                    </div>

                    <div class="dato">
                        <strong>Fecha de entrada:</strong>
                        <asp:Label ID="lblEntrada" runat="server" Text="—" />
                    </div>

                    <div class="dato">
                        <strong>Fecha de salida:</strong>
                        <asp:Label ID="lblSalida" runat="server" Text="—" />
                    </div>

                    <div class="dato">
                        <strong>Huéspedes:</strong>
                        <asp:Label ID="lblHuespedes" runat="server" Text="—" />
                    </div>

                    <div class="dato">
                        <strong>Check-out realizado:</strong>
                        <asp:Label ID="lblFechaCheckout" runat="server" Text="—" />
                    </div>

                </div>

            </div>

            <!-- SERVICIOS -->
            <div class="seccion">

                <h3>Servicios adicionales</h3>

                <asp:GridView ID="gvServicios" runat="server"
                    AutoGenerateColumns="False"
                    CssClass="tabla"
                    GridLines="None">

                    <EmptyDataTemplate>
                        No se registraron servicios adicionales.
                    </EmptyDataTemplate>

                    <Columns>

                        <asp:BoundField
                            DataField="servicio"
                            HeaderText="Servicio" />

                        <asp:BoundField
                            DataField="cantidad"
                            HeaderText="Cantidad" />

                        <asp:BoundField
                            DataField="precio_unitario"
                            HeaderText="Precio unitario"
                            DataFormatString="{0:N2}" />

                        <asp:BoundField
                            DataField="subtotal"
                            HeaderText="Subtotal"
                            DataFormatString="{0:N2}" />

                    </Columns>

                </asp:GridView>

            </div>

<!-- RESUMEN -->
<div class="seccion">

    <h3>Resumen de pago</h3>

    <div class="totales">

        <div class="fila-total">
            <span>Hospedaje:</span>
            <asp:Label ID="lblHospedaje" runat="server" Text="B/. 0.00" />
        </div>

        <div class="fila-total">
            <span>Servicios adicionales:</span>
            <asp:Label ID="lblServicios" runat="server" Text="B/. 0.00" />
        </div>

        <div class="fila-total">
            <span>Impuestos (7%):</span>
            <asp:Label ID="lblImpuestos" runat="server" Text="B/. 0.00" />
        </div>
        <div class="fila-total">
            <span>Descuento:</span>
            <asp:Label ID="lblDescuento" runat="server" Text="B/. 0.00" />
        </div>
        <div class="fila-total">
            <span>Total estadía:</span>
            <asp:Label ID="lblTotal" runat="server" Text="B/. 0.00" />
        </div>

        <div class="fila-total">
            <span>Total pagado:</span>
            <asp:Label ID="lblPagado" runat="server" Text="B/. 0.00" />
        </div>

        <div class="fila-total total-final">
            <span>Saldo:</span>
            <asp:Label ID="lblSaldo" runat="server"
                CssClass="saldo"
                Text="B/. 0.00" />
        </div>

    </div>

</div>

            <!-- USUARIO -->
            <div class="seccion">

                <h3>Información de registro</h3>

                <div class="dato">
                    <strong>Check-out registrado por:</strong>
                    <asp:Label ID="lblUsuario" runat="server" Text="—" />
                </div>

            </div>

        </div>

        <div class="acciones">

            <button type="button"
                class="boton btn-imprimir"
                onclick="window.print();">
                Imprimir comprobante
            </button>

            <a href="CheckOut.aspx"
                class="boton btn-volver">
                Volver a Check-out
            </a>

        </div>

    </div>

</form>
</body>
</html>