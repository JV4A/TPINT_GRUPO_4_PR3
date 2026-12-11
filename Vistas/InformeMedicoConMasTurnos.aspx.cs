using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Negocio;

namespace TP_INTEGRADOR_GRUPO_4
{
    public partial class InformeMedicoConMasTurnos : System.Web.UI.Page
    {
        private NegocioTurno negocioTurno = new NegocioTurno();
        protected void Page_Load(object sender, EventArgs e)
        {
            // Controla usuareo logueado y lo muestra
            Seguridad.VerificarAcceso(this, lblUsuarioLogueado, "A");
        }

        protected void btnGenerar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }
            gvDetalleTurnos.PageIndex = 0;
            cargarDetalleTurnos();
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiador.LimpiarCampos(txtFechaDesde, txtFechaHasta);
            lblLegajo.Text = "-";
            lblNombreApellido.Text = "-";
            lblEspecialidad.Text = "-";
            lblCantidadTurnos.Text = "0";
            lblMensaje.Text = "";

            gvDetalleTurnos.PageIndex = 0;
            gvDetalleTurnos.DataSource = null;
            gvDetalleTurnos.DataBind();
        }
        private void cargarDetalleTurnos()
        {


            DateTime desde = DateTime.Parse(txtFechaDesde.Text + "-01");
            DateTime hasta = DateTime.Parse(txtFechaHasta.Text + "-01");
            hasta = hasta.AddMonths(1).AddDays(-1);

            DataTable tabla = negocioTurno.ObtenerMedicoConMasTurnos(desde, hasta);

            if (tabla.Rows.Count > 0)
            {
                int legajo = Convert.ToInt32(tabla.Rows[0]["Legajo"]);

                lblLegajo.Text = tabla.Rows[0]["Legajo"].ToString();
                lblNombreApellido.Text = tabla.Rows[0]["NombreApellido"].ToString();
                lblEspecialidad.Text = tabla.Rows[0]["Especialidad"].ToString();
                lblCantidadTurnos.Text = tabla.Rows[0]["CantidadTurnos"].ToString();

                DataTable detalle = negocioTurno.ObtenerDetalleTurnosMedicoPeriodo(legajo, desde, hasta);

                gvDetalleTurnos.DataSource = detalle;
                gvDetalleTurnos.DataBind();

                lblMensaje.Text = "";
            }
            else
            {
                lblLegajo.Text = "-";
                lblNombreApellido.Text = "-";
                lblEspecialidad.Text = "-";
                lblCantidadTurnos.Text = "0";

                gvDetalleTurnos.DataSource = null;
                gvDetalleTurnos.DataBind();

                lblMensaje.Text = "No se encontraron turnos para el período seleccionado.";
            }

        }
        protected void gvDetalleTurnos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvDetalleTurnos.PageIndex = e.NewPageIndex;
            cargarDetalleTurnos();
        }
    }
}