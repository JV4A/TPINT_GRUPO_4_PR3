using System;
using System.Data;
using Negocio;

namespace TP_INTEGRADOR_GRUPO_4
{
    public partial class EliminarMedico : System.Web.UI.Page  
    {
        NegocioMedico negMed = new NegocioMedico();
        protected void Page_Load(object sender, EventArgs e)
        {
            // Controla usuareo logueado y lo muestra
            Seguridad.VerificarAcceso(this, lblUsuarioLogueado, "A");

            if (!IsPostBack)
            {
                CargarMedico();
            }
        }

        // Viene de ABMLMedicos
        // Muestra todos los datos antes de confirmar la baja
        private void CargarMedico()
        {
            int legajo;
            if (!int.TryParse(Request.QueryString["Legajo"], out legajo))
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "No se seleccionó ningún médico.";
                btnConfirmar.Enabled = false;
                return;
            }

            DataTable tabla = negMed.ObtenerMedicoPorLegajo(legajo);
            if (tabla.Rows.Count == 0)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "El médico no existe o ya fue dado de baja.";
                btnConfirmar.Enabled = false;
                return;
            }

            txtLegajo.Text = tabla.Rows[0]["Legajo"].ToString();
            txtNombreApellido.Text = tabla.Rows[0]["Medico"].ToString();
            txtEspecialidad.Text = tabla.Rows[0]["Especialidad"].ToString();
        }

        protected void btnConfirmar_Click(object sender, EventArgs e)
        {
             int legajo = Convert.ToInt32(txtLegajo.Text);

            bool eliminado = negMed.EliminarMedico(legajo);

            if (eliminado)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = "El médico fue dado de baja correctamente.";
                btnConfirmar.Enabled = false;
            }
            else
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "No se pudo eliminar el médico.";
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/ABMLMedicos.aspx");
        }
    }
}