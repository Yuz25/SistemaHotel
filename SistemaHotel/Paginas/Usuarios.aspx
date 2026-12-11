<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Usuarios.aspx.vb" Inherits="SistemaHotel.Usuarios" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Gestión de Usuarios | HOTEL AUTUM</title>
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
        * { box-sizing: border-box; }
        body { margin: 0; font-family: 'Segoe UI', Arial, sans-serif; background: var(--arena); color: var(--texto); }
        .contenedor { width: 92%; max-width: 1250px; margin: 35px auto; }
        .encabezado { display: flex; justify-content: space-between; align-items: center; margin-bottom: 25px; }
        .encabezado h1 { margin: 0 0 5px 0; font-size: 28px; font-weight: 700; color: var(--olivo); }
        .encabezado p { margin: 0; color: var(--olivo-claro); font-size: 14px; }
        .btn-volver { display: inline-block; padding: 10px 18px; background: var(--olivo); color: white; text-decoration: none; border-radius: 7px; font-weight: 600; transition: background .2s; }
        .btn-volver:hover { background: var(--olivo-claro); text-decoration: none; color: white; }
        .panel { background: white; border: 1px solid var(--borde); border-radius: 10px; padding: 25px; margin-bottom: 25px; box-shadow: 0 3px 10px var(--sombra); }
        .panel h2 { margin-top: 0; margin-bottom: 20px; font-size: 18px; color: var(--olivo); font-weight: 700; padding-bottom: 12px; border-bottom: 2px solid var(--crema); }
        .form-grid { display: grid; grid-template-columns: repeat(2, 1fr); gap: 18px; }
        .grupo { display: flex; flex-direction: column; }
        .grupo label { font-weight: 600; margin-bottom: 7px; font-size: 13px; color: var(--olivo); }
        .entrada { width: 100%; padding: 10px 12px; border: 1.5px solid var(--borde); border-radius: 7px; font-size: 14px; background: white; color: var(--texto); transition: border-color .2s; }
        .entrada:focus { outline: none; border-color: var(--olivo-claro); box-shadow: 0 0 0 3px rgba(107,122,90,.15); }
        .acciones { margin-top: 22px; display: flex; gap: 10px; flex-wrap: wrap; }
        .boton { padding: 10px 20px; border: none; border-radius: 7px; cursor: pointer; font-size: 14px; font-weight: 700; transition: all .2s; }
        .btn-guardar, .btn-buscar { background: var(--olivo); color: white; }
        .btn-guardar:hover, .btn-buscar:hover { background: var(--olivo-claro); }
        .btn-actualizar { background: var(--dorado); color: #1a1a1a; }
        .btn-actualizar:hover { background: var(--dorado-hover); }
        .btn-limpiar { background: var(--crema); color: var(--texto); border: 1px solid var(--borde); }
        .btn-limpiar:hover { background: var(--borde); }
        .mensaje { display: block; margin-top: 18px; font-weight: 600; padding: 9px 14px; border-radius: 7px; }
        .buscador { display: flex; gap: 10px; margin-bottom: 20px; }
        .buscador .entrada { flex: 1; }
        .tabla-contenedor { overflow-x: auto; }
        .tabla { width: 100%; border-collapse: collapse; }
        .tabla th { background: var(--olivo); color: white; padding: 11px 12px; text-align: left; font-size: 13px; font-weight: 600; }
        .tabla th:first-child { border-radius: 6px 0 0 0; }
        .tabla th:last-child  { border-radius: 0 6px 0 0; }
        .tabla td { padding: 11px 12px; border-bottom: 1px solid var(--crema); font-size: 13px; }
        .tabla tr:hover td { background: var(--arena); }
        .boton-tabla { border: none; border-radius: 5px; padding: 7px 10px; cursor: pointer; font-size: 12px; margin-right: 4px; font-weight: 600; transition: all .2s; }
        .btn-seleccionar { background: var(--crema); color: var(--olivo); border: 1px solid var(--borde); }
        .btn-seleccionar:hover { background: var(--dorado); color: #1a1a1a; border-color: var(--dorado); }
        .btn-desactivar { background: var(--olivo); color: white; }
        .btn-desactivar:hover { background: var(--olivo-claro); }
        @media (max-width: 750px) {
            .form-grid { grid-template-columns: 1fr; }
            .encabezado { align-items: flex-start; gap: 15px; flex-direction: column; }
            .buscador { flex-direction: column; }
        }
    </style>
</head>
<body>
<form id="form1" runat="server">
    <div class="contenedor">
        <div class="encabezado">
            <div>
                <h1>Gestión de Usuarios</h1>
                <p>Administración de acceso, datos del personal y roles.</p>
            </div>
            <a href="../Default.aspx" class="btn-volver">Volver al panel</a>
        </div>

        <asp:HiddenField ID="hfIdUsuario" runat="server" />

        <div class="panel">
            <h2>Datos del usuario</h2>
            <div class="form-grid">
                <div class="grupo"><label>Usuario *</label><asp:TextBox ID="txtNombreUsuario" runat="server" CssClass="entrada"></asp:TextBox></div>
                <div class="grupo"><label>Rol *</label><asp:DropDownList ID="ddlRol" runat="server" CssClass="entrada"></asp:DropDownList></div>
                <div class="grupo"><label>Primer nombre *</label><asp:TextBox ID="txtPrimerNombre" runat="server" CssClass="entrada"></asp:TextBox></div>
                <div class="grupo"><label>Segundo nombre</label><asp:TextBox ID="txtSegundoNombre" runat="server" CssClass="entrada"></asp:TextBox></div>
                <div class="grupo"><label>Primer apellido *</label><asp:TextBox ID="txtPrimerApellido" runat="server" CssClass="entrada"></asp:TextBox></div>
                <div class="grupo"><label>Segundo apellido</label><asp:TextBox ID="txtSegundoApellido" runat="server" CssClass="entrada"></asp:TextBox></div>
                <div class="grupo"><label>Correo</label><asp:TextBox ID="txtCorreo" runat="server" CssClass="entrada" TextMode="Email"></asp:TextBox></div>
                <div class="grupo"><label>Contraseña *</label><asp:TextBox ID="txtContrasena" runat="server" CssClass="entrada" TextMode="Password"></asp:TextBox></div>
                <div class="grupo"><label>Confirmar contraseña *</label><asp:TextBox ID="txtConfirmarContrasena" runat="server" CssClass="entrada" TextMode="Password"></asp:TextBox></div>
            </div>

            <div class="acciones">
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar usuario" CssClass="boton btn-guardar" OnClick="btnGuardar_Click" />
                <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" CssClass="boton btn-actualizar" OnClick="btnActualizar_Click" />
                <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="boton btn-limpiar" OnClick="btnLimpiar_Click" CausesValidation="false" />
            </div>
            <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje"></asp:Label>
        </div>

        <div class="panel">
            <h2>Usuarios registrados</h2>
            <div class="buscador">
                <asp:TextBox ID="txtBuscar" runat="server" CssClass="entrada" placeholder="Buscar por usuario, nombre, correo o rol"></asp:TextBox>
                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="boton btn-buscar" OnClick="btnBuscar_Click" />
                <asp:Button ID="btnMostrarInactivos" runat="server" Text="Mostrar inactivos" CssClass="boton btn-limpiar" OnClick="btnMostrarInactivos_Click" CausesValidation="false" />
            </div>

            <div class="tabla-contenedor">
                <asp:GridView ID="gvUsuarios" runat="server" AutoGenerateColumns="False" CssClass="tabla" GridLines="None" DataKeyNames="id_usuario" OnRowCommand="gvUsuarios_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="nombre_usuario" HeaderText="Usuario" />
                        <asp:BoundField DataField="primer_nombre" HeaderText="Nombre" />
                        <asp:BoundField DataField="primer_apellido" HeaderText="Apellido" />
                        <asp:BoundField DataField="correo_electronico" HeaderText="Correo" />
                        <asp:BoundField DataField="nombre_rol" HeaderText="Rol" />
                        <asp:TemplateField HeaderText="Estado"><ItemTemplate><%# If(Convert.ToBoolean(Eval("activo")), "Activo", "Inactivo") %></ItemTemplate></asp:TemplateField>
                        <asp:TemplateField HeaderText="Acciones">
                            <ItemTemplate>
                                <asp:Button ID="btnSeleccionar" runat="server" Text="Seleccionar" CssClass="boton-tabla btn-seleccionar" CommandName="SeleccionarUsuario" CommandArgument='<%# Eval("id_usuario") %>' Visible='<%# Convert.ToBoolean(Eval("activo")) %>' CausesValidation="false" />
                                <asp:Button ID="btnDesactivar" runat="server" Text="Desactivar" CssClass="boton-tabla btn-desactivar" CommandName="DesactivarUsuario" CommandArgument='<%# Eval("id_usuario") %>' Visible='<%# Convert.ToBoolean(Eval("activo")) %>' CausesValidation="false" />
                                <asp:Button ID="btnReactivar" runat="server" Text="Reactivar" CssClass="boton-tabla btn-seleccionar" CommandName="ReactivarUsuario" CommandArgument='<%# Eval("id_usuario") %>' Visible='<%# Not Convert.ToBoolean(Eval("activo")) %>' CausesValidation="false" />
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
