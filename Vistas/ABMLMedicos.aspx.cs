using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Negocio;

namespace TP_INTEGRADOR_GRUPO_4
{
    public partial class ABMLMedicos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Controla usuareo logueado y lo muestra
            Seguridad.VerificarAcceso(this, lblUsuarioLogueado, "A");

            if (!IsPostBack)
            {
                CargarFiltroEspecialidad();
                CargarGrilla();
            }
        }

        private void CargarFiltroEspecialidad()
        {
            try
            {
                NegocioEspecialidad negocioEspecialidad = new NegocioEspecialidad();
                ddlFiltroEspecialidad.DataSource = negocioEspecialidad.ObtenerEspecialidades();
                ddlFiltroEspecialidad.DataTextField = "Descripcion";
                ddlFiltroEspecialidad.DataValueField = "IdEspecialidad";
                ddlFiltroEspecialidad.DataBind();
                ddlFiltroEspecialidad.Items.Insert(0, new ListItem("-- Todas --", "0"));
            }
            catch (Exception)
            {
                lblMensaje.Text = "No se pudieron cargar las especialidades desde la base de datos.";
            }
        }

        private void CargarGrilla()
        {
            try
            {
                NegocioMedico negocioMedico = new NegocioMedico();
                gvMedicos.DataSource = negocioMedico.ObtenerMedicos(txtBuscar.Text,
                    Convert.ToInt32(ddlFiltroEspecialidad.SelectedValue));
                gvMedicos.DataBind();
            }
            catch (Exception)
            {
                lblMensaje.Text = "No se pudo cargar el listado de médicos desde la base de datos.";
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            gvMedicos.PageIndex = 0;
            gvMedicos.SelectedIndex = -1;
            CargarGrilla();
        }

        protected void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            Limpiador.LimpiarCampos(txtBuscar, ddlFiltroEspecialidad);
            gvMedicos.PageIndex = 0;
            gvMedicos.SelectedIndex = -1;
            CargarGrilla();
        }

        protected void gvMedicos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvMedicos.PageIndex = e.NewPageIndex;
            gvMedicos.SelectedIndex = -1;
            CargarGrilla();
        }

        protected void btnNuevoMedico_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/AltaMedico.aspx");
        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            if (gvMedicos.SelectedIndex == -1)
            {
                lblMensaje.Text = "Seleccione un médico de la lista.";
                return;
            }
            Response.Redirect("~/ModificarMedico.aspx?Legajo=" + gvMedicos.SelectedDataKey.Value.ToString());
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            if (gvMedicos.SelectedIndex == -1)
            {
                lblMensaje.Text = "Seleccione un médico de la lista.";
                return;
            }
            Response.Redirect("~/EliminarMedico.aspx?Legajo=" + gvMedicos.SelectedDataKey.Value.ToString());
        }
    }
}
