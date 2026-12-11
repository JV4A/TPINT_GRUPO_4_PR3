using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace TP_INTEGRADOR_GRUPO_4
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Al entrar o Cerrar sesión se borra la sesión anterior
                Session.Clear();
            }
        }


        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            string nombreUsuario = txtboxNombreDeUsuario.Text.Trim();
            string contrasenia = txtboxContrasenia.Text.Trim();

            NegocioUsuario negocioUsuario = new NegocioUsuario();
            Usuario usuario = negocioUsuario.ObtenerUsuarioLogin(nombreUsuario, contrasenia);

            if (usuario != null)
            {
                Session["UsuarioLogueado"] = usuario;

                if (usuario.EsAdministrador())
                {
                    Response.Redirect("MenuAdministrador.aspx");
                }
                else
                {
                    //mandamos el legajo para poder identificar el medico
                    Session["Legajo"] = usuario.Legajo;
                    Response.Redirect("MenuMedico.aspx");
                }
            }

            else
            {

                lblMensajeError.Text = "Usuario o contrasena incorrectos.";
            }
        }
    }
}