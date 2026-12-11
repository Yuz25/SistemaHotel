<!DOCTYPE html>

<%@ Page Language="VB" AutoEventWireup="false" CodeBehind="Login.aspx.vb" Inherits="SistemaHotel.Login" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Iniciar sesión | HOTEL AUTUM</title>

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
            --sombra:       rgba(74,82,64,.12);
        }

        * {
            box-sizing: border-box;
        }

        body {
            margin: 0;
            font-family: 'Segoe UI', Arial, sans-serif;
            background: var(--arena);
            min-height: 100vh;
            display: flex;
            justify-content: center;
            align-items: center;
            color: var(--texto);
        }

        .login-container {
            width: 420px;
            max-width: 92%;
            background: white;
            padding: 42px 36px;
            border-radius: 12px;
            border: 1px solid var(--borde);
            border-top: 4px solid var(--dorado);
            box-shadow: 0 10px 30px var(--sombra);
        }

        .logo-icono {
            text-align: center;
            font-size: 38px;
            margin-bottom: 6px;
        }

        .login-container h1 {
            text-align: center;
            margin: 0 0 6px 0;
            font-size: 26px;
            font-weight: 700;
            color: var(--olivo);
            letter-spacing: .5px;
        }

        .subtitulo {
            text-align: center;
            color: var(--olivo-claro);
            font-size: 13px;
            margin-bottom: 28px;
        }

        .grupo {
            margin-bottom: 20px;
        }

        .grupo label {
            display: block;
            margin-bottom: 7px;
            font-weight: 600;
            font-size: 13px;
            color: var(--olivo);
        }

        .entrada {
            width: 100%;
            padding: 12px 14px;
            border: 1.5px solid var(--borde);
            border-radius: 7px;
            font-size: 14px;
            background: white;
            color: var(--texto);
            transition: all .2s;
        }

        .entrada:focus {
            outline: none;
            border-color: var(--olivo-claro);
            box-shadow: 0 0 0 3px rgba(107,122,90,.15);
        }

        .boton {
            width: 100%;
            padding: 13px;
            border: none;
            border-radius: 7px;
            cursor: pointer;
            font-size: 15px;
            font-weight: 700;
            background: var(--olivo);
            color: white;
            transition: all .2s;
            margin-top: 6px;
        }

        .boton:hover {
            background: var(--olivo-claro);
            transform: translateY(-1px);
            box-shadow: 0 4px 12px rgba(74,82,64,.25);
        }

        .mensaje-error {
            display: block;
            margin-top: 18px;
            text-align: center;
            color: #b91c1c;
            font-size: 13px;
            font-weight: 600;
            padding: 8px 12px;
            border-radius: 6px;
            background: #fef2f2;
        }
    </style>
</head>

<body>

    <form id="form1" runat="server">

        <div class="login-container">

            <div class="logo-icono">🏨</div>

            <h1>HOTEL AUTUM</h1>

            <div class="subtitulo">
                Sistema de Reservas y Gestión Hotelera
            </div>

            <div class="grupo">

                <label>Usuario</label>

                <asp:TextBox
                    ID="txtUsuario"
                    runat="server"
                    CssClass="entrada"
                    placeholder="Ingrese su usuario">
                </asp:TextBox>

            </div>

            <div class="grupo">

                <label>Contraseña</label>

                <asp:TextBox
                    ID="txtContrasena"
                    runat="server"
                    CssClass="entrada"
                    TextMode="Password"
                    placeholder="Ingrese su contraseña">
                </asp:TextBox>

            </div>

            <asp:Button
                ID="btnIniciarSesion"
                runat="server"
                Text="Iniciar sesión"
                CssClass="boton"
                OnClick="btnIniciarSesion_Click" />

            <asp:Label
                ID="lblMensaje"
                runat="server"
                CssClass="mensaje-error">
            </asp:Label>

        </div>

        <script src="../Scripts/restricciones-campos.js"></script>
    </form>

</body>
</html>
