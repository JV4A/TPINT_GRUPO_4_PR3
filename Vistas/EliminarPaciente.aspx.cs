using System;
using Entidades;
using Negocio;

namespace TP_INTEGRADOR_GRUPO_4
{
    public partial class EliminarPaciente : System.Web.UI.Page
    {
        private NegocioPaciente negocioPaciente = new NegocioPaciente();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Controla usuareo logueado y lo muestra
            Seguridad.VerificarAcceso(this, lblUsuarioLogueado, "A");

            if (!IsPostBack)
            {
                CargarPaciente();
            }
        }

        // Trae el paciente con el id que viene por la URL desde el listado
        // y muestra su DNI, nombre y apellido antes de confirmar la baja
        private void CargarPaciente()
        {
            int idPaciente;
            if (!int.TryParse(Request.QueryString["id"], out idPaciente))
            {
                lblMensaje.Text = "No se seleccionó ningún paciente.";
                btnConfirmarEliminacion.Enabled = false;
                return;
            }

            Paciente paciente = negocioPaciente.ObtenerPacientePorId(idPaciente);
            if (paciente == null)
            {
                lblMensaje.Text = "El paciente no existe o ya fue dado de baja.";
                btnConfirmarEliminacion.Enabled = false;
                return;
            }

            txtDNI.Text = paciente.Dni;
            txtNombreApellido.Text = paciente.Nombre + " " + paciente.Apellido;
        }

        // Baja logica. El paciente pasa a Estado = 0
        protected void btnConfirmarEliminacion_Click(object sender, EventArgs e)
        {
            int idPaciente = Convert.ToInt32(Request.QueryString["id"]);

            if (negocioPaciente.EliminarPaciente(idPaciente))
            {
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = "El paciente fue dado de baja correctamente.";
                btnConfirmarEliminacion.Enabled = false;
            }
            else
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "No se pudo dar de baja al paciente.";
            }
        }
    }
}