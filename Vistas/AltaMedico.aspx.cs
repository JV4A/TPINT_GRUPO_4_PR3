using Entidades;
using Negocio;
using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace TP_INTEGRADOR_GRUPO_4
{
    public partial class AltaMedico : System.Web.UI.Page
    {
        private NegocioMedico negocioMedico = new NegocioMedico();
        private NegocioUsuario negocioUsuario = new NegocioUsuario();
        private NegocioHorarioMedico negocioHorario = new NegocioHorarioMedico();
        protected void Page_Load(object sender, EventArgs e)
        {
            // Controla usuario logueado y lo muestra
            Seguridad.VerificarAcceso(this, lblUsuarioLogueado, "A");

            if (!IsPostBack)
            {
                CargarListas();
                CargarHoras();
            }

            if (IsPostBack) lblMensaje.Text = string.Empty;
        }

        protected void btnAceptar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }


            try
            {
                if (negocioUsuario.ExisteNombreUsuario(txtUsuario.Text.Trim()))
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "El nombre de usuario ya existe. Elija otro";
                    return;
                }

                Medico nuevoMedico = new Medico();
                nuevoMedico.Dni = txtDNI.Text.Trim();
                nuevoMedico.Nombre = txtNombre.Text.Trim();
                nuevoMedico.Apellido = txtApellido.Text.Trim();
                nuevoMedico.Sexo = ddlSexo.SelectedValue;
                nuevoMedico.Nacionalidad = txtNacionalidad.Text.Trim();
                nuevoMedico.FechaNacimiento = Convert.ToDateTime(txtFechaNacimiento.Text);
                nuevoMedico.Direccion = txtDireccion.Text.Trim();
                nuevoMedico.IdLocalidad = Convert.ToInt32(ddlLocalidad.SelectedValue);
                nuevoMedico.Email = txtEmail.Text.Trim();
                nuevoMedico.Telefono = txtTelefono.Text.Trim();
                nuevoMedico.IdEspecialidad = Convert.ToInt32(ddlEspecialidad.SelectedValue);
                nuevoMedico.Estado = true;

                if (negocioMedico.AgregarMedico(nuevoMedico))
                {
                    int legajoAsignado = negocioMedico.ObtenerLegajoPorDni(nuevoMedico.Dni);

                    Usuario nuevoUsuario = new Usuario();
                    nuevoUsuario.NombreUsuario = txtUsuario.Text.Trim();
                    nuevoUsuario.Contrasenia = txtContrasenia.Text.Trim();
                    nuevoUsuario.Tipo = "M";
                    nuevoUsuario.Legajo = legajoAsignado;

                    negocioUsuario.AgregarUsuarioMedico(nuevoUsuario);

                    // guarda dias y horas de atencion marcadas
                    CheckBox[] dias = Dias();
                    DropDownList[] desde = HorasDesde();
                    DropDownList[] hasta = HorasHasta();
                    for (int i = 0; i < dias.Length; i++)
                    {
                        if (dias[i].Checked)
                        {
                            negocioHorario.AgregarHorario(legajoAsignado, i + 1,
                                Convert.ToInt32(desde[i].SelectedValue),
                                Convert.ToInt32(hasta[i].SelectedValue));
                        }
                    }

                    LimpiarCampos();
                    lblMensaje.ForeColor = System.Drawing.Color.Green;
                    lblMensaje.Text = "El medico fue registrado correctamente.";
                }
                else
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "No se pudo registrar: ya existe un médico con ese DNI.";
                }
            }
            catch (Exception)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Error al  guardar el medico.";
            }
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        // Limpiar los controles despues de agregar
        private void LimpiarCampos()
        {
            Limpiador.LimpiarCampos(txtDNI, txtNombre, txtApellido, ddlSexo, txtNacionalidad,
                txtFechaNacimiento, txtDireccion, ddlProvincia, txtEmail, txtTelefono,
                ddlEspecialidad, txtUsuario);
            Limpiador.LimpiarCampos(Dias());
            Limpiador.LimpiarCampos(HorasDesde());
            Limpiador.LimpiarCampos(HorasHasta());

            ddlLocalidad.Items.Clear();
            ddlLocalidad.Items.Insert(0, new ListItem("-- Seleccione --", "0"));
            lblMensaje.Text = "";
            txtDNI.Focus();
        }

        // ---------- Carga de listas desde la base (capa Negocio) ----------
        private void CargarListas()
        {
            try
            {
                NegocioEspecialidad negocioEspecialidad = new NegocioEspecialidad();
                ddlEspecialidad.DataSource = negocioEspecialidad.ObtenerEspecialidades();
                ddlEspecialidad.DataTextField = "Descripcion";
                ddlEspecialidad.DataValueField = "IdEspecialidad";
                ddlEspecialidad.DataBind();
                ddlEspecialidad.Items.Insert(0, new ListItem("-- Seleccione --", "0"));

                NegocioUbicacion negocioUbicacion = new NegocioUbicacion();
                ddlProvincia.DataSource = negocioUbicacion.ObtenerProvincias();
                ddlProvincia.DataTextField = "Descripcion";
                ddlProvincia.DataValueField = "IdProvincia";
                ddlProvincia.DataBind();
                ddlProvincia.Items.Insert(0, new ListItem("-- Seleccione --", "0"));
            }
            catch (Exception)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "No se pudieron cargar las listas desde la base de datos.";
            }
        }

        // Al elegir una provincia se cargan sus localidades
        protected void ddlProvincia_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlLocalidad.Items.Clear();
            if (ddlProvincia.SelectedValue != "0")
            {
                NegocioUbicacion negocioUbicacion = new NegocioUbicacion();
                ddlLocalidad.DataSource = negocioUbicacion.ObtenerLocalidades(Convert.ToInt32(ddlProvincia.SelectedValue));
                ddlLocalidad.DataTextField = "Descripcion";
                ddlLocalidad.DataValueField = "IdLocalidad";
                ddlLocalidad.DataBind();
            }
            ddlLocalidad.Items.Insert(0, new ListItem("-- Seleccione --", "0"));
        }

        // ---------- Días y horarios ----------
        private CheckBox[] Dias()
        {
            return new CheckBox[] { chkLunes, chkMartes, chkMiercoles, chkJueves, chkViernes, chkSabado };
        }

        private DropDownList[] HorasDesde()
        {
            return new DropDownList[] { ddlLunesDesde, ddlMartesDesde, ddlMiercolesDesde, ddlJuevesDesde, ddlViernesDesde, ddlSabadoDesde };
        }

        private DropDownList[] HorasHasta()
        {
            return new DropDownList[] { ddlLunesHasta, ddlMartesHasta, ddlMiercolesHasta, ddlJuevesHasta, ddlViernesHasta, ddlSabadoHasta };
        }

        // Horas en punto de 07:00 a 21:00 (los turnos duran 1 hora)
        private void CargarHoras()
        {
            DropDownList[] desde = HorasDesde();
            DropDownList[] hasta = HorasHasta();
            for (int i = 0; i < desde.Length; i++)
            {
                for (int hora = 7; hora <= 21; hora++)
                {
                    string texto = hora.ToString("00") + ":00";
                    if (hora < 21)
                    {
                        desde[i].Items.Add(new ListItem(texto, hora.ToString()));
                    }
                    if (hora > 7)
                    {
                        hasta[i].Items.Add(new ListItem(texto, hora.ToString()));
                    }
                }
            }
        }

        // Al menos un día marcado, y en cada día marcado la hora de fin mayor a la de inicio
        protected void cvHorarios_ServerValidate(object source, ServerValidateEventArgs args)
        {
            CheckBox[] dias = Dias();
            DropDownList[] desde = HorasDesde();
            DropDownList[] hasta = HorasHasta();
            bool algunDia = false;
            for (int i = 0; i < dias.Length; i++)
            {
                if (dias[i].Checked)
                {
                    algunDia = true;
                    if (Convert.ToInt32(hasta[i].SelectedValue) <= Convert.ToInt32(desde[i].SelectedValue))
                    {
                        args.IsValid = false;
                        return;
                    }
                }
            }
            args.IsValid = algunDia;
        }

        // La fecha de nacimiento no puede ser futura
        protected void cvFechaNacimiento_ServerValidate(object source, ServerValidateEventArgs args)
        {
            DateTime fecha;
            args.IsValid = DateTime.TryParse(args.Value, out fecha) && fecha <= DateTime.Today;
        }
    }
}