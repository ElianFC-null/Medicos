using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medicos.Modelos
{
    public class Medico
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string LicenciaMedica { get; set; } = string.Empty;
        public List<Especialidad> Especialidades { get; set; } = new List<Especialidad>();
    }
}
