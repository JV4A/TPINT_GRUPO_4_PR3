using Entidades;
using Negocio;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace TP_INTEGRADOR_GRUPO_4
{
    public partial class ModificarMedico : System.Web.UI.Page
    {
        private NegocioUsuario negocioUsuario = new NegocioUsuario();
        private NegocioHorarioMedico negocioHorario = new NegocioHorarioMedico();
        private NegocioMedico negocioMedico = new NegocioMedico();
        private NegocioUbicacion negocioUbicacion = new NegocioUbicacion();
        private NegocioEspecialidad negocioEspecialidad = new NegocioEspecialidad();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Controla usuario logueado y lo muestra
            Seguridad.VerificarAcceso(this, lblUsuarioLogueado, "A");

            if (!IsPostBack)
            {
                CargarListas();
                CargarHoras();
                //se carga, medico, usuario y horario medico(todo por el legajo)
                CargarMedicoPrevio();   
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }


            string nuevaContrasenia = txtContrasenia.Text.Trim();
            if (nuevaContrasenia != txtRepetirContrasenia.Text.Trim())
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Las contraseñas no coinciden.";
                return;
            }

            // Se controla el usuario ANTES de guardar, para no modificar el médico a medias
            int legajoMedico = Convert.ToInt32(txtLegajo.Text);
            if (negocioUsuario.ExisteNombreUsuarioEnOtro(txtUsuario.Text.Trim(), legajoMedico))
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "El nombre de usuario ya existe. Elija otro.";
                return;
            }

            Medico medico = new Medico();
            medico.Legajo = legajoMedico;
            medico.Dni = txtDNI.Text.Trim();
            medico.Nombre = txtNombre.Text.Trim();
            medico.Apellido = txtApellido.Text.Trim();
            medico.Sexo = ddlSexo.SelectedValue;
            medico.Nacionalidad = txtNacionalidad.Text.Trim();
            medico.FechaNacimiento = Convert.ToDateTime(txtFechaNacimiento.Text);
            medico.Direccion = txtDireccion.Text.Trim();
            medico.IdLocalidad = Convert.ToInt32(ddlLocalidad.SelectedValue);
            medico.Email = txtEmail.Text.Trim();
            medico.Telefono = txtTelefono.Text.Trim();
            medico.IdEspecialidad = Convert.ToInt32(ddlEspecialidad.SelectedValue);

            if (!negocioMedico.ModificarMedico(medico))
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "No se pudo modificar: el DNI ya pertenece a otro medico";
                return;
            }

            Usuario usuario = new Usuario();
            usuario.Legajo = medico.Legajo;
            usuario.NombreUsuario = txtUsuario.Text.Trim();

            if (nuevaContrasenia == "")
            {
                Usuario usuarioActual = negocioUsuario.ObtenerUsuarioPorLegajo(medico.Legajo);
                usuario.Contrasenia = usuarioActual.Contrasenia;
            }
            else
            {
                usuario.Contrasenia = nuevaContrasenia;
            }

            negocioHorario.EliminarHorariosPorLegajo(medico.Legajo);

            // guarda dias y horas de atencion marcadas
            CheckBox[] dias = Dias();
            DropDownList[] desde = HorasDesde();
            DropDownList[] hasta = HorasHasta();
            for (int i = 0; i < dias.Length; i++)
            {
                if (dias[i].Checked)
                {
                    negocioHorario.AgregarHorario(medico.Legajo, i + 1,
                        Convert.ToInt32(desde[i].SelectedValue),
                        Convert.ToInt32(hasta[i].SelectedValue));
                }
            }

            if (!negocioUsuario.ModificarUsuarioMedico(usuario))
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "No se pudo modificar el usuario.";
                return;
            }

            lblMensaje.ForeColor = System.Drawing.Color.Green;
            lblMensaje.Text = "Los datos del médico y su usuario se modificaron correctamente.";
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/ABMLMedicos.aspx");
        }

        private void CargarListas()
        {
            try
            {
                ddlEspecialidad.DataSource = negocioEspecialidad.ObtenerEspecialidades();
                ddlEspecialidad.DataTextField = "Descripcion";
                ddlEspecialidad.DataValueField = "IdEspecialidad";
                ddlEspecialidad.DataBind();
                ddlEspecialidad.Items.Insert(0, new ListItem("-- Seleccione --", "0"));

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
        private void CargarMedicoPrevio()
        {
            // Viene desde ABMLMedicos.aspx
            txtLegajo.Text = Request.QueryString["Legajo"];
            int legajo;
            if (int.TryParse(txtLegajo.Text, out legajo))
            {
                Usuario usuarioMedico = negocioUsuario.ObtenerUsuarioPorLegajo(legajo);
                if (usuarioMedico != null)
                {
                    txtUsuario.Text = usuarioMedico.NombreUsuario;
                }
                Medico medicoAnterior = negocioMedico.ObtenerObjectoPorLegajo(legajo);
                if (medicoAnterior == null)
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "el medico no existe o fue dado de baja.";
                    btnGuardar.Enabled = false;
                    return;
                }

                txtDNI.Text = medicoAnterior.Dni;
                txtNombre.Text = medicoAnterior.Nombre;
                txtApellido.Text = medicoAnterior.Apellido;
                ddlSexo.SelectedValue = medicoAnterior.Sexo;
                txtNacionalidad.Text = medicoAnterior.Nacionalidad;
                txtFechaNacimiento.Text = medicoAnterior.FechaNacimiento.ToString("yyyy-MM-dd");
                txtDireccion.Text = medicoAnterior.Direccion;
                txtEmail.Text = medicoAnterior.Email;
                txtTelefono.Text = medicoAnterior.Telefono;

                if (ddlSexo.Items.FindByValue(medicoAnterior.Sexo) != null)
                    ddlSexo.SelectedValue = medicoAnterior.Sexo;

                if (ddlEspecialidad.Items.FindByValue(medicoAnterior.IdEspecialidad.ToString()) != null)
                    ddlEspecialidad.SelectedValue = medicoAnterior.IdEspecialidad.ToString();

                CargarDDLlocalidadYprovin(medicoAnterior);
               
                //preCarga de horarios del medico 
                DataTable dtHorarios = negocioHorario.ObtenerHorariosPorLegajo(legajo);

                CheckBox[] dias = Dias();
                DropDownList[] desde = HorasDesde();
                DropDownList[] hasta = HorasHasta();

                foreach (DataRow fila in dtHorarios.Rows) // buscamos en el datatalble
                {
                    int diaSemana = Convert.ToInt32(fila["DiaSemana"]); // guardamos el dia de la semana
                    int indice = diaSemana - 1; // indice para guardar en el for

                    if (indice >= 0 && indice < dias.Length)
                    {
                        dias[indice].Checked = true;
                        //timeSpan es por el tipo de variable de SQL 
                        TimeSpan tsInicio = (TimeSpan)fila["HoraInicio"];
                        TimeSpan tsFin = (TimeSpan)fila["HoraFin"];

                        SeleccionarHora(desde[indice], tsInicio.Hours.ToString());
                        SeleccionarHora(hasta[indice], tsFin.Hours.ToString());
                    }
                }
            }
            else
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "no se selecciono ningun medico.";
                btnGuardar.Enabled = false;
                return;
            }
        }
        private void CargarDDLlocalidadYprovin(Medico medicoPrevio)
        {
            int idLocalidad = medicoPrevio.IdLocalidad;
            if (idLocalidad <= 0)
                return;

            DataTable provincias = negocioUbicacion.ObtenerProvincias();
            foreach (DataRow fila in provincias.Rows)
            {
                int idProv = Convert.ToInt32(fila["IdProvincia"]);
                DataTable localidades = negocioUbicacion.ObtenerLocalidades(idProv);

                foreach (DataRow loc in localidades.Rows)
                {
                    if (Convert.ToInt32(loc["IdLocalidad"]) == idLocalidad)
                    {
                        string idProvStr = idProv.ToString();
                        if (ddlProvincia.Items.FindByValue(idProvStr) != null)
                        {
                            ddlProvincia.ClearSelection();
                            ddlProvincia.Items.FindByValue(idProvStr).Selected = true;

                            ddlLocalidad.Items.Clear();
                            ddlLocalidad.DataSource = localidades;
                            ddlLocalidad.DataTextField = "Descripcion";
                            ddlLocalidad.DataValueField = "IdLocalidad";
                            ddlLocalidad.DataBind();
                            ddlLocalidad.Items.Insert(0, new ListItem("-- Seleccione --", "0"));

                            string idLocStr = idLocalidad.ToString();
                            if (ddlLocalidad.Items.FindByValue(idLocStr) != null)
                            {
                                ddlLocalidad.ClearSelection();
                                ddlLocalidad.Items.FindByValue(idLocStr).Selected = true;
                            }
                        }
                        return;
                    }
                }
            }
        }

        private void SeleccionarHora(DropDownList ddl, string valorHora)
        {
           //guardamos las horas en los ddl
            ListItem item = ddl.Items.FindByValue(valorHora);
            if (item != null)
            {
                ddl.ClearSelection();
                item.Selected = true;
            }
        }

        // La fecha de nacimiento no puede ser futura
        protected void cvFechaNacimiento_ServerValidate(object source, ServerValidateEventArgs args)
        {
            DateTime fecha;
            args.IsValid = DateTime.TryParse(args.Value, out fecha) && fecha <= DateTime.Today;
        }
    }
}
