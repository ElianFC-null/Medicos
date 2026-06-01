using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medicos.Modelos
{
    public enum EstadoCita
    {   //Datos de un estado de cita
        Agendada,
        Cancelada,
        Reprogramada
    }

    public class Cita
    {
        public int Id { get; set; }
        public Paciente Paciente { get; set; } = null;
        public Medico Medico { get; set; } = null;
        public DateTime FechaHora { get; set; }
        public EstadoCita Estado { get; set; } = EstadoCita.Agendada;
    }
}
