using Medicos.Abstracciones;
using Medicos.Modelos;
using Medicos.Validaciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medicos.Servicios
{
    public class GestorCitas
    {
        private readonly List<Cita> _citas = new List<Cita>();
        private readonly IServicioNotificacion _servicioNotificacion;

     
        public GestorCitas(IServicioNotificacion servicioNotificacion)
        {
            _servicioNotificacion = servicioNotificacion;
        }

        public Cita AgendarCita(int id, Paciente paciente, Medico medico, DateTime fechaHora)
        {
            ValidadorDatos.ValidarFechaFutura(fechaHora);
            ValidarDisponibilidadMedico(medico, fechaHora);

            var nuevaCita = new Cita { Id = id, Paciente = paciente, Medico = medico, FechaHora = fechaHora };
            _citas.Add(nuevaCita);

            _servicioNotificacion.EnviarRecordatorio(paciente.CorreoElectronico, "Su cita con el Dr. " + medico.Nombre + " ha sido agendada para el " + fechaHora + ".");

            return nuevaCita;
        }

        public void CancelarCita(int idCita)
        {
            var cita = _citas.FirstOrDefault(c => c.Id == idCita);

         
            if (cita == null)
            {
                throw new InvalidOperationException("La cita especificada no existe.");
            }

            cita.Estado = EstadoCita.Cancelada;
            _servicioNotificacion.EnviarRecordatorio(cita.Paciente.CorreoElectronico, "Su cita del " + cita.FechaHora + " ha sido CANCELADA.");
        }

        public void ReprogramarCita(int idCita, DateTime nuevaFechaHora)
        {
            ValidadorDatos.ValidarFechaFutura(nuevaFechaHora);

            var cita = _citas.FirstOrDefault(c => c.Id == idCita);

       
            if (cita == null)
            {
                throw new InvalidOperationException("La cita especificada no existe.");
            }

            ValidarDisponibilidadMedico(cita.Medico, nuevaFechaHora);

            cita.FechaHora = nuevaFechaHora;
            cita.Estado = EstadoCita.Reprogramada;

            _servicioNotificacion.EnviarRecordatorio(cita.Paciente.CorreoElectronico, "Su cita ha sido reprogramada para el " + nuevaFechaHora + ".");
        }

        public List<Cita> ConsultarPorPaciente(int idPaciente)
        {
            return _citas.Where(c => c.Paciente.Id == idPaciente).ToList();
        }

        public List<Cita> ConsultarPorMedico(int idMedico)
        {
            return _citas.Where(c => c.Medico.Id == idMedico).ToList();
        }

     
        private void ValidarDisponibilidadMedico(Medico medico, DateTime fechaHora)
        {
            bool estaOcupado = _citas.Any(c => c.Medico.Id == medico.Id && c.FechaHora == fechaHora && c.Estado != EstadoCita.Cancelada);
            if (estaOcupado)
            {
                throw new InvalidOperationException("El médico " + medico.Nombre + " ya tiene una cita agendada en la fecha y hora seleccionadas.");
            }
        }
    }
}
