<%@ Page Title="Panel de control" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.vb" Inherits="SistemaHotel._Default" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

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

        .dashboard-header {
            margin-bottom: 28px;
        }

        .dashboard-header h1 {
            margin-bottom: 5px;
            font-size: 28px;
            font-weight: 700;
            color: var(--olivo);
        }

        .dashboard-header p {
            color: #777;
            font-size: 15px;
        }

        .usuario-panel {
            background: var(--crema);
            border: 1px solid var(--borde);
            border-radius: 10px;
            padding: 16px 22px;
            margin-bottom: 28px;
            display: flex;
            justify-content: space-between;
            align-items: center;
            box-shadow: 0 2px 8px var(--sombra);
        }

        .usuario-info {
            display: flex;
            flex-direction: column;
        }

        .usuario-nombre {
            font-size: 16px;
            font-weight: 700;
            color: var(--olivo);
        }

        .usuario-rol {
            color: var(--olivo-claro);
            font-size: 13px;
            margin-top: 3px;
        }

        .btn-cerrar {
            border: none;
            background: var(--olivo);
            color: white;
            padding: 9px 20px;
            border-radius: 7px;
            cursor: pointer;
            font-weight: 600;
            font-size: 13px;
            transition: background .2s;
        }

        .btn-cerrar:hover {
            background: var(--olivo-claro);
        }

        .tarjetas {
            display: grid;
            grid-template-columns: repeat(4, 1fr);
            gap: 18px;
            margin-bottom: 30px;
        }

        .tarjeta {
            background: white;
            border: 1px solid var(--borde);
            border-top: 3px solid var(--dorado);
            border-radius: 10px;
            padding: 20px;
            box-shadow: 0 3px 10px var(--sombra);
            transition: transform .2s;
        }

        .tarjeta:hover {
            transform: translateY(-2px);
        }

        .tarjeta-titulo {
            color: var(--olivo-claro);
            font-size: 12px;
            font-weight: 600;
            text-transform: uppercase;
            letter-spacing: .5px;
            margin-bottom: 10px;
        }

        .tarjeta-numero {
            font-size: 32px;
            font-weight: 800;
            color: var(--olivo);
        }

        .seccion {
            background: white;
            border: 1px solid var(--borde);
            border-radius: 10px;
            padding: 26px;
            margin-bottom: 24px;
            box-shadow: 0 3px 10px var(--sombra);
        }

        .seccion h2 {
            margin-top: 0;
            margin-bottom: 20px;
            font-size: 18px;
            font-weight: 700;
            color: var(--olivo);
            padding-bottom: 12px;
            border-bottom: 2px solid var(--crema);
        }

        .accesos {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 14px;
        }

        .acceso {
            display: block;
            padding: 18px 16px;
            border: 1.5px solid var(--borde);
            border-radius: 9px;
            text-decoration: none;
            color: var(--olivo);
            font-weight: 700;
            font-size: 14px;
            background: var(--arena);
            transition: all .2s;
        }

        .acceso:hover {
            background: var(--dorado);
            color: #1a1a1a;
            border-color: var(--dorado);
            text-decoration: none;
            transform: translateY(-2px);
            box-shadow: 0 4px 12px var(--sombra);
        }

        @media (max-width: 900px) {

            .tarjetas {
                grid-template-columns: repeat(2, 1fr);
            }

            .accesos {
                grid-template-columns: 1fr;
            }

        }

    </style>


    <div class="dashboard-header">

        <h1>Panel de control</h1>

        <p>
            HOTEL AUTUM - Sistema de Reservas y Gestión Hotelera
        </p>

    </div>


    <!-- USUARIO AUTENTICADO -->

    <div class="usuario-panel">

        <div class="usuario-info">

            <asp:Label
                ID="lblNombreUsuario"
                runat="server"
                CssClass="usuario-nombre">
            </asp:Label>

            <asp:Label
                ID="lblRol"
                runat="server"
                CssClass="usuario-rol">
            </asp:Label>

        </div>

        <asp:Button
            ID="btnCerrarSesion"
            runat="server"
            Text="Cerrar sesión"
            CssClass="btn-cerrar"
            OnClick="btnCerrarSesion_Click" />

    </div>


    <!-- RESUMEN DE HABITACIONES -->

    <div class="tarjetas">

        <div class="tarjeta">

            <div class="tarjeta-titulo">
                Habitaciones
            </div>

            <div class="tarjeta-numero">
                <asp:Label
                    ID="lblTotalHabitaciones"
                    runat="server"
                    Text="0">
                </asp:Label>
            </div>

        </div>


        <div class="tarjeta">

            <div class="tarjeta-titulo">
                Disponibles
            </div>

            <div class="tarjeta-numero">
                <asp:Label
                    ID="lblDisponibles"
                    runat="server"
                    Text="0">
                </asp:Label>
            </div>

        </div>


        <div class="tarjeta">

            <div class="tarjeta-titulo">
                Ocupadas
            </div>

            <div class="tarjeta-numero">
                <asp:Label
                    ID="lblOcupadas"
                    runat="server"
                    Text="0">
                </asp:Label>
            </div>

        </div>


        <div class="tarjeta">

            <div class="tarjeta-titulo">
                Reservadas
            </div>

            <div class="tarjeta-numero">
                <asp:Label
                    ID="lblReservadas"
                    runat="server"
                    Text="0">
                </asp:Label>
            </div>

        </div>

    </div>


<asp:Label ID="lblErrorDashboard" runat="server" ForeColor="Red" />
<div class="tarjetas"><div class="tarjeta"><div class="tarjeta-titulo">Habitaciones en mantenimiento</div><div class="tarjeta-numero"><asp:Label ID="lblMantenimiento" runat="server" Text="—" /></div></div><div class="tarjeta"><div class="tarjeta-titulo">Llegadas previstas hoy</div><div class="tarjeta-numero"><asp:Label ID="lblReservasHoy" runat="server" Text="—" /></div></div><div class="tarjeta"><div class="tarjeta-titulo">Reservas pendientes</div><div class="tarjeta-numero"><asp:Label ID="lblPendientes" runat="server" Text="—" /></div></div><div class="tarjeta"><div class="tarjeta-titulo">Reservas confirmadas</div><div class="tarjeta-numero"><asp:Label ID="lblConfirmadas" runat="server" Text="—" /></div></div><div class="tarjeta"><div class="tarjeta-titulo">Ingresos de hoy</div><div class="tarjeta-numero"><asp:Label ID="lblIngresoDia" runat="server" Text="—" /></div></div><div class="tarjeta"><div class="tarjeta-titulo">Ingresos de la semana (lunes a hoy)</div><div class="tarjeta-numero"><asp:Label ID="lblIngresoSemana" runat="server" Text="—" /></div></div><div class="tarjeta"><div class="tarjeta-titulo">Ingresos del mes a hoy</div><div class="tarjeta-numero"><asp:Label ID="lblIngresoMes" runat="server" Text="—" /></div></div></div>
    <!-- ACCESOS PRINCIPALES -->

    <div class="seccion">

        <h2>Gestión del hotel</h2>

        <div class="accesos">

             <asp:HyperLink
                ID="lnkClientes"
                runat="server"
                NavigateUrl="~/Paginas/Clientes.aspx"
                CssClass="acceso">
                Clientes
            </asp:HyperLink>

            <asp:HyperLink
                ID="lnkHabitaciones"
                runat="server"
                NavigateUrl="~/Paginas/Habitaciones.aspx"
                CssClass="acceso">
                Habitaciones
            </asp:HyperLink>

            <asp:HyperLink
                ID="lnkReservas"
                runat="server"
                NavigateUrl="~/Paginas/Reservas.aspx"
                CssClass="acceso">
                Reservas
            </asp:HyperLink>

            <asp:HyperLink
                ID="lnkCheckIn"
                runat="server"
                NavigateUrl="~/Paginas/CheckIn.aspx"
                CssClass="acceso">
                Check-in
            </asp:HyperLink>

            <asp:HyperLink
                ID="lnkCheckOut"
                runat="server"
                NavigateUrl="~/Paginas/CheckOut.aspx"
                CssClass="acceso">
                Check-out
            </asp:HyperLink>

            <asp:HyperLink
                ID="lnkPagos"
                runat="server"
                NavigateUrl="~/Paginas/Pagos.aspx"
                CssClass="acceso">
                Pagos

            </asp:HyperLink>

            <asp:HyperLink
                ID="lnkServicios"
                runat="server"
                NavigateUrl="~/Paginas/Servicios.aspx"
                CssClass="acceso">
                Servicios
            </asp:HyperLink>

            <asp:HyperLink
                ID="lnkReportes"
                runat="server"
                NavigateUrl="~/Paginas/Reportes.aspx"
                CssClass="acceso">
                Reportes
            </asp:HyperLink>

            <asp:HyperLink
                ID="lnkUsuarios"
                runat="server"
                NavigateUrl="~/Paginas/Usuarios.aspx"
                CssClass="acceso">
                👤 Usuarios
            </asp:HyperLink>

        </div>

    </div>

</asp:Content>
