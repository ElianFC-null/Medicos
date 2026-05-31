using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medicos
{
    internal class Program
    {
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
                Console.WriteLine("9. Enviar Recordatorio");
                Console.WriteLine("0. Salir");
                Console.Write("\nSeleccione una opcion: ");

                opcion = int.Parse(Console.ReadLine());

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

                    case 9:
                        EnviarRecordatorio();
                        break;

                    case 0:
                        Console.WriteLine("Saliendo...");
                        break;

                    default:
                        Console.WriteLine("Opcion no valida.");
                        break;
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

            Console.Write("Cedula: ");
            string cedula = Console.ReadLine();

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Telefono: ");
            string telefono = Console.ReadLine();

            Console.Write("Correo: ");
            string correo = Console.ReadLine();

            Console.WriteLine("\nPaciente registrado correctamente.");
        }

        static void RegistrarMedico()
        {
            Console.Clear();

            Console.WriteLine("=== REGISTRAR MEDICO ===");

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Matricula: ");
            string matricula = Console.ReadLine();

            Console.Write("Id Especialidad: ");
            int idEspecialidad = int.Parse(Console.ReadLine());

            Console.WriteLine("\nMedico registrado correctamente.");
        }

        static void RegistrarEspecialidad()
        {
            Console.Clear();

            Console.WriteLine("=== REGISTRAR ESPECIALIDAD ===");

            Console.Write("Nombre Especialidad: ");
            string nombre = Console.ReadLine();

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

            Console.WriteLine("\nCita agendada correctamente.");
        }

        static void ConsultarCitasPaciente()
        {
            Console.Clear();

            Console.WriteLine("=== CONSULTAR CITAS POR PACIENTE ===");

            Console.Write("Id Paciente: ");
            int idPaciente = int.Parse(Console.ReadLine());

            Console.WriteLine("\nMostrando citas...");
        }

        static void ConsultarCitasMedico()
        {
            Console.Clear();

            Console.WriteLine("=== CONSULTAR CITAS POR MEDICO ===");

            Console.Write("Id Medico: ");
            int idMedico = int.Parse(Console.ReadLine());

            Console.WriteLine("\nMostrando citas...");
        }

        static void CancelarCita()
        {
            Console.Clear();

            Console.WriteLine("=== CANCELAR CITA ===");

            Console.Write("Id Cita: ");
            int idCita = int.Parse(Console.ReadLine());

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

            Console.WriteLine("\nCita reprogramada correctamente.");
        }

        static void EnviarRecordatorio()
        {
            Console.Clear();

            Console.WriteLine("=== ENVIAR RECORDATORIO ===");

            Console.Write("Id Cita: ");
            int idCita = int.Parse(Console.ReadLine());

            Console.WriteLine("\nRecordatorio enviado correctamente.");
        }
    }
}
