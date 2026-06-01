using Medicos.Abstracciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medicos.NewFolder1
{
    public class NotificacionSms : IServicioNotificacion
    {
        public void EnviarRecordatorio(string destinatario, string mensaje)
        {
            Console.WriteLine($"[SMS] Enviando mensaje de texto al {destinatario}: {mensaje}");
        }
    }
}
