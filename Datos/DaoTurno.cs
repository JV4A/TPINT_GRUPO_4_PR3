using System;
using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public class DaoTurno
    {
        private AccesoDatos datos = new AccesoDatos();

        // Obtiene los turnos activos de un médico y los datos de sus pacientes
        public DataTable ObtenerTurnosMedico(int legajo, string buscar, string asistencia, DateTime desde, DateTime hasta)
        {
            SqlCommand comando = new SqlCommand(
                "SELECT T.IdTurno, T.Fecha, CONVERT(VARCHAR(5), T.Hora, 108) AS Hora, " +
                "P.Nombre + ' ' + P.Apellido AS Paciente, " +
                "CASE WHEN T.Asistencia = 'P' THEN 'Presente' " +
                "WHEN T.Asistencia = 'A' THEN 'Ausente' " +
                "ELSE 'Pendiente' END AS Asistencia, " +
                "T.Observacion " +
                "FROM Turnos T " +
                "INNER JOIN Pacientes P ON T.IdPaciente = P.IdPaciente " +
                "WHERE T.Legajo = @Legajo AND T.Estado = 1 " +
                "AND (@Buscar = '' OR P.Nombre LIKE '%' + @Buscar + '%' " +
                "OR P.Apellido LIKE '%' + @Buscar + '%') " +
                "AND (@Asistencia = '0' OR T.Asistencia = @Asistencia) " +
                "AND T.Fecha BETWEEN @Desde AND @Hasta " +
                "ORDER BY T.Fecha, T.Hora");

            comando.Parameters.AddWithValue("@Legajo", legajo);
            comando.Parameters.AddWithValue("@Buscar", buscar);
            comando.Parameters.AddWithValue("@Asistencia", asistencia);
            comando.Parameters.Add("@Desde", SqlDbType.Date).Value = desde.Date;
            comando.Parameters.Add("@Hasta", SqlDbType.Date).Value = hasta.Date;


            return datos.ObtenerTabla(comando);
        }
        public DataTable ObtenerTodosTurnos()
        {
            string consulta =
                "SELECT T.IdTurno, T.Legajo, " +
                "M.Apellido + ', ' + M.Nombre AS Medico, " +
                "T.IdPaciente, P.Apellido + ', ' + P.Nombre AS Paciente, " +
                "T.Fecha, CONVERT(VARCHAR(5), T.Hora, 108) AS Hora, " +
                "CASE WHEN T.Asistencia = 'P' THEN 'Presente' " +
                "WHEN T.Asistencia = 'A' THEN 'Ausente' " +
                "ELSE 'Pendiente' END AS Asistencia, " +
                "E.Descripcion AS Especialidad, " +
                "CASE WHEN T.Estado = 1 THEN 'Activo' ELSE 'Inactivo' END AS Estado " +
                "FROM Turnos T " +
                "INNER JOIN Medicos M ON T.Legajo = M.Legajo " +
                "INNER JOIN Especialidades E ON M.IdEspecialidad = E.IdEspecialidad " +
                "INNER JOIN Pacientes P ON T.IdPaciente = P.IdPaciente " +
                "ORDER BY T.Fecha DESC, T.Hora ASC";

            return datos.ObtenerTabla(consulta);
        }

        public bool ExisteTurnoOcupado(int legajo, DateTime fecha, TimeSpan hora)
        {
            SqlCommand comando = new SqlCommand(
                "SELECT IdTurno FROM Turnos " +
                "WHERE Legajo = @Legajo AND Fecha = @Fecha " +
                "AND Hora = @Hora AND Estado = 1");

            comando.Parameters.AddWithValue("@Legajo", legajo);
            comando.Parameters.Add("@Fecha", SqlDbType.Date).Value = fecha.Date;
            comando.Parameters.Add("@Hora", SqlDbType.Time).Value = hora;

            return datos.Existe(comando);
        }
        public int InsertarTurno(int idPaciente, int legajo, DateTime fecha, TimeSpan hora)
        {
            SqlCommand comando = new SqlCommand(
                "INSERT INTO Turnos (Legajo, IdPaciente, Fecha, Hora, Asistencia, Observacion, Estado) " +
                "VALUES (@Legajo, @IdPaciente, @Fecha, @Hora, NULL, NULL, 1)");

            comando.Parameters.AddWithValue("@Legajo", legajo);
            comando.Parameters.AddWithValue("@IdPaciente", idPaciente);
            comando.Parameters.Add("@Fecha", SqlDbType.Date).Value = fecha.Date;
            comando.Parameters.Add("@Hora", SqlDbType.Time).Value = hora;

            return datos.EjecutarComando(comando);
        }

        // Informe de porcentaje de asistencias
        public DataTable ObtenerTotalesAsistencia(DateTime desde, DateTime hasta)
        {
            SqlCommand comando = new SqlCommand(
                "SELECT COUNT(*) AS Total, " +
                "ISNULL(SUM(CASE WHEN Asistencia = 'P' THEN 1 ELSE 0 END), 0) AS Presentes, " +
                "ISNULL(SUM(CASE WHEN Asistencia = 'A' THEN 1 ELSE 0 END), 0) AS Ausentes " +
                "FROM Turnos " +
                "WHERE Estado = 1 AND Asistencia IS NOT NULL " +
                "AND Fecha BETWEEN @Desde AND @Hasta");
            comando.Parameters.AddWithValue("@Desde", desde);
            comando.Parameters.AddWithValue("@Hasta", hasta);
            return datos.ObtenerTabla(comando);
        }

        public DataTable ObtenerPacientesPorAsistencia(DateTime desde, DateTime hasta, string asistencia)
        {
            SqlCommand comando = new SqlCommand(
                "SELECT CONVERT(VARCHAR(10), T.Fecha, 103) AS Fecha, " +
                "CONVERT(VARCHAR(5), T.Hora, 108) AS Hora, " +
                "P.DNI AS DNI, " +
                "P.Apellido + ', ' + P.Nombre AS Paciente, " +
                "M.Apellido + ', ' + M.Nombre AS Medico, " +
                "E.Descripcion AS Especialidad " +
                "FROM Turnos T " +
                "INNER JOIN Pacientes P ON T.IdPaciente = P.IdPaciente " +
                "INNER JOIN Medicos M ON T.Legajo = M.Legajo " +
                "INNER JOIN Especialidades E ON M.IdEspecialidad = E.IdEspecialidad " +
                "WHERE T.Estado = 1 AND T.Asistencia = @Asistencia " +
                "AND T.Fecha BETWEEN @Desde AND @Hasta " +
                "ORDER BY T.Fecha, T.Hora");
            comando.Parameters.AddWithValue("@Desde", desde);
            comando.Parameters.AddWithValue("@Hasta", hasta);
            comando.Parameters.AddWithValue("@Asistencia", asistencia);
            return datos.ObtenerTabla(comando);
        }

        // Informe medico con mas turnos:
        public DataTable ObtenerMedicoConMasTurnos(DateTime desde, DateTime hasta)
        {
            SqlCommand comando = new SqlCommand(
                "SELECT TOP 1 M.Legajo, " +
                "M.Apellido + ', ' + M.Nombre AS NombreApellido, " +
                "E.Descripcion AS Especialidad, " +
                "COUNT(*) AS CantidadTurnos " +
                "FROM Turnos T " +
                "INNER JOIN Medicos M ON T.Legajo = M.Legajo " +
                "INNER JOIN Especialidades E ON M.IdEspecialidad = E.IdEspecialidad " +
                "WHERE T.Estado = 1 " +
                "AND T.Fecha BETWEEN @Desde AND @Hasta " +
                "GROUP BY M.Legajo, M.Apellido, M.Nombre, E.Descripcion " +
                "ORDER BY CantidadTurnos DESC, M.Apellido, M.Nombre");

            comando.Parameters.Add("@Desde", SqlDbType.Date).Value = desde.Date;
            comando.Parameters.Add("@Hasta", SqlDbType.Date).Value = hasta.Date;

            return datos.ObtenerTabla(comando);
        }

        public DataTable ObtenerDetalleTurnosMedicoPeriodo(int legajo, DateTime desde, DateTime hasta)
        {
            SqlCommand comando = new SqlCommand(
                "SELECT T.IdTurno, T.Fecha, " +
                "CONVERT(VARCHAR(5), T.Hora, 108) AS Hora, " +
                "P.Apellido + ', ' + P.Nombre AS Paciente, " +
                "CASE WHEN T.Asistencia = 'P' THEN 'Presente' " +
                "WHEN T.Asistencia = 'A' THEN 'Ausente' " +
                "ELSE 'Pendiente' END AS Asistencia " +
                "FROM Turnos T " +
                "INNER JOIN Pacientes P ON T.IdPaciente = P.IdPaciente " +
                "WHERE T.Legajo = @Legajo AND T.Estado = 1 " +
                "AND T.Fecha BETWEEN @Desde AND @Hasta " +
                "ORDER BY T.Fecha, T.Hora");

            comando.Parameters.AddWithValue("@Legajo", legajo);
            comando.Parameters.Add("@Desde", SqlDbType.Date).Value = desde.Date;
            comando.Parameters.Add("@Hasta", SqlDbType.Date).Value = hasta.Date;

            return datos.ObtenerTabla(comando);
        }

        public int RegistrarAsistencia(int idTurno, string asistencia, string observacion)
        {
            SqlCommand comando = new SqlCommand(
                "UPDATE Turnos SET Asistencia = @Asistencia, Observacion = @Observacion " +
                "WHERE IdTurno = @IdTurno AND Estado = 1");

            comando.Parameters.AddWithValue("@Asistencia", asistencia);

            if (string.IsNullOrWhiteSpace(observacion))
            {
                comando.Parameters.AddWithValue("@Observacion", DBNull.Value);
            }
            else
            {
                comando.Parameters.AddWithValue("@Observacion", observacion);
            }
            comando.Parameters.AddWithValue("@IdTurno", idTurno);

            return datos.EjecutarComando(comando);
        }
    }
}
