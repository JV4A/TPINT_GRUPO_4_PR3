<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AsignacionTurnos.aspx.cs" Inherits="TP_INTEGRADOR_GRUPO_4.AsignacionTurnos" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Asignación de Turnos - Clínica Médica</title>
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

            <h2>Asignación de Turnos</h2>

        <asp:Panel ID="pnlListadoTurnos" runat="server" GroupingText=" Turnos " Width="100%">
            
            <asp:GridView ID="gvTurnos" runat="server" AutoGenerateColumns="False" CellPadding="4" style="margin-right: 1px" AllowPaging="True" BackColor="White" BorderColor="#DEDFDE" BorderStyle="None" BorderWidth="1px" ForeColor="Black" GridLines="Vertical" OnPageIndexChanging="gvTurnos_PageIndexChanging">
                <AlternatingRowStyle BackColor="White" />
                <Columns>
                    <asp:BoundField DataField="IdTurno" HeaderText="N° Turno" />
                    <asp:BoundField DataField="Legajo" HeaderText="Legajo" />
                    <asp:BoundField DataField="Medico" HeaderText="Médico" />
                    <asp:BoundField DataField="IdPaciente" HeaderText="ID Paciente" />
                    <asp:BoundField DataField="Paciente" HeaderText="Paciente" />
                    <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
                    <asp:BoundField DataField="Hora" HeaderText="Hora" />
                    <asp:BoundField DataField="Asistencia" HeaderText="Asistencia" />
                    <asp:BoundField DataField="Especialidad" HeaderText="Especialidad" />
                    <asp:BoundField DataField="Estado" HeaderText="Estado" />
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
        </asp:Panel>
        </div>
        <div>
       
       <h2>Carga de Turnos</h2>
            
       <asp:Panel ID="pnlCargarT" runat="server" GroupingText="Datos del nuevo turno" Width="100%">

                DNI Paciente<br />
                <asp:TextBox ID="txtboxID" runat="server"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvpaciente" runat="server" ControlToValidate="txtboxID" 
                    ErrorMessage="Ingrese el DNI del paciente" ForeColor="Red" ValidationGroup="cargaturno" 
                    Display="Dynamic">*</asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="revpaciente" runat="server" ControlToValidate="txtboxID" 
                    ErrorMessage="El DNI debe tener 7 u 8 números" ForeColor="Red" ValidationGroup="cargaturno" 
                    ValidationExpression="^\d{7,8}$" Display="Dynamic">*</asp:RegularExpressionValidator>
                <br />
                Especialidad<br />
                <asp:DropDownList ID="ddlespecialidad" runat="server" Height="23px" Width="192px"
                    AutoPostBack="True" OnSelectedIndexChanged="ddlespecialidad_SelectedIndexChanged">
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="rfvespecialidad" runat="server" ControlToValidate="ddlespecialidad"
                    ErrorMessage="Seleccione una especialidad" ForeColor="Red" Display="Dynamic"
                    ValidationGroup="cargaturno" InitialValue="0">*</asp:RequiredFieldValidator>
                <br />

                Medico<br />
                <asp:DropDownList ID="ddlmedico" runat="server" Height="23px" Width="192px">
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="rfvmedico" runat="server" ControlToValidate="ddlmedico"
                    ErrorMessage="Seleccione un médico" ForeColor="Red" Display="Dynamic"
                    ValidationGroup="cargaturno" InitialValue="0">*</asp:RequiredFieldValidator>
                <br/>
                Fecha<br />
                <asp:TextBox ID="txtbfecha" runat="server" TextMode="Date"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvfecha" runat="server" ControlToValidate="txtbfecha"
                    ErrorMessage="Ingrese una fecha válida" ForeColor="Red" Display="Dynamic"
                    ValidationGroup="cargaturno">*</asp:RequiredFieldValidator>
                <br />
                horario<br />
                <asp:DropDownList ID="ddlhorario" runat="server"> 
                <asp:ListItem Text="Elegir horario" Value="0" />
                <asp:ListItem Text="07:00" Value="07:00" />
                <asp:ListItem Text="08:00" Value="08:00" />
                <asp:ListItem Text="09:00" Value="09:00" />
                <asp:ListItem Text="10:00" Value="10:00" />
                <asp:ListItem Text="11:00" Value="11:00" />
                <asp:ListItem Text="12:00" Value="12:00" />
                <asp:ListItem Text="13:00" Value="13:00" />
                <asp:ListItem Text="14:00" Value="14:00" />
                <asp:ListItem Text="15:00" Value="15:00" />
                <asp:ListItem Text="16:00" Value="16:00" />
                <asp:ListItem Text="17:00" Value="17:00" />
                <asp:ListItem Text="18:00" Value="18:00" />
                <asp:ListItem Text="19:00" Value="19:00" />
                <asp:ListItem Text="20:00" Value="20:00" />
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="rfvhorario" runat="server" ControlToValidate="ddlhorario"
                    ErrorMessage="Seleccione un horario" ForeColor="Red" Display="Dynamic"
                    InitialValue="0" ValidationGroup="cargaturno">*</asp:RequiredFieldValidator>
                <br />
                <br />
                <asp:Button ID="btnCargaturno" runat="server" Text="Cargar turno" ValidationGroup="cargaturno" OnClick="btnCargaturno_Click" />  <br />
                <br />
                <asp:ValidationSummary ID="vsCargaTurno" runat="server" ForeColor="Red"
                    HeaderText="Revise los siguientes datos:" ValidationGroup="cargaturno" />
                <asp:Label ID="lblcargado" runat="server" ForeColor="Green"></asp:Label> 
                <br />
                
            </asp:Panel>
            <br />
            </div>
    </form>
</body>
</html>