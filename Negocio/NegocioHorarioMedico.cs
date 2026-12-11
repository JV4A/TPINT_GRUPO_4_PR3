using Datos;
using Entidades;
using System.Data;

namespace Negocio
{
    public class NegocioHorarioMedico
    {
        private DaoHorarioMedico dao = new DaoHorarioMedico();

        // Devuelve true si se guardó el horario del día
        public bool AgregarHorario(int legajo, int diaSemana, int horaInicio, int horaFin)
        {
            int filasAfectadas = dao.InsertarHorario(legajo, diaSemana, horaInicio, horaFin);

            return filasAfectadas > 0;
        }
        public DataTable ObtenerHorariosPorLegajo(int legajo)
        {
            return dao.ObtenerHorariosPorLegajo(legajo);
        }
        public bool EliminarHorariosPorLegajo(int legajo)
        {
            int filasAfectadas = dao.EliminarHorariosPorLegajo(legajo);
            return filasAfectadas > 0;
        }
    }
}
