using Datos;
using Entidades;
using System.Data;

namespace Negocio
{
    public class NegocioPaciente
    {
        private DaoPaciente daoPaciente = new DaoPaciente();

        // Devuelve los pacientes activos. Si buscar viene vacío, trae todos
        public DataTable ObtenerPacientes(string buscar, string sexo)
        {
            if (buscar == null)
            {
                buscar = "";
            }
            if (string.IsNullOrEmpty(sexo))
            {
                sexo = "0";
            }
            return daoPaciente.ObtenerPacientes(buscar.Trim(), sexo);
        }

        public bool AgregarPaciente(Paciente paciente)
        {
            if (daoPaciente.ExisteDni(paciente.Dni))
            {

                return false;
            }

            int filasAfectadas = daoPaciente.InsertarPaciente(paciente);
            if (filasAfectadas > 0)
            {

                return true;
            }

            return false;
        }
        public bool EliminarPaciente(int idPaciente)
        {
            int filasAfectadas = daoPaciente.EliminarPaciente(idPaciente);

            if (filasAfectadas > 0)
            {
                return true;
            }

            return false;
        }
        public Paciente ObtenerPacientePorId(int idPaciente)
        {
            return daoPaciente.ObtenerPacientePorId(idPaciente);
        }
        public Paciente ObtenerPacientePorDni(string dni)
        {
            if (string.IsNullOrWhiteSpace(dni))
            {
                return null;
            }
            return daoPaciente.ObtenerPacientePorDni(dni.Trim());
        }

        //devuelve true si se realizo la funcion actualizar para usar ne if
        public bool ModificarPaciente(Paciente paciente)
        {
            int filasAfectadas = daoPaciente.ActualizarPaciente(paciente);
            if(filasAfectadas > 0)
            {
                return true;
            }
            return false;
        }
    }
}