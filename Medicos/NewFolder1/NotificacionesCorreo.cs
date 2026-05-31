using Medicos.Abstracciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medicos.NewFolder1
{
    public class NotificacionCorreo : IServicioNotificacion
    {
        public void EnviarRecordatorio(string destinatario, string mensaje)
        {
            Console.WriteLine($"[CORREO] Enviando email a {destinatario}: {mensaje}");
        }
    }
}
