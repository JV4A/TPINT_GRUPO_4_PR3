using Datos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Data;

namespace Negocio
{
    public class NegocioTurno
    {
        private DaoTurno daoTurno = new DaoTurno();
        private NegocioPaciente negocioPaciente = new NegocioPaciente();
        private NegocioHorarioMedico negocioHorario = new NegocioHorarioMedico();

        // Si no se elige fecha desde/hasta, se trae todo el rango
        public DataTable ObtenerTurnosMedico(int legajo, string buscar, string asistencia, string desde, string hasta)
        {
            DateTime fechaDesde = new DateTime(1900, 1, 1);
            DateTime fechaHasta = new DateTime(2100, 12, 31);

            if (desde != "")
            {
                fechaDesde = Convert.ToDateTime(desde);
            }
            if (hasta != "")
            {
                fechaHasta = Convert.ToDateTime(hasta);
            }

            return daoTurno.ObtenerTurnosMedico(legajo, buscar, asistencia, fechaDesde, fechaHasta);
        }
        public DataTable ObtenerTodosTurnos()
        {
            return daoTurno.ObtenerTodosTurnos();
        }
        
        public bool AsignarTurno(string dniPaciente, int legajo, DateTime fecha, TimeSpan hora, out string mensaje)
        {
            // out string para que el mensaje salga de la funcion sin problema 
            mensaje = string.Empty;
            
            if (fecha.Date < DateTime.Today)
            {
                mensaje = "No se pueden asignar turnos en fechas pasadas.";
                return false;
            }

            Paciente paciente = negocioPaciente.ObtenerPacientePorDni(dniPaciente.Trim());
            if (paciente == null)
            {
                mensaje = "No existe un paciente activo con DNI " + dniPaciente.Trim() + ".";
                return false;
            }

            // cargamos el int con el dia elegido para el turrno usando 1 ,2 3, 4... para cada dia de la semana
            int diaSemana = fecha.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)fecha.DayOfWeek;

            // guardamos los horarios del medico seleccionado en el ddl
            DataTable horarios = negocioHorario.ObtenerHorariosPorLegajo(legajo);
            bool DiaDeAtencion = false;

            //buscamos coincidencia del dia seleccionado para el turno 
            //y los horarios que tiene el medico
            foreach (DataRow fila in horarios.Rows)
            {
                int diaBD = Convert.ToInt32(fila["DiaSemana"]);
                TimeSpan horaInicio = (TimeSpan)fila["HoraInicio"];
                TimeSpan horaFin = (TimeSpan)fila["HoraFin"];

                if (diaBD == diaSemana && hora >= horaInicio && hora < horaFin)
                {
                    DiaDeAtencion = true;
                    break;
                }
            }

            if (!DiaDeAtencion)
            {
                //lista de dias de atencion 
                List<string> diasAtencion = new List<string>();

                foreach (DataRow fila in horarios.Rows)
                {
                    int diaBD = Convert.ToInt32(fila["DiaSemana"]);
                    TimeSpan horaInicio = (TimeSpan)fila["HoraInicio"];
                    TimeSpan horaFin = (TimeSpan)fila["HoraFin"];

                    string detalle = ObtenerNombreDia(diaBD) + " (" +
                                     horaInicio.ToString(@"hh\:mm") + " a " +
                                     horaFin.ToString(@"hh\:mm") + ")";
                    diasAtencion.Add(detalle);
                }

                if (diasAtencion.Count > 0)
                {
                    mensaje = "El medico no atiende en el dia o franja horaria seleccionada. " +
                              "Dias de atencion: " + string.Join(" - ", diasAtencion) + ".";
                }
                else
                {
                    mensaje = "El medico no atiende en el dia o franja horaria seleccionada y no tiene horarios cargados.";
                }
                    return false;
            }

            //verificamos si esta ocupado, buysncado en la BD 
            if (daoTurno.ExisteTurnoOcupado(legajo, fecha, hora))
            {
                mensaje = "El medico ya tiene un turno asignado en esa fecha y hora.";
                return false;
            }
            //guardamos el turno 
            int filas = daoTurno.InsertarTurno(paciente.IdPaciente, legajo, fecha, hora);
            if (filas > 0)
            {
                mensaje = "Turno cargado correctamente.";
                return true;
            }
            //error en la carga 
            mensaje = "No se pudo registrar el turno.";
            return false;
     
        }

        private string ObtenerNombreDia(int diaSemana)
        {
            switch (diaSemana)
            {
                case 1: return "Lunes";
                case 2: return "Martes";
                case 3: return "Miercoles";
                case 4: return "Jueves";
                case 5: return "Viernes";
                case 6: return "Sabado";
                case 7: return "Domingo";
                default: return "Dia " + diaSemana;
            }
        }

        // Informe de porcentaje de asistencias

        public DataTable ObtenerTotalesAsistencia(DateTime desde, DateTime hasta)
        {
            return daoTurno.ObtenerTotalesAsistencia(desde, hasta);
        }

        public DataTable ObtenerPacientesPorAsistencia(DateTime desde, DateTime hasta, string asistencia)
        {
            return daoTurno.ObtenerPacientesPorAsistencia(desde, hasta, asistencia);
        }

        public double CalcularPorcentaje(int cantidad, int total)
        {
            if (total == 0)
            {
                return 0;
            }
            return Math.Round(cantidad * 100.0 / total, 2);
        }
        // Informe medico con mas turnos
        public DataTable ObtenerMedicoConMasTurnos(DateTime desde, DateTime hasta)
        {
            return daoTurno.ObtenerMedicoConMasTurnos(desde, hasta);
        }

        public DataTable ObtenerDetalleTurnosMedicoPeriodo(int legajo, DateTime desde, DateTime hasta)
        {
            return daoTurno.ObtenerDetalleTurnosMedicoPeriodo(legajo, desde, hasta);
        }
        //registra asistencias
        public bool RegistrarAsistencia(int idTurno, DateTime fechaTurno, string asistencia, string observacion, out string mensaje)
        {
            mensaje = string.Empty;

            if (fechaTurno.Date > DateTime.Today)
            {
                mensaje = "No se puede registrar la asistencia de un turno que todavía no ocurrió.";
                return false;
            }

            if (asistencia == "P")
            {
                if (string.IsNullOrWhiteSpace(observacion))
                {
                    mensaje = "Debe ingresar una observacion de la consulta para marcar PRESENTE.";
                    return false;
                }
                observacion = observacion.Trim();
            }
            else
            {
                observacion = null;
            }

            int filasAfectadas = daoTurno.RegistrarAsistencia(idTurno, asistencia, observacion);
            if (filasAfectadas > 0)
            {
                mensaje = (asistencia == "P")
                    ? "Se registro el presente con su observacion correctamente."
                    : "Se registro el ausente correctamente.";
                return true;
            }
            mensaje = "No se pudo registrar la asistencia del turno.";
            return false;
        }
    }
}
    

