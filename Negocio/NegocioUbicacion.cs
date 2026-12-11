using System.Data;
using Datos;

namespace Negocio
{
    public class NegocioUbicacion
    {
        private DaoUbicacion dao = new DaoUbicacion();

        public DataTable ObtenerProvincias()
        {
            return dao.ObtenerProvincias();
        }

        public DataTable ObtenerLocalidades(int idProvincia)
        {
            return dao.ObtenerLocalidades(idProvincia);
        }
    }
}
