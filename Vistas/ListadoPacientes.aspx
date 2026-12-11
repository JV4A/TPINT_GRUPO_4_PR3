<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ListadoPacientes.aspx.cs" Inherits="TP_INTEGRADOR_GRUPO_4.ListadoPacientes" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">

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

            <br />
        <asp:HyperLink ID="hlVolverMenu" runat="server" NavigateUrl="~/MenuAdministrador.aspx">&lt;&lt; Volver al menú</asp:HyperLink>
            <br />
            <br />
        <br />
        <asp:Label ID="Label1" runat="server" Text="GESTIÓN DE PACIENTES" Font-Bold="True"></asp:Label>
            <br />
            <br />
        <asp:Panel ID="pnlListadoPacientes" runat="server" GroupingText="Listado de pacientes" Width="100%">
                <p>
            <asp:Label ID="Label2" runat="server" Text="Buscar paciente (DNI, nombre o apellido):"></asp:Label>
            <asp:TextBox ID="txtBuscarPaciente" runat="server" Height="16px" style="margin-left: 18px" Width="180px"></asp:TextBox>
            &nbsp;&nbsp;
            <asp:Label ID="lblFiltroSexo" runat="server" Text="Sexo:"></asp:Label>
            &nbsp;
            <asp:DropDownList ID="ddlFiltroSexo" runat="server">
                <asp:ListItem Value="0">-- Todos --</asp:ListItem>
                <asp:ListItem Value="F">Femenino</asp:ListItem>
                <asp:ListItem Value="M">Masculino</asp:ListItem>
                <asp:ListItem Value="X">No binario</asp:ListItem>
            </asp:DropDownList>
            &nbsp;&nbsp;
            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" />
            <asp:Button ID="btnMostrarTodos" runat="server" Text="Mostrar todos" OnClick="btnMostrarTodos_Click" style="margin-left: 15px" Width="137px" />
            <asp:Button ID="btnAltaPaciente" runat="server" OnClick="btnAltaPaciente_Click" style="margin-left: 25px" Text="Nuevo paciente" Width="113px" />
         </p>
          <asp:GridView ID="gvPacientes" runat="server" OnSelectedIndexChanged="gvPacientes_SelectedIndexChanged" Width="100%" 
              AutoGenerateColumns="False" AllowPaging="True" DataKeyNames="Id" 
              OnPageIndexChanging="gvPacientes_PageIndexChanging" EmptyDataText="No se encontraron pacientes." 
              BackColor="White" BorderColor="#DEDFDE" BorderStyle="None" BorderWidth="1px" CellPadding="4" 
              Font-Underline="False" ForeColor="Black" HorizontalAlign="Center">
                <AlternatingRowStyle BackColor="White" />
                <Columns>
                    <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar" />
                    <asp:BoundField DataField="DNI" HeaderText="DNI" />
                    <asp:BoundField DataField="Nombre" HeaderText="NOMBRE" />
                    <asp:BoundField DataField="Apellido" HeaderText="APELLIDO" />
                    <asp:BoundField DataField="Sexo" HeaderText="SEXO" />
                    <asp:BoundField DataField="Fecha de nacimiento" HeaderText="FECHA DE NACIMIENTO" DataFormatString="{0:dd/MM/yyyy}" />
                    <asp:BoundField DataField="Telefono" HeaderText="TELEFONO" />
                    <asp:BoundField DataField="Email" HeaderText="EMAIL" />

                </Columns>
                <FooterStyle BackColor="#CCCC99" />
                <HeaderStyle BackColor="#6B696B" Font-Bold="True" ForeColor="White" />
                <PagerStyle BackColor="#F7F7DE" ForeColor="Black" HorizontalAlign="Right" />
                <RowStyle BackColor="#F7F7DE" />
                <SelectedRowStyle BackColor="#CE5D5A" Font-Bold="True" ForeColor="White" />
                <SortedAscendingCellStyle BackColor="#FBFBF2" />
                <SortedAscendingHeaderStyle BackColor="#848384" />
                <SortedDescendingCellStyle BackColor="#EAEAD3" />
                <SortedDescendingHeaderStyle BackColor="#575357" />
            </asp:GridView>
            <br />
        <p>
            <asp:Label ID="lblAcciones" runat="server" Text="ACCIONES SOBRE PACIENTES"></asp:Label>
        </p>
        <p>
            <asp:Button ID="btnModificar" runat="server" Text="Modificar Paciente" Width="137px" OnClick="btnModificar_Click" />
            <asp:Button ID="btnEliminar" runat="server" Height="26px" style="margin-left: 25px" Text="Eliminar Paciente" Width="148px" OnClick="btnEliminar_Click" />
        </p>
            <p>
                <asp:Label ID="lblMensaje" runat="server"></asp:Label>
            </p>
      </asp:Panel>
    </form>
</body>
</html>
