using Entidades;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public class DaoMedico
    {
        private AccesoDatos datos = new AccesoDatos();

        public bool ExisteDni(string dni)
        {
            SqlCommand comando = new SqlCommand(
                "SELECT Legajo FROM Medicos WHERE DNI = @DNI");
            comando.Parameters.AddWithValue("@DNI", dni);
            return datos.Existe(comando);
        }

        public int InsertarMedicos(Medico medico)
        {
            SqlCommand comando = new SqlCommand(
                "INSERT INTO Medicos (DNI, Nombre, Apellido, Sexo, Nacionalidad, FechaNacimiento, Direccion, IdLocalidad, Email, Telefono, IdEspecialidad, Estado) " +
                "VALUES (@DNI, @Nombre, @Apellido, @Sexo, @Nacionalidad, @FechaNacimiento, @Direccion, @IdLocalidad, @Email, @Telefono, @IdEspecialidad, 1)");
            comando.Parameters.AddWithValue("@DNI", medico.Dni);
            comando.Parameters.AddWithValue("@Nombre", medico.Nombre);
            comando.Parameters.AddWithValue("@Apellido", medico.Apellido);
            comando.Parameters.AddWithValue("@Sexo", medico.Sexo);
            comando.Parameters.AddWithValue("@Nacionalidad", medico.Nacionalidad);
            comando.Parameters.AddWithValue("@FechaNacimiento", medico.FechaNacimiento);
            comando.Parameters.AddWithValue("@Direccion", medico.Direccion);
            comando.Parameters.AddWithValue("@IdLocalidad", medico.IdLocalidad);
            comando.Parameters.AddWithValue("@Email", medico.Email);
            comando.Parameters.AddWithValue("@Telefono", medico.Telefono);
            comando.Parameters.AddWithValue("@IdEspecialidad", medico.IdEspecialidad);

            return datos.EjecutarComando(comando);
        }


        // Listado de medicos activos con busqueda (legajo, DNI, nombre o apellido)
        // y filtro por especialidad, 0 = todas
        public DataTable ObtenerMedicos(string buscar, int idEspecialidad)
        {
            SqlCommand comando = new SqlCommand(
                "SELECT M.Legajo AS Legajo, M.DNI AS DNI, " +
                "M.Apellido + ', ' + M.Nombre AS Medico, " +
                "E.Descripcion AS Especialidad, M.Telefono AS Telefono, M.Email AS Email " +
                "FROM Medicos M INNER JOIN Especialidades E ON E.IdEspecialidad = M.IdEspecialidad " +
                "WHERE M.Estado = 1 " +
                "AND (@Buscar = '' OR CAST(M.Legajo AS VARCHAR(10)) LIKE '%' + @Buscar + '%' " +
                "OR M.DNI LIKE '%' + @Buscar + '%' OR M.Nombre LIKE '%' + @Buscar + '%' " +
                "OR M.Apellido LIKE '%' + @Buscar + '%') " +
                "AND (@IdEspecialidad = 0 OR M.IdEspecialidad = @IdEspecialidad) " +
                "ORDER BY M.Apellido, M.Nombre");
            comando.Parameters.AddWithValue("@Buscar", buscar);
            comando.Parameters.AddWithValue("@IdEspecialidad", idEspecialidad);
            return datos.ObtenerTabla(comando);
        }
        public int EliminarMedico(int legajo)
        {
            SqlCommand comando = new SqlCommand(
                "UPDATE Medicos SET Estado = 0 WHERE Legajo = @Legajo; " +
                "UPDATE Usuarios SET Estado = 0 WHERE Legajo = @Legajo; " +
                "UPDATE HorariosMedico SET Estado = 0 WHERE Legajo = @Legajo; " +
                "UPDATE Turnos SET Estado = 0 WHERE Legajo = @Legajo " +
                "AND Fecha >= CAST(GETDATE() AS DATE) AND Asistencia IS NULL"
                );

            comando.Parameters.AddWithValue("@Legajo", legajo);

            return datos.EjecutarComando(comando);
        }

        //Sirve para vincular al medico con su usuario
        public int ObtenerLegajoPorDni(string dni)
        {
            SqlCommand comando = new SqlCommand("SELECT Legajo FROM Medicos WHERE DNI = @DNI");
            comando.Parameters.AddWithValue("@DNI", dni);

            DataTable tabla = datos.ObtenerTabla(comando);
            if (tabla.Rows.Count > 0)
            {
                return Convert.ToInt32(tabla.Rows[0]["Legajo"]);
            }
            return 0;
        }

        // Trae toda la infomacion de un medico activo para la baja
        public DataTable ObtenerMedicoPorLegajo(int legajo)
        {
            SqlCommand comando = new SqlCommand(
                "SELECT M.Legajo AS Legajo, M.Nombre + ' ' + M.Apellido AS Medico, " +
                "E.Descripcion AS Especialidad " +
                "FROM Medicos M INNER JOIN Especialidades E ON E.IdEspecialidad = M.IdEspecialidad " +
                "WHERE M.Legajo = @Legajo AND M.Estado = 1");
            comando.Parameters.AddWithValue("@Legajo", legajo);
            return datos.ObtenerTabla(comando);
        }

        // Verifica que el DNI no se repita en otro médico distinto al que se está modificando.
        public bool ExisteDniEnOtroMedico(string dni, int legajo)
        {
            SqlCommand comando = new SqlCommand(
                "SELECT Legajo FROM Medicos WHERE DNI = @DNI AND Legajo != @Legajo");
            comando.Parameters.AddWithValue("@DNI", dni);
            comando.Parameters.AddWithValue("@Legajo", legajo);
            return datos.Existe(comando);
        }

        // modifica los datos del médico. El Legajo solo se usa para el WHERE.
        public int ModificarMedico(Medico medico)
        {
            SqlCommand comando = new SqlCommand(
                "UPDATE Medicos SET DNI = @DNI, Nombre = @Nombre, Apellido = @Apellido, Sexo = @Sexo, " +
                "Nacionalidad = @Nacionalidad, FechaNacimiento = @FechaNacimiento, Direccion = @Direccion, " +
                "IdLocalidad = @IdLocalidad, Email = @Email, Telefono = @Telefono, IdEspecialidad = @IdEspecialidad " +
                "WHERE Legajo = @Legajo");
            comando.Parameters.AddWithValue("@Legajo", medico.Legajo);
            comando.Parameters.AddWithValue("@DNI", medico.Dni);
            comando.Parameters.AddWithValue("@Nombre", medico.Nombre);
            comando.Parameters.AddWithValue("@Apellido", medico.Apellido);
            comando.Parameters.AddWithValue("@Sexo", medico.Sexo);
            comando.Parameters.AddWithValue("@Nacionalidad", medico.Nacionalidad);
            comando.Parameters.AddWithValue("@FechaNacimiento", medico.FechaNacimiento);
            comando.Parameters.AddWithValue("@Direccion", medico.Direccion);
            comando.Parameters.AddWithValue("@IdLocalidad", medico.IdLocalidad);
            comando.Parameters.AddWithValue("@Email", medico.Email);
            comando.Parameters.AddWithValue("@Telefono", medico.Telefono);
            comando.Parameters.AddWithValue("@IdEspecialidad", medico.IdEspecialidad);
            return datos.EjecutarComando(comando);
        }

        public Medico ObtenerObjectoPorLegajo(int legajo)
        {
            SqlCommand comando = new SqlCommand(
                "SELECT Legajo, DNI, Nombre, Apellido, Sexo, Nacionalidad, " +
                "FechaNacimiento, Direccion, IdLocalidad, Email, Telefono, IdEspecialidad, Estado " +
                "FROM Medicos WHERE Legajo = @Legajo AND Estado = 1");
            comando.Parameters.AddWithValue("@Legajo", legajo);

            DataTable tabla = datos.ObtenerTabla(comando);
            if (tabla.Rows.Count == 0)
                return null;

            DataRow fila = tabla.Rows[0];
            Medico medico = new Medico();
            medico.Legajo = Convert.ToInt32(fila["Legajo"]);
            medico.Dni = fila["DNI"].ToString();
            medico.Nombre = fila["Nombre"].ToString();
            medico.Apellido = fila["Apellido"].ToString();
            medico.Sexo = fila["Sexo"].ToString();
            medico.Nacionalidad = fila["Nacionalidad"].ToString();
            medico.FechaNacimiento = Convert.ToDateTime(fila["FechaNacimiento"]);
            medico.Direccion = fila["Direccion"].ToString();
            medico.IdLocalidad = Convert.ToInt32(fila["IdLocalidad"]);
            medico.Email = fila["Email"].ToString();
            medico.Telefono = fila["Telefono"].ToString();
            medico.IdEspecialidad = Convert.ToInt32(fila["IdEspecialidad"]);
            medico.Estado = Convert.ToBoolean(fila["Estado"]);
         
            return medico;
        }
        public DataTable ObtenerMedicosPorEspecialidad(int idEspecialidad)
        {
            SqlCommand comando = new SqlCommand(
                "SELECT Legajo, Apellido + ', ' + Nombre AS NombreCompleto " +
                "FROM Medicos " +
                "WHERE Estado = 1 AND IdEspecialidad = @IdEspecialidad " 
                );
            comando.Parameters.AddWithValue("@IdEspecialidad", idEspecialidad);
            return datos.ObtenerTabla(comando);
        }
    }
}
