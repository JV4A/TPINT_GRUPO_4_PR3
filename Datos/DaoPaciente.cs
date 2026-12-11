using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades;

namespace Datos
{
    public class DaoPaciente
    {
        private AccesoDatos datos = new AccesoDatos();

        //Listado de pacientes activos, busqueda por DNI, nombre o apellido
        public DataTable ObtenerPacientes(string buscar, string sexo)
        {
            SqlCommand comando = new SqlCommand(
                "SELECT P.IdPaciente AS Id, P.DNI AS DNI, P.Nombre AS Nombre, P.Apellido AS Apellido, P.Sexo AS Sexo, " +
                "P.FechaNacimiento AS [Fecha de nacimiento], P.Telefono AS Telefono, P.Email AS Email " +
                "FROM Pacientes P WHERE P.Estado = 1 AND (@Buscar = '' OR P.DNI LIKE '%' + @Buscar + '%' " +
                "OR P.Nombre LIKE '%' + @Buscar + '%' OR P.Apellido LIKE '%' + @Buscar + '%') " +
                "AND (@Sexo = '0' OR P.Sexo = @Sexo) " +
                "ORDER BY P.Apellido, P.Nombre");
            comando.Parameters.AddWithValue("@Buscar", buscar);
            comando.Parameters.AddWithValue("@Sexo", sexo);
            return datos.ObtenerTabla(comando);
        }

        public bool ExisteDni(string dni)
        {
            SqlCommand comando = new SqlCommand(
                "SELECT IdPaciente FROM Pacientes WHERE DNI = @DNI");
            comando.Parameters.AddWithValue("@DNI", dni);
            return datos.Existe(comando);
        }

        public int InsertarPaciente(Paciente paciente)
        {
            SqlCommand comando = new SqlCommand(
                "INSERT INTO Pacientes (DNI, Nombre, Apellido, Sexo, Nacionalidad, FechaNacimiento, Direccion, IdLocalidad, Email, Telefono, Estado) " +
                "VALUES (@DNI, @Nombre, @Apellido, @Sexo, @Nacionalidad, @FechaNacimiento, @Direccion, @IdLocalidad, @Email, @Telefono, 1)");
            comando.Parameters.AddWithValue("@DNI", paciente.Dni);
            comando.Parameters.AddWithValue("@Nombre", paciente.Nombre);
            comando.Parameters.AddWithValue("@Apellido", paciente.Apellido);
            comando.Parameters.AddWithValue("@Sexo", paciente.Sexo);
            comando.Parameters.AddWithValue("@Nacionalidad", paciente.Nacionalidad);
            comando.Parameters.AddWithValue("@FechaNacimiento", paciente.FechaNacimiento);
            comando.Parameters.AddWithValue("@Direccion", paciente.Direccion);
            comando.Parameters.AddWithValue("@IdLocalidad", paciente.IdLocalidad);
            comando.Parameters.AddWithValue("@Email", paciente.Email);
            comando.Parameters.AddWithValue("@Telefono", paciente.Telefono);

            return datos.EjecutarComando(comando);
        }
        public int EliminarPaciente(int idPaciente)
        {
            SqlCommand comando = new SqlCommand(
                "UPDATE Pacientes SET Estado = 0 WHERE IdPaciente = @IdPaciente; " +
                "UPDATE Turnos SET Estado = 0 WHERE IdPaciente = @IdPaciente " +
                "AND Fecha >= CAST(GETDATE() AS DATE) AND Asistencia IS NULL");

            comando.Parameters.AddWithValue("@IdPaciente", idPaciente);

            return datos.EjecutarComando(comando);
        }

        //Busca un paciente activo por su ID y devuelve un objeto paciente. Si no existe devuelve NULL
        public Paciente ObtenerPacientePorId(int idPaciente) 
        {
            SqlCommand comando = new SqlCommand(
                "SELECT IdPaciente, DNI, Nombre, Apellido, Sexo, Nacionalidad, " +
                "FechaNacimiento, Direccion, IdLocalidad, Email, Telefono, Estado " +
                "FROM Pacientes WHERE IdPaciente = @IdPaciente AND Estado = 1");
            comando.Parameters.AddWithValue("@IdPaciente", idPaciente);

            DataTable tabla = datos.ObtenerTabla(comando);
            if (tabla.Rows.Count == 0)
            {
                return null;
            }
            
            DataRow fila = tabla.Rows[0];
            Paciente paciente = new Paciente();
            paciente.IdPaciente = Convert.ToInt32(fila["IdPaciente"]);
            paciente.Dni = fila["DNI"].ToString();
            paciente.Nombre = fila["Nombre"].ToString();
            paciente.Apellido = fila["Apellido"].ToString();
            paciente.Sexo = fila["Sexo"].ToString();
            paciente.Nacionalidad = fila["Nacionalidad"].ToString();
            paciente.FechaNacimiento = Convert.ToDateTime(fila["FechaNacimiento"]);
            paciente.Direccion = fila["Direccion"].ToString();
            paciente.IdLocalidad = Convert.ToInt32(fila["IdLocalidad"]);
            paciente.Email = fila["Email"].ToString();
            paciente.Telefono = fila["Telefono"].ToString();
            paciente.Estado = Convert.ToBoolean(fila["Estado"]);

            return paciente;
        }
        public Paciente ObtenerPacientePorDni(string dni)
        {
            SqlCommand comando = new SqlCommand(
                "SELECT IdPaciente, DNI, Nombre, Apellido, Sexo, Nacionalidad, " +
                "FechaNacimiento, Direccion, IdLocalidad, Email, Telefono, Estado " +
                "FROM Pacientes WHERE DNI = @DNI AND Estado = 1");
            comando.Parameters.AddWithValue("@DNI", dni);

            DataTable tabla = datos.ObtenerTabla(comando);
            if (tabla.Rows.Count == 0)
            {
                return null;
            }

            DataRow fila = tabla.Rows[0];
            Paciente paciente = new Paciente();
            paciente.IdPaciente = Convert.ToInt32(fila["IdPaciente"]);
            paciente.Dni = fila["DNI"].ToString();
            paciente.Nombre = fila["Nombre"].ToString();
            paciente.Apellido = fila["Apellido"].ToString();
            paciente.Sexo = fila["Sexo"].ToString();
            paciente.Nacionalidad = fila["Nacionalidad"].ToString();
            paciente.FechaNacimiento = Convert.ToDateTime(fila["FechaNacimiento"]);
            paciente.Direccion = fila["Direccion"].ToString();
            paciente.IdLocalidad = Convert.ToInt32(fila["IdLocalidad"]);
            paciente.Email = fila["Email"].ToString();
            paciente.Telefono = fila["Telefono"].ToString();
            paciente.Estado = Convert.ToBoolean(fila["Estado"]);

            return paciente;
        }

        //setteo de los campos de paciente, referenciado con el id
        public int ActualizarPaciente(Paciente paciente)
        {
            SqlCommand comando = new SqlCommand(
                "UPDATE Pacientes SET " +
                "Nombre = @Nombre, Apellido = @Apellido, Sexo = @Sexo, " +
                "Nacionalidad = @Nacionalidad, FechaNacimiento = @FechaNacimiento, " +
                "Direccion = @Direccion, IdLocalidad = @IdLocalidad, Email = @Email, " +
                "Telefono = @Telefono " +
                "WHERE IdPaciente = @IdPaciente");

            comando.Parameters.AddWithValue("@IdPaciente", paciente.IdPaciente);//para el where

            comando.Parameters.AddWithValue("@Nombre", paciente.Nombre);
            comando.Parameters.AddWithValue("@Apellido", paciente.Apellido);
            comando.Parameters.AddWithValue("@Sexo", paciente.Sexo);
            comando.Parameters.AddWithValue("@Nacionalidad", paciente.Nacionalidad);
            comando.Parameters.AddWithValue("@FechaNacimiento", paciente.FechaNacimiento);
            comando.Parameters.AddWithValue("@Direccion", paciente.Direccion);
            comando.Parameters.AddWithValue("@IdLocalidad", paciente.IdLocalidad);
            comando.Parameters.AddWithValue("@Email", paciente.Email);
            comando.Parameters.AddWithValue("@Telefono", paciente.Telefono);


            return datos.EjecutarComando(comando);
        }
    }
}
