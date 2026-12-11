<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="InformeMedicoConMasTurnos.aspx.cs" Inherits="TP_INTEGRADOR_GRUPO_4.InformeMedicoConMasTurnos" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Informe Médico con más Turnos - Clínica Médica</title>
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
            &nbsp;&nbsp;|&nbsp;&nbsp;
            <asp:HyperLink ID="hlPorcentajeAsistencias" runat="server" NavigateUrl="~/PorcentajeDeAsistencias.aspx">Informe de porcentaje de asistencias</asp:HyperLink>

            <h2>Médico con más turnos agendados</h2>
            <p>Seleccione el rango de meses para consultar el profesional con mayor cantidad de turnos asignados.</p>
            <asp:Panel ID="pnlFiltros" runat="server" GroupingText="Filtros de Período" Width="100%">
                <table>
                    <tr>
                        <td class="auto-style-etiqueta">Fecha Desde:</td>
                        <td><asp:TextBox ID="txtFechaDesde" runat="server" TextMode="Month" Width="200px"></asp:TextBox></td>
                        <td>
                            <asp:RequiredFieldValidator ID="rfvFechaDesde" runat="server" ControlToValidate="txtFechaDesde" ErrorMessage="Ingrese la fecha desde" ForeColor="Red" Display="Dynamic">*</asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style-etiqueta">Fecha Hasta:</td>
                        <td><asp:TextBox ID="txtFechaHasta" runat="server" TextMode="Month" Width="200px"></asp:TextBox></td>
                        <td>
                            <asp:RequiredFieldValidator ID="rfvFechaHasta" runat="server" ControlToValidate="txtFechaHasta" ErrorMessage="Ingrese la fecha hasta" ForeColor="Red" Display="Dynamic">*</asp:RequiredFieldValidator>
                            <asp:CompareValidator ID="cvFechas" runat="server" ControlToValidate="txtFechaHasta" ControlToCompare="txtFechaDesde" Operator="GreaterThanEqual" Type="String" ErrorMessage="La fecha hasta debe ser mayor o igual a la fecha desde" ForeColor="Red" Display="Dynamic">*</asp:CompareValidator>
                        </td>
                    </tr>
                </table>
                <br />
                <asp:Button ID="btnGenerar" runat="server" Text="Generar Informe" OnClick="btnGenerar_Click" />
                &nbsp;&nbsp;
                <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CausesValidation="False" OnClick="btnLimpiar_Click" />
                <br />
                <br />
                <asp:ValidationSummary ID="vsInformes" runat="server" ForeColor="Red" HeaderText="Revise los siguientes datos:" Width="849px" />
                <asp:Label ID="lblMensaje" runat="server" ForeColor="Red"></asp:Label>
            </asp:Panel>

            <br />
            <asp:Panel ID="pnlResultadoMedico" runat="server" GroupingText="Resultado del Período Seleccionado" Width="100%">
                <br />
                <table>
                    <tr>
                        <td class="auto-style-etiqueta">Legajo:</td>
                        <td><asp:Label ID="lblLegajo" runat="server" Text="-" Font-Bold="True"></asp:Label></td>
                    </tr>
                    <tr>
                        <td class="auto-style-etiqueta">Nombre y Apellido:</td>
                        <td><asp:Label ID="lblNombreApellido" runat="server" Text="-" Font-Bold="True"></asp:Label></td>
                    </tr>
                    <tr>
                        <td class="auto-style-etiqueta">Especialidad:</td>
                        <td><asp:Label ID="lblEspecialidad" runat="server" Text="-" Font-Bold="True"></asp:Label></td>
                    </tr>
                    <tr>
                        <td class="auto-style-etiqueta">Total de Turnos:</td>
                        <td><asp:Label ID="lblCantidadTurnos" runat="server" Text="0" Font-Bold="True" ForeColor="Green"></asp:Label></td>
                    </tr>
                </table>
                <br />
                <h3>Detalle de Turnos Agendados en el Período</h3>
                <asp:GridView ID="gvDetalleTurnos" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="Black" GridLines="Vertical" Width="100%" EmptyDataText="No hay registros para mostrar en el período." AllowPaging="True" BackColor="White" BorderColor="#DEDFDE" BorderStyle="None" BorderWidth="1px" OnPageIndexChanging="gvDetalleTurnos_PageIndexChanging">
                    <AlternatingRowStyle BackColor="White" />
                    <EditRowStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <FooterStyle BackColor="#CCCC99" />
                    <HeaderStyle BackColor="#6B696B" Font-Bold="True" ForeColor="White" />
                    <PagerStyle BackColor="#F7F7DE" ForeColor="Black" HorizontalAlign="Right" />
                    <RowStyle BackColor="#F7F7DE" />
                    <Columns>
                        <asp:BoundField DataField="IdTurno" HeaderText="N° TURNO" />
                        <asp:BoundField DataField="Fecha" HeaderText="FECHA" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:BoundField DataField="Hora" HeaderText="HORA" />
                        <asp:BoundField DataField="Paciente" HeaderText="PACIENTE" />
                        <asp:BoundField DataField="Asistencia" HeaderText="ASISTENCIA" />
                    </Columns>
                    <SelectedRowStyle BackColor="#CE5D5A" Font-Bold="True" ForeColor="White" />
                    <SortedAscendingCellStyle BackColor="#FBFBF2" />
                    <SortedAscendingHeaderStyle BackColor="#848384" HorizontalAlign="Center" />
                    <SortedDescendingCellStyle BackColor="#EAEAD3" />
                    <SortedDescendingHeaderStyle BackColor="#575357" />
                </asp:GridView>
                <br />
            </asp:Panel>
        </div>
    </form>
</body>
</html>
