
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MenuMedico.aspx.cs" Inherits="TP_INTEGRADOR_GRUPO_4.MenuMedico" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Menú Médico - Clínica Médica</title>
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
                        <asp:Label ID="lblUsuarioLogueado" runat="server" Font-Bold="True" Text="Usuario: Médico"></asp:Label>
                        &nbsp;&nbsp;|&nbsp;&nbsp;
                        <asp:HyperLink ID="hlCerrarSesion" runat="server" NavigateUrl="~/Login.aspx">Cerrar Sesión</asp:HyperLink>
                    </td>
                </tr>
            </table>
            <hr />
            <br />

            <h2>Panel de Control - Médico</h2>
            <p>Seleccione una opción para gestionar sus turnos:</p>
            <br />

            <asp:Panel ID="pnlMenuOpciones" runat="server" GroupingText="Gestión de Turnos">
                <br />
                <ul>
                    <li><asp:HyperLink ID="hlTurnosMedico" runat="server" NavigateUrl="~/TurnosMedico.aspx">Visualizar mis turnos</asp:HyperLink></li>
                </ul>
                <br />
            </asp:Panel>

        </div>
    </form>
</body>
</html>
