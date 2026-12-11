using System.Data;
using Datos;

namespace Negocio
{
    public class NegocioEspecialidad
    {
        private DaoEspecialidad dao = new DaoEspecialidad();

        public DataTable ObtenerEspecialidades()
        {
            return dao.ObtenerEspecialidades();
        }
    }
}
