<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="TP_INTEGRADOR_GRUPO_4.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Iniciar Sesión - Clínica Médica</title>
    <style type="text/css">
        * {
            box-sizing: border-box;
        }

        body {
            margin: 0;
            font-family: Arial, sans-serif;
            background-color: #f4f6f9;
        }

        .encabezado {
            width: 100%;
            padding: 12px 24px;
            background-color: #ffffff;
            border-bottom: 1px solid #dcdcdc;
        }

        .contenedor-login {
            min-height: calc(100vh - 50px);
            display: flex;
            justify-content: center;
            align-items: center;
            padding: 20px;
        }

        .tarjeta-login {
            width: 100%;
            max-width: 360px;
            background-color: #ffffff;
            border: 1px solid #dcdcdc;
            border-radius: 6px;
            padding: 28px 24px;
            display: flex;
            flex-direction: column;
            align-items: center;
            text-align: center;
            gap: 10px;
        }

        .grupo-campo {
            width: 100%;
            display: flex;
            flex-direction: column;
            align-items: center;
            gap: 5px;
            margin-top: 4px;
        }

        .input-control {
            width: 100%;
            max-width: 240px;
            padding: 6px 8px;
        }

        .btn-ingresar {
            margin-top: 8px;
            padding: 8px 16px;
            cursor: pointer;
        }

        .mensaje-error {
            margin-top: 6px;
            display: block;
            font-size: 14px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="encabezado">
            <asp:Label ID="lblEncabezado" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="#666666" Text="CLINICA MEDICA UTN - FRGP"></asp:Label>
        </div>

        <div class="contenedor-login" >
            <div class="tarjeta-login">
                <asp:Label ID="lblIniciarsesion" runat="server" Font-Bold="True" Text="INICIAR SESION"></asp:Label>
                <asp:Label ID="Label1" runat="server" Font-Size="Smaller" ForeColor="#999999" Text="Acceso para administradores y Medicos"></asp:Label>

                <div class="grupo-campo">
                    <asp:Label ID="lblnombreusuario" runat="server" Text="Nombre de Usuario:"></asp:Label>
                    <asp:TextBox ID="txtboxNombreDeUsuario" runat="server" CssClass="input-control"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvUsuario" runat="server" ControlToValidate="txtboxNombreDeUsuario" 
                        ErrorMessage="Ingrese el nombre de usuario" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                </div>

                <div class="grupo-campo">
                    <asp:Label ID="lblcontrasenia" runat="server" Text="Contraseña:"></asp:Label>
                    <asp:TextBox ID="txtboxContrasenia" runat="server" TextMode="Password" CssClass="input-control"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvContrasenia" runat="server" ControlToValidate="txtboxContrasenia" 
                        ErrorMessage="Ingrese la contraseña" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                </div>
                <asp:Button ID="btnIngresar" runat="server" Text="INGRESAR AL SISTEMA" CssClass="btn-ingresar" OnClick="btnIngresar_Click" />
                <asp:Label ID="lblMensajeError" runat="server" Text="" ForeColor="Red" CssClass="mensaje-error"></asp:Label>
            </div>
        </div>
    </form>
</body>
</html>