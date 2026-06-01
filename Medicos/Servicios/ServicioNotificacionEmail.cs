using Medicos.Abstracciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medicos.Servicios
{
    public class ServicioNotificacionEmail : IServicioNotificacion
    {
        public void EnviarRecordatorio(string destinatario, string mensaje)
        {
            Console.WriteLine("\n===== NOTIFICACION =====");
            Console.WriteLine("Para: " + destinatario);
            Console.WriteLine("Mensaje: " + mensaje);
        }
    }
}
