using Datos;
using Entidades;
using System.Data;

namespace Negocio
{
    public class NegocioMedico
    {
        private DaoMedico dao = new DaoMedico();

        public bool AgregarMedico(Medico medico)
        {
            if (dao.ExisteDni(medico.Dni))
            {

                return false;
            }

            int filasAfectadas = dao.InsertarMedicos(medico);
            if (filasAfectadas > 0)
            {

                return true;
            }

            return false;
        }

        public DataTable ObtenerMedicos(string buscar, int idEspecialidad)
        {
            if (buscar == null)
            {
                buscar = "";
            }
            return dao.ObtenerMedicos(buscar.Trim(), idEspecialidad);
        }
        public bool EliminarMedico(int legajo)
        {
            int filasAfectadas = dao.EliminarMedico(legajo);

            if (filasAfectadas > 0)
            {
                return true;
            }

            return false;
        }

        public int ObtenerLegajoPorDni(string dni)
        {
            return dao.ObtenerLegajoPorDni(dni);
        }

        public DataTable ObtenerMedicoPorLegajo(int legajo)
        {
            return dao.ObtenerMedicoPorLegajo(legajo);
        }

        public bool ModificarMedico(Medico medico)
        {
            
            if (dao.ExisteDniEnOtroMedico(medico.Dni, medico.Legajo))
            {
                return false;
            }
            return dao.ModificarMedico(medico) > 0;
        }
        public Medico ObtenerObjectoPorLegajo(int legajo)
        {
            return dao.ObtenerObjectoPorLegajo(legajo);
        }
        public DataTable ObtenerMedicosPorEspecialidad(int idEspecialidad)
        {
            return dao.ObtenerMedicosPorEspecialidad(idEspecialidad);
        }
    }
}
