using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public class AccesoDatos
    {
        // Ajustar el Data Source según la instancia de SQL Server de cada uno
        private const string CadenaConexion =
              "Data Source=.\\SQLEXPRESS;Initial Catalog=ClinicaTPINT;Integrated Security=True";

        public AccesoDatos()
        {
        }

        private SqlConnection ObtenerConexion()
        {
            SqlConnection conexion = new SqlConnection(CadenaConexion);
            conexion.Open();
            return conexion; 
        }

        // SELECT sin parámetros
        public DataTable ObtenerTabla(string consulta)
        {
            return ObtenerTabla(new SqlCommand(consulta));
        }

        // SELECT con parámetros
        public DataTable ObtenerTabla(SqlCommand comando)
        {
            DataTable tabla = new DataTable();
            using (SqlConnection conexion = ObtenerConexion())
            {
                comando.Connection = conexion;
                SqlDataAdapter adaptador = new SqlDataAdapter(comando);
                adaptador.Fill(tabla);
            }
            return tabla;
        }

        // INSERT, UPDATE o DELETE: devuelve la cantidad de filas afectadas
        public int EjecutarComando(SqlCommand comando)
        {
            using (SqlConnection conexion = ObtenerConexion())
            {
                comando.Connection = conexion;
                return comando.ExecuteNonQuery();
            }
        }

        // Devuelve true si la consulta trae al menos un registro
        public bool Existe(SqlCommand comando)
        {
            using (SqlConnection conexion = ObtenerConexion())
            {
                comando.Connection = conexion;
                SqlDataReader lector = comando.ExecuteReader();
                return lector.Read();
            }
        }
    }
}
