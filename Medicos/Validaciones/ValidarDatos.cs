using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medicos.Validaciones
{
    public static class ValidadorDatos
    {
        public static void ValidarTextoObligatorio(string valor, string nombreCampo)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                throw new ArgumentException($"El campo '{nombreCampo}' es obligatorio y no puede estar vacío.");
            }
        }

        public static void ValidarFechaFutura(DateTime fecha)
        {
            if (fecha <= DateTime.Now)
            {
                throw new ArgumentException("La fecha y hora seleccionada debe ser en el futuro.");
            }
        }
    }
}
