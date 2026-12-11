<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Pagos.aspx.vb" Inherits="SistemaHotel.Pagos" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Gestión de Pagos | HOTEL AUTUM</title>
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

        * { box-sizing: border-box; margin: 0; padding: 0; }

        body {
            font-family: 'Segoe UI', Arial, sans-serif;
            background: var(--arena);
            color: var(--texto);
            min-height: 100vh;
        }

        /* ENCABEZADO */
        .encabezado-pagina {
            background: var(--olivo);
            color: white;
            padding: 18px 32px;
            display: flex;
            align-items: center;
            justify-content: space-between;
            box-shadow: 0 2px 8px var(--sombra);
        }

        .encabezado-pagina h1 {
            font-size: 22px;
            font-weight: 600;
            letter-spacing: .5px;
        }

        .encabezado-pagina p {
            font-size: 13px;
            color: rgba(255,255,255,.70);
            margin-top: 3px;
        }

        .btn-volver {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            padding: 9px 18px;
            background: var(--dorado);
            color: #1a1a1a;
            text-decoration: none;
            border-radius: 6px;
            font-weight: 600;
            font-size: 13px;
            transition: background .2s;
        }

        .btn-volver:hover { background: var(--dorado-hover); text-decoration: none; color: #1a1a1a; }

        /* CONTENEDOR */
        .contenedor {
            width: 92%;
            max-width: 1200px;
            margin: 30px auto;
        }

        /* PANEL */
        .panel {
            background: white;
            border: 1px solid var(--borde);
            border-radius: 10px;
            padding: 28px;
            margin-bottom: 26px;
            box-shadow: 0 3px 12px var(--sombra);
        }

        .panel-titulo {
            display: flex;
            align-items: center;
            gap: 10px;
            margin-bottom: 22px;
            padding-bottom: 14px;
            border-bottom: 2px solid var(--crema);
        }

        .panel-titulo h2 {
            font-size: 18px;
            color: var(--olivo);
            font-weight: 700;
        }

        .panel-titulo .icono {
            width: 36px;
            height: 36px;
            background: var(--crema);
            border-radius: 8px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 18px;
        }

        /* FORMULARIO */
        .form-grid {
            display: grid;
            grid-template-columns: repeat(2, 1fr);
            gap: 18px;
        }

        .grupo { display: flex; flex-direction: column; }
        .grupo.campo-completo { grid-column: 1 / -1; }

        .grupo label {
            font-size: 13px;
            font-weight: 600;
            color: var(--olivo);
            margin-bottom: 7px;
        }

        .entrada {
            width: 100%;
            padding: 10px 13px;
            border: 1.5px solid var(--borde);
            border-radius: 7px;
            font-size: 14px;
            background: white;
            color: var(--texto);
            transition: border-color .2s, box-shadow .2s;
        }

        .entrada:focus {
            outline: none;
            border-color: var(--olivo-claro);
            box-shadow: 0 0 0 3px rgba(107,122,90,.15);
        }

        .entrada[readonly] {
            background: var(--crema);
            color: var(--olivo);
            font-weight: 600;
        }

        /* SALDO INFO */
        .saldo-info {
            background: var(--crema);
            border: 1px solid var(--borde);
            border-radius: 7px;
            padding: 12px 16px;
            margin-top: 14px;
            display: none;
        }

        .saldo-info.visible { display: block; }
        .saldo-etiqueta { font-size: 12px; color: var(--olivo-claro); font-weight: 600; margin-bottom: 3px; }
        .saldo-monto { font-size: 24px; font-weight: 800; color: var(--olivo); }
        .saldo-monto.cero { color: #888; }

        /* BOTONES */
        .acciones { margin-top: 22px; display: flex; gap: 12px; flex-wrap: wrap; }

        .boton {
            padding: 10px 22px;
            border: none;
            border-radius: 7px;
            cursor: pointer;
            font-size: 14px;
            font-weight: 700;
            transition: all .2s;
            letter-spacing: .3px;
        }

        .btn-guardar {
            background: var(--olivo);
            color: white;
        }
        .btn-guardar:hover { background: var(--olivo-claro); }

        .btn-buscar {
            background: var(--dorado);
            color: #1a1a1a;
        }
        .btn-buscar:hover { background: var(--dorado-hover); }

        .btn-limpiar {
            background: var(--crema);
            color: var(--texto);
            border: 1px solid var(--borde);
        }
        .btn-limpiar:hover { background: var(--borde); }

        /* MENSAJE */
        .mensaje {
            display: block;
            margin-top: 14px;
            font-size: 14px;
            font-weight: 600;
            padding: 10px 14px;
            border-radius: 7px;
        }

        /* BUSCADOR */
        .buscador {
            display: flex;
            gap: 10px;
            margin-bottom: 20px;
            align-items: center;
        }
        .buscador .entrada { flex: 1; }

        /* TABLA */
        .tabla-contenedor { overflow-x: auto; }

        .tabla {
            width: 100%;
            border-collapse: collapse;
            font-size: 13px;
        }

        .tabla thead th {
            background: var(--olivo);
            color: white;
            padding: 12px 14px;
            text-align: left;
            font-weight: 600;
            letter-spacing: .3px;
        }

        .tabla thead th:first-child { border-radius: 6px 0 0 0; }
        .tabla thead th:last-child  { border-radius: 0 6px 0 0; }

        .tabla tbody td {
            padding: 11px 14px;
            border-bottom: 1px solid var(--crema);
            color: var(--texto);
            vertical-align: middle;
        }

        .tabla tbody tr:hover td { background: var(--arena); }

        .badge-monto {
            display: inline-block;
            background: var(--crema);
            color: var(--olivo);
            font-weight: 700;
            border-radius: 5px;
            padding: 3px 9px;
            font-size: 13px;
        }

        .sin-datos {
            text-align: center;
            padding: 30px;
            color: #999;
            font-size: 14px;
        }

        /* RESPONSIVE */
        @media (max-width: 750px) {
            .form-grid { grid-template-columns: 1fr; }
            .grupo.campo-completo { grid-column: auto; }
            .encabezado-pagina { flex-direction: column; align-items: flex-start; gap: 12px; }
            .buscador { flex-direction: column; }
        }
    </style>
</head>
<body>
<form id="form1" runat="server">

    <!-- ENCABEZADO -->
    <div class="encabezado-pagina">
        <div>
            <h1>💳 Gestión de Pagos</h1>
            <p>Registro y seguimiento de pagos de reservas</p>
        </div>
        <a href="../Default.aspx" class="btn-volver">← Volver al panel</a>
    </div>

    <div class="contenedor">

<!-- PANEL: REGISTRAR PAGO -->
<asp:Panel ID="pnlRegistrarPago"
           runat="server"
           CssClass="panel">
            <div class="panel-titulo">
                <div class="icono">💰</div>
                <h2>Registrar nuevo pago</h2>
            </div>

            <div class="form-grid">

                <div class="grupo campo-completo">
                    <label>Reserva *</label>
                    <asp:DropDownList ID="ddlReserva" runat="server"
                        CssClass="entrada"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="ddlReserva_SelectedIndexChanged">
                    </asp:DropDownList>
                </div>

                <div class="grupo campo-completo">
                    <div class="saldo-info" id="divSaldo" runat="server">
                        <div class="saldo-etiqueta">SALDO PENDIENTE</div>
                        <asp:Label ID="lblSaldoPendiente" runat="server" CssClass="saldo-monto" Text="B/. 0.00"></asp:Label>
                    </div>
                </div>

                <div class="grupo">
                    <label>Monto a pagar (B/.) *</label>
                    <asp:TextBox
                    ID="txtMonto"
                    runat="server"
                    CssClass="entrada"
                    placeholder="0.00"
                    TextMode="Number"
                    step="0.01"
                    min="0.01">
                </asp:TextBox>
                </div>

                <div class="grupo">
                    <label>Método de pago *</label>
                    <asp:DropDownList ID="ddlMetodoPago" runat="server" CssClass="entrada"></asp:DropDownList>
                </div>

                <div class="grupo campo-completo">
                    <label>Justificación (requerida si el pago supera el saldo)</label>
                    <asp:TextBox ID="txtJustificacion" runat="server" CssClass="entrada"
                        TextMode="MultiLine" Rows="2"
                        placeholder="Solo necesaria si el monto supera el saldo pendiente...">
                    </asp:TextBox>
                </div>

            </div>

            <div class="acciones">
                <asp:Button ID="btnRegistrarPago" runat="server" Text="Registrar pago"
                    CssClass="boton btn-guardar" OnClick="btnRegistrarPago_Click" />
                <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar"
                    CssClass="boton btn-limpiar" OnClick="btnLimpiar_Click"
                    CausesValidation="false" />
            </div>

            <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje"></asp:Label>
        </asp:Panel>

        <!-- PANEL: HISTORIAL DE PAGOS -->
        <div class="panel">
            <div class="panel-titulo">
                <div class="icono">📋</div>
                <h2>Historial de pagos</h2>
            </div>

            <div class="buscador">
                <asp:TextBox ID="txtBuscar" runat="server" CssClass="entrada"
                    placeholder="Buscar por # pago, # reserva, cliente o método...">
                </asp:TextBox>
                <asp:Button ID="btnBuscar" runat="server" Text="Buscar"
                    CssClass="boton btn-buscar" OnClick="btnBuscar_Click" />
                <asp:Button ID="btnMostrarTodos" runat="server" Text="Mostrar todos"
                    CssClass="boton btn-limpiar" OnClick="btnMostrarTodos_Click"
                    CausesValidation="false" />
            </div>

            <div class="tabla-contenedor">
                <asp:GridView ID="gvPagos" runat="server"
                    AutoGenerateColumns="False"
                    CssClass="tabla"
                    GridLines="None"
                    EmptyDataText="">
                    <EmptyDataTemplate>
                        <div class="sin-datos">No hay pagos registrados.</div>
                    </EmptyDataTemplate>
                    <Columns>
                        <asp:BoundField DataField="id_pago"         HeaderText="#Pago" />
                        <asp:BoundField DataField="id_reserva"      HeaderText="Reserva" />
                        <asp:BoundField DataField="nombre_cliente"  HeaderText="Cliente" />
                        <asp:BoundField DataField="monto"           HeaderText="Monto (B/.)" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="nombre_metodo"   HeaderText="Método" />
                        <asp:BoundField DataField="usuario_registro" HeaderText="Registrado por" />
                        <asp:BoundField DataField="fecha_pago"      HeaderText="Fecha" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                        <asp:BoundField DataField="justificacion_excedente" HeaderText="Justificación" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>

    </div>
    <script src="../Scripts/restricciones-campos.js"></script>
</form>
</body>
</html>
