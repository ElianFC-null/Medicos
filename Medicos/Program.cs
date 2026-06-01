using Medicos.Modelos;
using Medicos.Servicios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medicos
{
    internal class Program
    {
        static GestorClinica gestorClinica = new GestorClinica();

        static ServicioNotificacionEmail servicioNotificacion =
            new ServicioNotificacionEmail();

        static GestorCitas gestorCitas =
            new GestorCitas(servicioNotificacion);

        static int contadorPacientes = 1;
        static int contadorMedicos = 1;
        static int contadorEspecialidades = 1;
        static int contadorCitas = 1;

        static void Main(string[] args)
        {
            int opcion;

            do
            {
                Console.Clear();

                Console.WriteLine("===== SISTEMA DE CITAS MEDICAS =====");
                Console.WriteLine("1. Registrar Paciente");
                Console.WriteLine("2. Registrar Medico");
                Console.WriteLine("3. Registrar Especialidad");
                Console.WriteLine("4. Agendar Cita");
                Console.WriteLine("5. Consultar Citas por Paciente");
                Console.WriteLine("6. Consultar Citas por Medico");
                Console.WriteLine("7. Cancelar Cita");
                Console.WriteLine("8. Reprogramar Cita");
                Console.WriteLine("0. Salir");

                Console.Write("\nSeleccione una opcion: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = -1;
                }

                try
                {
                    switch (opcion)
                    {
                        case 1:
                            RegistrarPaciente();
                            break;

                        case 2:
                            RegistrarMedico();
                            break;

                        case 3:
                            RegistrarEspecialidad();
                            break;

                        case 4:
                            AgendarCita();
                            break;

                        case 5:
                            ConsultarCitasPaciente();
                            break;

                        case 6:
                            ConsultarCitasMedico();
                            break;

                        case 7:
                            CancelarCita();
                            break;

                        case 8:
                            ReprogramarCita();
                            break;

                        case 0:
                            Console.WriteLine("Saliendo...");
                            break;

                        default:
                            Console.WriteLine("Opcion no valida.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("\nERROR: " + ex.Message);
                }

                if (opcion != 0)
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 0);
        }

        static void RegistrarPaciente()
        {
            Console.Clear();

            Console.WriteLine("=== REGISTRAR PACIENTE ===");

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Cedula: ");
            string cedula = Console.ReadLine();

            Console.Write("Telefono: ");
            string telefono = Console.ReadLine();

            Console.Write("Correo: ");
            string correo = Console.ReadLine();

            gestorClinica.RegistrarPaciente(
                contadorPacientes++,
                nombre,
                cedula,
                telefono,
                correo);

            Console.WriteLine("\nPaciente registrado correctamente.");
        }

        static void RegistrarMedico()
        {
            Console.Clear();

            Console.WriteLine("=== REGISTRAR MEDICO ===");

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Licencia Medica: ");
            string licencia = Console.ReadLine();

            gestorClinica.RegistrarMedico(
                contadorMedicos++,
                nombre,
                licencia);

            Console.WriteLine("\nMedico registrado correctamente.");
        }

        static void RegistrarEspecialidad()
        {
            Console.Clear();

            Console.WriteLine("=== REGISTRAR ESPECIALIDAD ===");

            Console.Write("Nombre Especialidad: ");
            string nombre = Console.ReadLine();

            gestorClinica.RegistrarEspecialidad(
                contadorEspecialidades++,
                nombre);

            Console.WriteLine("\nEspecialidad registrada correctamente.");
        }

        static void AgendarCita()
        {
            Console.Clear();

            Console.WriteLine("=== AGENDAR CITA ===");

            Console.Write("Id Paciente: ");
            int idPaciente = int.Parse(Console.ReadLine());

            Console.Write("Id Medico: ");
            int idMedico = int.Parse(Console.ReadLine());

            Console.Write("Fecha y Hora (dd/MM/yyyy HH:mm): ");
            DateTime fecha = DateTime.Parse(Console.ReadLine());

            Paciente paciente = gestorClinica.ObtenerPaciente(idPaciente);
            Medico medico = gestorClinica.ObtenerMedico(idMedico);

            if (paciente == null)
            {
                Console.WriteLine("Paciente no encontrado.");
                return;
            }

            if (medico == null)
            {
                Console.WriteLine("Medico no encontrado.");
                return;
            }

            gestorCitas.AgendarCita(
                contadorCitas++,
                paciente,
                medico,
                fecha);

            Console.WriteLine("\nCita agendada correctamente.");
        }

        static void ConsultarCitasPaciente()
        {
            Console.Clear();

            Console.WriteLine("=== CONSULTAR CITAS POR PACIENTE ===");

            Console.Write("Id Paciente: ");
            int idPaciente = int.Parse(Console.ReadLine());

            var citas = gestorCitas.ConsultarPorPaciente(idPaciente);

            foreach (var cita in citas)
            {
                Console.WriteLine(
                    $"Id:{cita.Id} | " +
                    $"Fecha:{cita.FechaHora} | " +
                    $"Medico:{cita.Medico.Nombre} | " +
                    $"Estado:{cita.Estado}");
            }
        }

        static void ConsultarCitasMedico()
        {
            Console.Clear();

            Console.WriteLine("=== CONSULTAR CITAS POR MEDICO ===");

            Console.Write("Id Medico: ");
            int idMedico = int.Parse(Console.ReadLine());

            var citas = gestorCitas.ConsultarPorMedico(idMedico);

            foreach (var cita in citas)
            {
                Console.WriteLine(
                    $"Id:{cita.Id} | " +
                    $"Fecha:{cita.FechaHora} | " +
                    $"Paciente:{cita.Paciente.Nombre} | " +
                    $"Estado:{cita.Estado}");
            }
        }

        static void CancelarCita()
        {
            Console.Clear();

            Console.WriteLine("=== CANCELAR CITA ===");

            Console.Write("Id Cita: ");
            int idCita = int.Parse(Console.ReadLine());

            gestorCitas.CancelarCita(idCita);

            Console.WriteLine("\nCita cancelada correctamente.");
        }

        static void ReprogramarCita()
        {
            Console.Clear();

            Console.WriteLine("=== REPROGRAMAR CITA ===");

            Console.Write("Id Cita: ");
            int idCita = int.Parse(Console.ReadLine());

            Console.Write("Nueva Fecha (dd/MM/yyyy HH:mm): ");
            DateTime nuevaFecha = DateTime.Parse(Console.ReadLine());

            gestorCitas.ReprogramarCita(idCita, nuevaFecha);

            Console.WriteLine("\nCita reprogramada correctamente.");
        }
    }
}

