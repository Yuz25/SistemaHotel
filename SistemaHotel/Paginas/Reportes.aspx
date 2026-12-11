<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Reportes.aspx.vb" Inherits="SistemaHotel.Reportes" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Reportes | HOTEL AUTUM</title>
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
        .encabezado-pagina h1 { font-size: 22px; font-weight: 600; }
        .encabezado-pagina p  { font-size: 13px; color: rgba(255,255,255,.70); margin-top: 3px; }

        .btn-volver {
            display: inline-flex; align-items: center; gap: 6px;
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

        .contenedor { width: 92%; max-width: 1200px; margin: 30px auto; }

        /* TABS DE REPORTES */
        .tabs {
            display: flex;
            gap: 6px;
            margin-bottom: 22px;
            flex-wrap: wrap;
        }

        .tab {
            padding: 10px 18px;
            border: 1.5px solid var(--borde);
            border-radius: 7px;
            background: white;
            color: var(--texto);
            cursor: pointer;
            font-size: 13px;
            font-weight: 600;
            transition: all .2s;
        }
        .tab:hover   { background: var(--crema); border-color: var(--olivo-claro); }
        .tab.activo  { background: var(--olivo); color: white; border-color: var(--olivo); }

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
            display: flex; align-items: center; gap: 10px;
            margin-bottom: 22px; padding-bottom: 14px;
            border-bottom: 2px solid var(--crema);
        }
        .panel-titulo h2 { font-size: 18px; color: var(--olivo); font-weight: 700; }
        .panel-titulo .icono {
            width: 36px; height: 36px;
            background: var(--crema); border-radius: 8px;
            display: flex; align-items: center; justify-content: center; font-size: 18px;
        }

        /* TARJETAS RESUMEN */
        .tarjetas-resumen {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 18px;
            margin-bottom: 22px;
        }

        .tarjeta-resumen {
            background: var(--crema);
            border: 1px solid var(--borde);
            border-radius: 9px;
            padding: 18px;
        }
        .tarjeta-resumen .etiqueta { font-size: 12px; color: var(--olivo-claro); font-weight: 600; margin-bottom: 8px; }
        .tarjeta-resumen .valor    { font-size: 26px; font-weight: 800; color: var(--olivo); }

        /* FORMULARIO FILTROS */
        .filtros-grid {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 14px;
            margin-bottom: 18px;
        }
        .filtros-grid.dos-col { grid-template-columns: repeat(2, 1fr); }

        .grupo { display: flex; flex-direction: column; }
        .grupo label { font-size: 13px; font-weight: 600; color: var(--olivo); margin-bottom: 6px; }

        .entrada {
            width: 100%;
            padding: 9px 12px;
            border: 1.5px solid var(--borde);
            border-radius: 7px;
            font-size: 13px;
            background: white;
            color: var(--texto);
            transition: border-color .2s;
        }
        .entrada:focus { outline: none; border-color: var(--olivo-claro); }

        .acciones { display: flex; gap: 12px; flex-wrap: wrap; margin-bottom: 18px; }

        .boton {
            padding: 10px 22px; border: none; border-radius: 7px;
            cursor: pointer; font-size: 13px; font-weight: 700; transition: all .2s;
        }
        .btn-generar { background: var(--olivo); color: white; }
        .btn-generar:hover { background: var(--olivo-claro); }
        .btn-limpiar { background: var(--crema); color: var(--texto); border: 1px solid var(--borde); }
        .btn-limpiar:hover { background: var(--borde); }

/* TABLAS DE REPORTES */
.tabla-contenedor {
    width: 100%;
    overflow-x: auto;
}

.tabla {
    width: 100%;
    border-collapse: collapse;
    table-layout: fixed;
    font-size: 13px;
}

.tabla thead th,
.tabla tbody td {
    padding: 12px 14px;
    text-align: center;
    vertical-align: middle;
}

.tabla thead th {
    background: var(--olivo);
    color: white;
    font-weight: 600;
    letter-spacing: .3px;
    white-space: nowrap;
}

.tabla thead th:first-child {
    border-radius: 6px 0 0 0;
}

.tabla thead th:last-child {
    border-radius: 0 6px 0 0;
}

.tabla tbody td {
    color: #4b4b42;
    border-bottom: 1px solid var(--crema);
}

.tabla tbody tr:hover td {
    background: var(--arena);
}

.tabla tbody tr:last-child td {
    border-bottom: none;
}

        .badge-estado {
            display: inline-block;
            padding: 3px 9px; border-radius: 12px;
            font-size: 12px; font-weight: 600;
        }
        .estado-confirmada { background: #D4EDDA; color: #155724; }
        .estado-pendiente  { background: #FFF3CD; color: #856404; }
        .estado-finalizada { background: var(--crema); color: var(--olivo); }
        .estado-cancelada  { background: #F8D7DA; color: #721C24; }
        .estado-encurso    { background: #CCE5FF; color: #004085; }

        .mensaje { display: block; margin-top: 12px; font-size: 13px; font-weight: 600; padding: 9px 14px; border-radius: 7px; }
        .sin-datos { text-align: center; padding: 30px; color: #999; font-size: 14px; }

        /* SECCIÓN OCULTA POR DEFAULT */
        .seccion-reporte { display: none; }
        .seccion-reporte.activa { display: block; }

        /* BARRA DE OCUPACIÓN */
        .barra-ocupacion {
            height: 22px;
            background: var(--crema);
            border-radius: 11px;
            overflow: hidden;
            margin-top: 8px;
        }
        .barra-ocupacion-relleno {
            height: 100%;
            background: var(--dorado);
            border-radius: 11px;
            transition: width .5s;
        }

        @media (max-width: 800px) {
            .filtros-grid, .filtros-grid.dos-col { grid-template-columns: 1fr; }
            .tarjetas-resumen { grid-template-columns: 1fr; }
            .encabezado-pagina { flex-direction: column; align-items: flex-start; gap: 12px; }
        }
    </style>
</head>
<body>
<form id="form1" runat="server">

    <!-- ENCABEZADO -->
    <div class="encabezado-pagina">
        <div>
            <h1>📊 Reportes del Hotel</h1>
            <p>Análisis de habitaciones, reservas, ingresos y ocupación</p>
        </div>
        <a href="../Default.aspx" class="btn-volver">← Volver al panel</a>
    </div>

    <div class="contenedor">

        <!-- TABS DE NAVEGACIÓN -->
        <div class="tabs">
            <asp:Button ID="btnTabHabitaciones" runat="server" Text="🏨 Habitaciones"
                CssClass="tab activo" OnClick="btnTabHabitaciones_Click"
                CausesValidation="false" />
            <asp:Button ID="btnTabReservas" runat="server" Text="📅 Reservas"
                CssClass="tab" OnClick="btnTabReservas_Click"
                CausesValidation="false" />
            <asp:Button ID="btnTabIngresos" runat="server" Text="💵 Ingresos"
                CssClass="tab" OnClick="btnTabIngresos_Click"
                CausesValidation="false" />
            <asp:Button ID="btnTabOcupacion" runat="server" Text="📈 Ocupación"
                CssClass="tab" OnClick="btnTabOcupacion_Click"
                CausesValidation="false" />
            <asp:Button ID="btnTabHistorial" runat="server" Text="👤 Historial de cliente"
                CssClass="tab" OnClick="btnTabHistorial_Click"
                CausesValidation="false" />
        </div>

        <asp:HiddenField ID="hfTabActivo" runat="server" Value="Habitaciones" />

        <!-- ════════════════════════════════════════════════════
             REPORTE 1: HABITACIONES
             ════════════════════════════════════════════════════ -->
        <asp:Panel ID="pnlHabitaciones" runat="server">
            <div class="panel">
                <div class="panel-titulo">
                    <div class="icono">🏨</div>
                    <h2>Estado actual de habitaciones</h2>
                </div>

                <div class="tabla-contenedor">
                    <asp:GridView ID="gvHabitaciones" runat="server"
                        AutoGenerateColumns="False" CssClass="tabla" GridLines="None">
                        <EmptyDataTemplate>
                            <div class="sin-datos">No hay datos disponibles.</div>
                        </EmptyDataTemplate>
                        <Columns>
                            <asp:BoundField DataField="nombre_estado" HeaderText="Estado" />
                            <asp:BoundField DataField="cantidad"      HeaderText="Cantidad" />
                        </Columns>
                    </asp:GridView>
                </div>

                <asp:Label ID="lblMensajeHab" runat="server" CssClass="mensaje"></asp:Label>
            </div>
        </asp:Panel>

        <!-- ════════════════════════════════════════════════════
             REPORTE 2: RESERVAS
             ════════════════════════════════════════════════════ -->
        <asp:Panel ID="pnlReservas" runat="server" Visible="false">
            <div class="panel">
                <div class="panel-titulo">
                    <div class="icono">📅</div>
                    <h2>Reporte de reservas</h2>
                </div>

                <div class="filtros-grid">
                    <div class="grupo">
                        <label>Fecha desde</label>
                        <asp:TextBox ID="txtResDesde" runat="server" CssClass="entrada" TextMode="Date"></asp:TextBox>
                    </div>
                    <div class="grupo">
                        <label>Fecha hasta</label>
                        <asp:TextBox ID="txtResHasta" runat="server" CssClass="entrada" TextMode="Date"></asp:TextBox>
                    </div>
                    <div class="grupo">
                        <label>Cliente</label>
                        <asp:TextBox ID="txtResCliente" runat="server" CssClass="entrada" placeholder="Nombre o apellido..."></asp:TextBox>
                    </div>
                    <div class="grupo">
                        <label>Estado</label>
                        <asp:DropDownList ID="ddlResEstado" runat="server" CssClass="entrada"></asp:DropDownList>
                    </div>
                    <div class="grupo">
                        <label>Habitación</label>
                        <asp:TextBox ID="txtResHabitacion" runat="server" CssClass="entrada" placeholder="Número de habitación..."></asp:TextBox>
                    </div>
                </div>

                <div class="acciones">
                    <asp:Button ID="btnGenerarReservas" runat="server" Text="Generar reporte"
                        CssClass="boton btn-generar" OnClick="btnGenerarReservas_Click" />
                    <asp:Button ID="btnLimpiarReservas" runat="server" Text="Limpiar filtros"
                        CssClass="boton btn-limpiar" OnClick="btnLimpiarReservas_Click"
                        CausesValidation="false" />
                </div>

                <div class="tabla-contenedor">
                    <asp:GridView ID="gvReservas" runat="server"
                        AutoGenerateColumns="False" CssClass="tabla" GridLines="None">
                        <EmptyDataTemplate>
                            <div class="sin-datos">No se encontraron reservas con esos filtros.</div>
                        </EmptyDataTemplate>
                        <Columns>
                            <asp:BoundField DataField="id_reserva"     HeaderText="#" />
                            <asp:BoundField DataField="cliente"         HeaderText="Cliente" />
                            <asp:BoundField DataField="numero_habitacion" HeaderText="Habitación" />
                            <asp:BoundField DataField="fecha_entrada"  HeaderText="Check-in"  DataFormatString="{0:yyyy-MM-dd}" />
                            <asp:BoundField DataField="fecha_salida"   HeaderText="Check-out" DataFormatString="{0:yyyy-MM-dd}" />
                            <asp:BoundField DataField="estado_reserva"   HeaderText="Estado" />
                            <asp:BoundField DataField="total_reserva"    HeaderText="Total (B/.)" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="total_pagado"     HeaderText="Pagado (B/.)" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="saldo_pendiente"  HeaderText="Saldo (B/.)" DataFormatString="{0:N2}" />
                        </Columns>
                    </asp:GridView>
                </div>

                <asp:Label ID="lblMensajeRes" runat="server" CssClass="mensaje"></asp:Label>
            </div>
        </asp:Panel>

        <!-- ════════════════════════════════════════════════════
             REPORTE 3: INGRESOS
             ════════════════════════════════════════════════════ -->
        <asp:Panel ID="pnlIngresos" runat="server" Visible="false">
            <div class="panel">
                <div class="panel-titulo">
                    <div class="icono">💵</div>
                    <h2>Reporte de ingresos</h2>
                </div>

                <!-- Tarjetas resumen -->
                <div class="tarjetas-resumen">
                    <div class="tarjeta-resumen">
                        <div class="etiqueta">RESERVAS REALIZADAS</div>
                        <asp:Label ID="lblResumenReservas" runat="server" CssClass="valor" Text="—"></asp:Label>
                    </div>
                    <div class="tarjeta-resumen">
                        <div class="etiqueta">PAGOS RECIBIDOS</div>
                        <asp:Label ID="lblResumenPagos" runat="server" CssClass="valor" Text="—"></asp:Label>
                    </div>
                    <div class="tarjeta-resumen">
                        <div class="etiqueta">SALDOS PENDIENTES</div>
                        <asp:Label ID="lblResumenSaldos" runat="server" CssClass="valor" Text="—"></asp:Label>
                    </div>
                </div>

                <div class="filtros-grid dos-col">
                    <div class="grupo">
                        <label>Fecha desde *</label>
                        <asp:TextBox ID="txtIngDesde" runat="server" CssClass="entrada" TextMode="Date"></asp:TextBox>
                    </div>
                    <div class="grupo">
                        <label>Fecha hasta *</label>
                        <asp:TextBox ID="txtIngHasta" runat="server" CssClass="entrada" TextMode="Date"></asp:TextBox>
                    </div>
                </div>

                <div class="acciones">
                    <asp:Button ID="btnGenerarIngresos" runat="server" Text="Generar reporte"
                        CssClass="boton btn-generar" OnClick="btnGenerarIngresos_Click" />
                </div>

                <div class="tabla-contenedor">
                    <asp:GridView ID="gvIngresos" runat="server"
                        AutoGenerateColumns="False" CssClass="tabla" GridLines="None">
                        <EmptyDataTemplate>
                            <div class="sin-datos">No hay pagos en el rango seleccionado.</div>
                        </EmptyDataTemplate>
                        <Columns>
                            <asp:BoundField DataField="fecha"           HeaderText="Fecha"         DataFormatString="{0:yyyy-MM-dd}" />
                            <asp:BoundField DataField="pagos_recibidos" HeaderText="Pagos recibidos" />
                            <asp:BoundField DataField="ingresos"        HeaderText="Ingresos (B/.)" DataFormatString="{0:N2}" />
                        </Columns>
                    </asp:GridView>
                </div>

                <p>Reservas realizadas: creadas en el período. Pagos: recibidos en el período.
                Saldos: deuda actual de reservas creadas en el período, sin compensar excedentes.</p>
                <asp:Label ID="lblMensajeIng" runat="server" CssClass="mensaje"></asp:Label>
            </div>
        </asp:Panel>

        <!-- ════════════════════════════════════════════════════
             REPORTE 4: OCUPACIÓN
             ════════════════════════════════════════════════════ -->
        <asp:Panel ID="pnlOcupacion" runat="server" Visible="false">
            <div class="panel">
                <div class="panel-titulo">
                    <div class="icono">📈</div>
                    <h2>Reporte de ocupación</h2>
                </div>
                    <p>Noches ocupadas / (habitaciones activas × noches del período). Fechas inclusivas, máximo 366 días.
                    Incluye reservas confirmadas, en curso y finalizadas; usa el inventario activo actual, incluyendo mantenimiento.</p>

                <div class="filtros-grid dos-col">
                    <div class="grupo">
                        <label>Fecha desde *</label>
                        <asp:TextBox ID="txtOcupDesde" runat="server" CssClass="entrada" TextMode="Date"></asp:TextBox>
                    </div>
                    <div class="grupo">
                        <label>Fecha hasta *</label>
                        <asp:TextBox ID="txtOcupHasta" runat="server" CssClass="entrada" TextMode="Date"></asp:TextBox>
                    </div>
                </div>

                <div class="acciones">
                    <asp:Button ID="btnGenerarOcupacion" runat="server" Text="Calcular ocupación"
                        CssClass="boton btn-generar" OnClick="btnGenerarOcupacion_Click" />
                </div>

                <div class="tarjetas-resumen">
                    <div class="tarjeta-resumen">
                        <div class="etiqueta">TOTAL HABITACIONES</div>
                        <asp:Label ID="lblTotalHab" runat="server" CssClass="valor" Text="—"></asp:Label>
                    </div>
                    <div class="tarjeta-resumen">
                        <div class="etiqueta">NOCHES OCUPADAS</div>
                        <asp:Label ID="lblHabOcupadas" runat="server" CssClass="valor" Text="—"></asp:Label>
                    </div>
                    <div class="tarjeta-resumen">
                        <div class="etiqueta">% DE OCUPACIÓN</div>
                        <asp:Label ID="lblPorcentaje" runat="server" CssClass="valor" Text="—"></asp:Label>
                        <div class="barra-ocupacion">
                            <asp:Panel ID="pnlBarra" runat="server" CssClass="barra-ocupacion-relleno" style="width:0%"></asp:Panel>
                        </div>
                    </div>
                </div>

                <asp:Label ID="lblMensajeOcup" runat="server" CssClass="mensaje"></asp:Label>
            </div>
        </asp:Panel>

        <!-- ════════════════════════════════════════════════════
             REPORTE 5: HISTORIAL POR CLIENTE
             ════════════════════════════════════════════════════ -->
        <asp:Panel ID="pnlHistorial" runat="server" Visible="false">
            <div class="panel">
                <div class="panel-titulo">
                    <div class="icono">👤</div>
                    <h2>Historial por cliente</h2>
                </div>

                <div class="filtros-grid dos-col">
                    <div class="grupo">
                        <label>Buscar cliente</label>
                        <asp:TextBox ID="txtHistCliente" runat="server" CssClass="entrada"
                            placeholder="Nombre, apellido o documento..."></asp:TextBox>
                    </div>
                </div>

                <div class="acciones">
                    <asp:Button ID="btnGenerarHistorial" runat="server" Text="Buscar historial"
                        CssClass="boton btn-generar" OnClick="btnGenerarHistorial_Click" />
                    <asp:Button ID="btnVerTodosClientes" runat="server" Text="Ver todos"
                        CssClass="boton btn-limpiar" OnClick="btnVerTodosClientes_Click"
                        CausesValidation="false" />
                </div>

                <div class="tabla-contenedor">
                    <asp:GridView ID="gvHistorial" runat="server"
                        AutoGenerateColumns="False" CssClass="tabla" GridLines="None">
                        <EmptyDataTemplate>
                            <div class="sin-datos">No se encontraron reservas para ese cliente.</div>
                        </EmptyDataTemplate>
                        <Columns>
                            <asp:BoundField DataField="id_reserva"     HeaderText="#" />
                            <asp:BoundField DataField="cliente"         HeaderText="Cliente" />
                            <asp:BoundField DataField="numero_habitacion" HeaderText="Habitación" />
                            <asp:BoundField DataField="fecha_entrada"  HeaderText="Check-in"  DataFormatString="{0:yyyy-MM-dd}" />
                            <asp:BoundField DataField="fecha_salida"   HeaderText="Check-out" DataFormatString="{0:yyyy-MM-dd}" />
                            <asp:BoundField DataField="estado_reserva"   HeaderText="Estado" />
                            <asp:BoundField DataField="total_reserva"    HeaderText="Total (B/.)"  DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="total_pagado"     HeaderText="Pagado (B/.)" DataFormatString="{0:N2}" />
                            <asp:BoundField DataField="saldo_pendiente"  HeaderText="Saldo (B/.)"  DataFormatString="{0:N2}" />
                        </Columns>
                    </asp:GridView>
                </div>

                <asp:Label ID="lblMensajeHist" runat="server" CssClass="mensaje"></asp:Label>
            </div>
        </asp:Panel>

    </div>
    <script src="../Scripts/restricciones-campos.js"></script>
</form>
</body>
</html>
