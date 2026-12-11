using Negocio;
using System;
using System.Data;
using System.Drawing;
using System.Web.UI.WebControls;

namespace TP_INTEGRADOR_GRUPO_4
{
    public partial class AsignacionTurnos : System.Web.UI.Page
    {
        private NegocioTurno negocioTurno = new NegocioTurno();
        private NegocioEspecialidad negocioEspecialidad = new NegocioEspecialidad();
        private NegocioMedico negocioMedico = new NegocioMedico();
        protected void Page_Load(object sender, EventArgs e)
        {
            // Controla usuareo logueado y lo muestra
            Seguridad.VerificarAcceso(this, lblUsuarioLogueado, "A");

            if (!IsPostBack)
            {
                CargarEspecialidades();
                CargarMedicos(0);
                CargarTurnos();
            }
        }

        private void CargarTurnos()
        {
            gvTurnos.DataSource = negocioTurno.ObtenerTodosTurnos();
            gvTurnos.DataBind();
        }

        private void CargarEspecialidades()
        {
            ddlespecialidad.DataSource = negocioEspecialidad.ObtenerEspecialidades();
            ddlespecialidad.DataTextField = "Descripcion";
            ddlespecialidad.DataValueField = "IdEspecialidad";
            ddlespecialidad.DataBind();
            ddlespecialidad.Items.Insert(0, new ListItem("Elegir especialidad", "0"));
        }

        private void CargarMedicos(int idEspecialidad)
        {
            ddlmedico.Items.Clear();

            if (idEspecialidad > 0)
            {
                ddlmedico.DataSource = negocioMedico.ObtenerMedicosPorEspecialidad(idEspecialidad);
                ddlmedico.DataTextField = "NombreCompleto";
                ddlmedico.DataValueField = "Legajo";
                ddlmedico.DataBind();
            }

            ddlmedico.Items.Insert(0, new ListItem("Elegir medico", "0"));
        }

        protected void ddlespecialidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idEspecialidad = Convert.ToInt32(ddlespecialidad.SelectedValue);
            CargarMedicos(idEspecialidad);
        }

        protected void btnCargaturno_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }
            string dniPaciente = txtboxID.Text.Trim();
            //bandera para validaciones
            bool TodoOk = true;

            if (string.IsNullOrEmpty(dniPaciente) || !long.TryParse(dniPaciente, out _))
            {
                TodoOk = false;
                lblcargado.Text = "Error: DNI de paciente invalido";
                lblcargado.ForeColor = Color.Red;
                return;
            }
            int idEspecialidad;
            if (!int.TryParse(ddlespecialidad.SelectedValue, out idEspecialidad) || idEspecialidad <= 0)
            {
                TodoOk = false;
                lblcargado.Text = "Error: Especialidad invalida";
                lblcargado.ForeColor = Color.Red;
                return;

            }

            int legajo;
            if (!int.TryParse(ddlmedico.SelectedValue, out legajo) || legajo <= 0)
            {
                TodoOk = false;
                lblcargado.Text = "Error: Medico invalido";
                lblcargado.ForeColor = Color.Red;
                return;
            }

            DateTime fecha;
            if (!DateTime.TryParse(txtbfecha.Text, out fecha))
            {
                TodoOk = false;
                lblcargado.Text = "Error: Fecha invalida";
                lblcargado.ForeColor = Color.Red;
                return;
            }

            TimeSpan hora;
            if (!TimeSpan.TryParse(ddlhorario.SelectedValue, out hora))
            {
                TodoOk = false;
                lblcargado.Text = "Error: Hora invalida";
                lblcargado.ForeColor = Color.Red;
                return;
            }

            string mensaje;
            TodoOk = negocioTurno.AsignarTurno(dniPaciente, legajo, fecha, hora, out mensaje);
            lblcargado.Text = mensaje;

            //si esta todo ok se guarda 
            if (TodoOk)
            {
                lblcargado.ForeColor = Color.Green;
                CargarTurnos();
                LimpiarCampos();

            }
            else { lblcargado.ForeColor = Color.Red; }
        }

        private void LimpiarCampos()
        {
            Limpiador.LimpiarCampos(txtboxID, ddlespecialidad, txtbfecha, ddlhorario);
            CargarMedicos(0);
        }

        protected void gvTurnos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTurnos.PageIndex = e.NewPageIndex;
            CargarTurnos();
        }
    }
}