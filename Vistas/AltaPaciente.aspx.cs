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
    public partial class AltaPaciente : System.Web.UI.Page
    {
        private NegocioPaciente negocioPaciente = new NegocioPaciente();
        private NegocioUbicacion negocioUbicacion = new NegocioUbicacion();
        protected void Page_Load(object sender, EventArgs e)
        {
            // Controla usuareo logueado y lo muestra
            Seguridad.VerificarAcceso(this, lblUsuarioLogueado, "A");

            if (!IsPostBack)
            {
                CargarProvincias();
            }
        }
        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        // limpiar los controles despues de agregar
        private void LimpiarCampos()
        {
            Limpiador.LimpiarCampos(txtDNI, txtNombre, txtApellido, ddlSexo, txtNacionalidad,
                txtFechaNacimiento, txtDireccion, ddlProvincia, txtEmail, txtTelefono);
            ddlLocalidad.Items.Clear();
            ddlLocalidad.Items.Insert(0, new ListItem("-- Seleccione --", "0"));
            lblMensaje.Text = "";
            txtDNI.Focus();
        }

        private void CargarProvincias()
        {
            try
            {
                ddlProvincia.DataSource = negocioUbicacion.ObtenerProvincias();
                ddlProvincia.DataTextField = "Descripcion";
                ddlProvincia.DataValueField = "IdProvincia";
                ddlProvincia.DataBind();
                ddlProvincia.Items.Insert(0, new ListItem("-- Seleccione --", "0"));
            }
            catch (Exception)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "No se pudieron cargar las provincias.";
            }
        }
        protected void btnAceptar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }


            try
            {
                Paciente nuevoPaciente = new Paciente();
                nuevoPaciente.Dni = txtDNI.Text.Trim();
                nuevoPaciente.Nombre = txtNombre.Text.Trim();
                nuevoPaciente.Apellido = txtApellido.Text.Trim();
                nuevoPaciente.Sexo = ddlSexo.SelectedValue;
                nuevoPaciente.Nacionalidad = txtNacionalidad.Text.Trim();
                nuevoPaciente.FechaNacimiento = Convert.ToDateTime(txtFechaNacimiento.Text);
                nuevoPaciente.Direccion = txtDireccion.Text.Trim();
                nuevoPaciente.IdLocalidad = Convert.ToInt32(ddlLocalidad.SelectedValue);
                nuevoPaciente.Email = txtEmail.Text.Trim();
                nuevoPaciente.Telefono = txtTelefono.Text.Trim();
                nuevoPaciente.Estado = true; 
                if (negocioPaciente.AgregarPaciente(nuevoPaciente))
                {
                    LimpiarCampos();
                    lblMensaje.ForeColor = System.Drawing.Color.Green;
                    lblMensaje.Text = "El paciente fue registrado correctamente.";
                }
                else
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "No se pudo registrar: ya existe un paciente con ese DNI.";
                }
            }
            catch (Exception)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Error al  guardar el paciente.";
            }
        }

        protected void ddlProvincia_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlLocalidad.Items.Clear();

            if (ddlProvincia.SelectedValue != "0")
            {
                try
                {
                    ddlLocalidad.DataSource = negocioUbicacion.ObtenerLocalidades(Convert.ToInt32(ddlProvincia.SelectedValue));
                    ddlLocalidad.DataTextField = "Descripcion";
                    ddlLocalidad.DataValueField = "IdLocalidad";
                    ddlLocalidad.DataBind();
                }
                catch (Exception)
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "No se pudieron cargar las localidades.";
                }
            }
            ddlLocalidad.Items.Insert(0, new ListItem("-- Seleccione --", "0"));
        }

        // La fecha de nacimiento no puede ser futura
        protected void cvFechaNacimiento_ServerValidate(object source, ServerValidateEventArgs args)
        {
            DateTime fecha;
            args.IsValid = DateTime.TryParse(args.Value, out fecha) && fecha <= DateTime.Today;
        }
    }
}
