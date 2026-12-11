using Negocio;
using System;
using System.Drawing;
using System.Web.UI.WebControls;

namespace TP_INTEGRADOR_GRUPO_4
{
    public partial class ListadoPacientes : System.Web.UI.Page
    {
        private NegocioPaciente negocioPaciente = new NegocioPaciente();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Controla usuareo logueado y lo muestra
            Seguridad.VerificarAcceso(this, lblUsuarioLogueado, "A");

            if (!IsPostBack)
            {
                CargarGrilla();
            }
        }

        // Carga la grilla con los pacientes activos de la base
        // filtra por lo que haya en el recuadro
        private void CargarGrilla()
        {
            gvPacientes.DataSource = negocioPaciente.ObtenerPacientes(txtBuscarPaciente.Text, ddlFiltroSexo.SelectedValue);
            gvPacientes.DataBind();
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            gvPacientes.PageIndex = 0;
            gvPacientes.SelectedIndex = -1;
            CargarGrilla();
        }

        protected void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            Limpiador.LimpiarCampos(txtBuscarPaciente, ddlFiltroSexo);
            gvPacientes.PageIndex = 0;
            gvPacientes.SelectedIndex = -1;
            CargarGrilla();
        }

        // paginado de 10
        protected void gvPacientes_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvPacientes.PageIndex = e.NewPageIndex;
            gvPacientes.SelectedIndex = -1;
            CargarGrilla();
        }

        protected void btnAltaPaciente_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/AltaPaciente.aspx");
        }

        protected void gvPacientes_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {

            if (gvPacientes.SelectedIndex != -1)
            {
                int idPaciente = Convert.ToInt32(gvPacientes.SelectedDataKey.Value);
                Response.Redirect("~/ModificarPaciente.aspx?id=" + idPaciente);
            }
            else
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = "Seleccione un paciente de la lista.";
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            if (gvPacientes.SelectedIndex != -1)
            {
                int idPaciente = Convert.ToInt32(gvPacientes.SelectedDataKey.Value);
                Response.Redirect("~/EliminarPaciente.aspx?id=" + idPaciente);
            }
            else
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = "Seleccione un paciente de la lista.";
            }
        }
    }
}
