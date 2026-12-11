    using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DaoHorarioMedico
    {
        private AccesoDatos datos = new AccesoDatos();

        // Si ese dia ya estaba cargado lo actualiza y lo reactiva;
        // si no lo inserta
        public int InsertarHorario(int legajo, int diaSemana, int horaInicio, int horaFin)
        {
            SqlCommand comando = new SqlCommand(
                "IF EXISTS (SELECT 1 FROM HorariosMedico WHERE Legajo = @Legajo AND DiaSemana = @DiaSemana) " +
                "UPDATE HorariosMedico SET HoraInicio = @HoraInicio, HoraFin = @HoraFin, Estado = 1 " +
                "WHERE Legajo = @Legajo AND DiaSemana = @DiaSemana " +
                "ELSE " +
                "INSERT INTO HorariosMedico (Legajo, DiaSemana, HoraInicio, HoraFin, Estado) " +
                "VALUES (@Legajo, @DiaSemana, @HoraInicio, @HoraFin, 1)");
            comando.Parameters.AddWithValue("@Legajo", legajo);
            comando.Parameters.AddWithValue("@DiaSemana", diaSemana);
            comando.Parameters.AddWithValue("@HoraInicio", new TimeSpan(horaInicio, 0, 0));
            comando.Parameters.AddWithValue("@HoraFin", new TimeSpan(horaFin, 0, 0));

            return datos.EjecutarComando(comando);
        }
        //se nesecita para la precarga de datos 
        public DataTable ObtenerHorariosPorLegajo(int legajo)
        {
            SqlCommand comando = new SqlCommand(
                "SELECT DiaSemana, HoraInicio, HoraFin FROM HorariosMedico " +
                "WHERE Legajo = @Legajo AND Estado = 1 " +
                "ORDER BY DiaSemana");
            comando.Parameters.AddWithValue("@Legajo", legajo);

            return datos.ObtenerTabla(comando);
        }

        // horarios del medico, estado=0
        // En la modificacion se dan de baja y se vuelven a activar los dias marcados
        public int EliminarHorariosPorLegajo(int legajo)
        {
            SqlCommand comando = new SqlCommand(
                "UPDATE HorariosMedico SET Estado = 0 WHERE Legajo = @Legajo");
            comando.Parameters.AddWithValue("@Legajo", legajo);

            return datos.EjecutarComando(comando);
        }
    }
}