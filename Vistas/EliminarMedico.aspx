<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EliminarMedico.aspx.cs" Inherits="TP_INTEGRADOR_GRUPO_4.EliminarMedico" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Eliminar Médico - Clínica Médica</title>
    <style type="text/css">
        .auto-style-etiqueta {
            width: 170px;
            height: 32px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>

            <table style="width:100%;">
                <tr>
                    <td>
                        <asp:Label ID="lblEncabezado" runat="server" Font-Bold="True" Font-Size="Large" ForeColor="#666666" Text="CLINICA MEDICA UTN - FRGP"></asp:Label>
                    </td>
                    <td style="text-align: right;">
                        <asp:Label ID="lblUsuarioLogueado" runat="server" Font-Bold="True" Text="Usuario: Administrador (Admin)"></asp:Label>
                        &nbsp;&nbsp;|&nbsp;&nbsp;
                        <asp:HyperLink ID="hlCerrarSesion" runat="server" NavigateUrl="~/Login.aspx">Cerrar Sesión</asp:HyperLink>
                    </td>
                </tr>
            </table>
            <hr />

            <asp:HyperLink ID="hlVolver" runat="server" NavigateUrl="~/ABMLMedicos.aspx">&lt;&lt; Volver al listado de médicos</asp:HyperLink>

            <h2>Eliminar Médico</h2>
            <p>Confirme la baja del médico seleccionado.</p>

            <asp:Panel ID="pnlBajaMedico" runat="server" GroupingText="Baja de Médico">
                <table>
                    <tr>
                        <td class="auto-style-etiqueta">Legajo:</td>
                        <td><asp:TextBox ID="txtLegajo" runat="server" Width="300px" ReadOnly="True" BackColor="#EEEEEE"></asp:TextBox></td>
                        <td>

                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style-etiqueta">Nombre y Apellido:</td>
                        <td><asp:TextBox ID="txtNombreApellido" runat="server" Width="300px" ReadOnly="True" BackColor="#EEEEEE"></asp:TextBox></td>
                        <td>

                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style-etiqueta">Especialidad:</td>
                        <td><asp:TextBox ID="txtEspecialidad" runat="server" Width="300px" ReadOnly="True" BackColor="#EEEEEE"></asp:TextBox></td>
                        <td>

                        </td>
                    </tr>
                </table>
                <br />
                <%-- Pauta 4: confirmación antes de eliminar --%>
                <asp:Button ID="btnConfirmar" runat="server" Text="Confirmar Eliminación" OnClick="btnConfirmar_Click"
                    OnClientClick="return confirm('¿Está seguro que desea eliminar al médico?');" />
                &nbsp;&nbsp;
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" OnClick="btnCancelar_Click" />
                <br />
                <br />
                <asp:Label ID="lblMensaje" runat="server"></asp:Label>
            </asp:Panel>
        </div>
    </form>
</body>
</html>
