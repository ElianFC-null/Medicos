using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medicos.Abstracciones
{
    public interface IServicioNotificacion
    {
        void EnviarRecordatorio(string destinatario, string mensaje);
    }
}
