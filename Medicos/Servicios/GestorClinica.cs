using Medicos.Modelos;
using Medicos.Validaciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medicos.Servicios
{
    public class GestorClinica
    {
        
        private readonly List<Paciente> _pacientes = new List<Paciente>();
        private readonly List<Medico> _medicos = new List<Medico>();
        private readonly List<Especialidad> _especialidades = new List<Especialidad>();

        public Paciente RegistrarPaciente(int id, string nombre, string identificacion, string telefono, string correo)
        {
            ValidadorDatos.ValidarTextoObligatorio(nombre, nameof(nombre));
            ValidadorDatos.ValidarTextoObligatorio(identificacion, nameof(identificacion));
            ValidadorDatos.ValidarTextoObligatorio(correo, nameof(correo));

            var nuevoPaciente = new Paciente { Id = id, Nombre = nombre, Identificacion = identificacion, Telefono = telefono, CorreoElectronico = correo };
            _pacientes.Add(nuevoPaciente);
            return nuevoPaciente;
        }

        public Medico RegistrarMedico(int id, string nombre, string licencia)
        {
            ValidadorDatos.ValidarTextoObligatorio(nombre, nameof(nombre));
            ValidadorDatos.ValidarTextoObligatorio(licencia, nameof(licencia));

            var nuevoMedico = new Medico { Id = id, Nombre = nombre, LicenciaMedica = licencia };
            _medicos.Add(nuevoMedico);
            return nuevoMedico;
        }

        public Especialidad RegistrarEspecialidad(int id, string nombre)
        {
            ValidadorDatos.ValidarTextoObligatorio(nombre, nameof(nombre));

            var nuevaEspecialidad = new Especialidad { Id = id, Nombre = nombre };
            _especialidades.Add(nuevaEspecialidad);
            return nuevaEspecialidad;
        }

        public void AsignarMedicoAEspecialidad(Medico medico, Especialidad especialidad)
        {
            if (!medico.Especialidades.Contains(especialidad))
            {
                medico.Especialidades.Add(especialidad);
            }
        }

        public Paciente ObtenerPaciente(int id)
        {
            return _pacientes.FirstOrDefault(p => p.Id == id);
        }

        public Medico ObtenerMedico(int id)
        {
            return _medicos.FirstOrDefault(m => m.Id == id);
        }

        public Especialidad ObtenerEspecialidad(int id)
        {
            return _especialidades.FirstOrDefault(e => e.Id == id);
        }

        public List<Paciente> ObtenerPacientes()
        {
            return _pacientes;
        }

        public List<Medico> ObtenerMedicos()
        {
            return _medicos;
        }

        public List<Especialidad> ObtenerEspecialidades()
        {
            return _especialidades;
        }

    }
}
