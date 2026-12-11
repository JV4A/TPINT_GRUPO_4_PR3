using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public class DaoUbicacion
    {
        private AccesoDatos datos = new AccesoDatos();

        public DataTable ObtenerProvincias()
        {
            string consulta = "SELECT IdProvincia, Descripcion FROM Provincias ORDER BY Descripcion";
            return datos.ObtenerTabla(consulta);
        }

        public DataTable ObtenerLocalidades(int idProvincia)
        {
            SqlCommand comando = new SqlCommand(
                "SELECT IdLocalidad, Descripcion FROM Localidades " +
                "WHERE IdProvincia = @IdProvincia ORDER BY Descripcion");
            comando.Parameters.AddWithValue("@IdProvincia", idProvincia);
            return datos.ObtenerTabla(comando);
        }
    }
}
