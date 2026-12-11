using System.Data;

namespace Datos
{
    public class DaoEspecialidad
    {
        private AccesoDatos datos = new AccesoDatos();

        public DataTable ObtenerEspecialidades()
        {
            string consulta = "SELECT IdEspecialidad, Descripcion FROM Especialidades ORDER BY Descripcion";
            return datos.ObtenerTabla(consulta);
        }
    }
}
