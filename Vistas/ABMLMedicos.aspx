<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ABMLMedicos.aspx.cs" Inherits="TP_INTEGRADOR_GRUPO_4.ABMLMedicos" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Gestión de Médicos - Clínica Médica</title>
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

            <asp:HyperLink ID="hlVolverMenu" runat="server" NavigateUrl="~/MenuAdministrador.aspx">&lt;&lt; Volver al menú</asp:HyperLink>

            <h2>Gestión de Médicos y Horarios</h2>
         
            <asp:Panel ID="pnlListaMedicos" runat="server" GroupingText="Listado de Medicos" Width="100%">


            <p>
                <asp:Label ID="lblBuscar" runat="server" Text="Buscar médico (legajo, DNI, nombre o apellido):"></asp:Label>
                &nbsp;
                <asp:TextBox ID="txtBuscar" runat="server" Width="180px"></asp:TextBox>
                &nbsp;
                <asp:Label ID="lblFiltroEspecialidad" runat="server" Text="Especialidad:"></asp:Label>
                <asp:DropDownList ID="ddlFiltroEspecialidad" runat="server">
                    <asp:ListItem Value="0">-- Todas --</asp:ListItem>
                </asp:DropDownList>
                &nbsp;
                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" />
                <asp:Button ID="btnMostrarTodos" runat="server" Text="Mostrar todos" OnClick="btnMostrarTodos_Click" />
                &nbsp;&nbsp;&nbsp;
                <asp:Button ID="btnNuevoMedico" runat="server" Text="Nuevo médico" OnClick="btnNuevoMedico_Click" />
            </p>

            <%-- Pauta 3: listado paginado con búsqueda y filtro --%>
            <asp:GridView ID="gvMedicos" runat="server" AutoGenerateColumns="False" AllowPaging="True"
                DataKeyNames="Legajo" OnPageIndexChanging="gvMedicos_PageIndexChanging"
                EmptyDataText="No se encontraron médicos." CellPadding="4" Width="100%" BackColor="White" BorderColor="#DEDFDE" BorderStyle="None" BorderWidth="1px" ForeColor="Black" GridLines="Vertical">
                <AlternatingRowStyle BackColor="White" />
                <Columns>
                    <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar" />
                    <asp:BoundField DataField="Legajo" HeaderText="LEGAJO" />
                    <asp:BoundField DataField="DNI" HeaderText="DNI" />
                    <asp:BoundField DataField="Medico" HeaderText="MÉDICO" />
                    <asp:BoundField DataField="Especialidad" HeaderText="ESPECIALIDAD" />
                    <asp:BoundField DataField="Telefono" HeaderText="TELÉFONO" />
                    <asp:BoundField DataField="Email" HeaderText="EMAIL" />
                </Columns>
                <PagerStyle BackColor="#F7F7DE" ForeColor="Black" HorizontalAlign="Right" />
                <RowStyle BackColor="#F7F7DE" />
                <SelectedRowStyle BackColor="#CE5D5A" Font-Bold="True" ForeColor="White" />
                <FooterStyle BackColor="#CCCC99" />
                <HeaderStyle BackColor="#6B696B" Font-Bold="True" ForeColor="White" />
                <SortedAscendingCellStyle BackColor="#FBFBF2" />
                <SortedAscendingHeaderStyle BackColor="#848384" />
                <SortedDescendingCellStyle BackColor="#EAEAD3" />
                <SortedDescendingHeaderStyle BackColor="#575357" />
            </asp:GridView>

            <p>
                <asp:Label ID="lblAcciones" runat="server" Text="ACCIONES SOBRE MÉDICOS"></asp:Label>
            </p>
            <p>
                <asp:Button ID="btnModificar" runat="server" Text="Modificar Médico" OnClick="btnModificar_Click" />
                &nbsp;&nbsp;
                <asp:Button ID="btnEliminar" runat="server" Text="Eliminar Médico" OnClick="btnEliminar_Click" />
            </p>
            <asp:Label ID="lblMensaje" runat="server" ForeColor="Red"></asp:Label>
        </asp:Panel>
        </div>
    
    </form>
</body>
</html>
