using System;
using System.Collections.Generic;
using System.Text;

namespace Taller_algoritmos_modulares
{
    internal class Sistema_control_de_turnos_para_IPS
    { 
        string[] documentos = new string[30];
        string[] nombres = new string[30];
        int[] edades = new int[30];
        string[] tipos = new string[30];
        int[] prioridades = new int[30];

        int cantidadPacientes = 0;

        public void MenuIPS()
        {
            int opcion;

            do
            {
                Console.Clear();

                Console.WriteLine("===== SISTEMA IPS =====");
                Console.WriteLine("¿Qué tramite desea realizar?");
                Console.WriteLine("1. Registrar paciente");
                Console.WriteLine("2. Mostrar listado general");
                Console.WriteLine("3. Buscar paciente por documento");
                Console.WriteLine("4. Mostrar pacientes por tipo de atencion");
                Console.WriteLine("5. Paciente con mayor prioridad");
                Console.WriteLine("0. Volver al menu principal");

                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Clear();

                        if (cantidadPacientes >= 30)
                        {
                            Console.WriteLine("No hay cupos disponibles.");
                            break;
                        }

                        Console.WriteLine("=== REGISTRAR PACIENTE ===");

                        Console.Write("Documento: ");
                        documentos[cantidadPacientes] = Console.ReadLine();

                        Console.Write("Nombre completo: ");
                        nombres[cantidadPacientes] = Console.ReadLine();

                        Console.Write("Edad: ");
                        edades[cantidadPacientes] = int.Parse(Console.ReadLine());

                        int opcionTipo;

                        Console.WriteLine("\nTipo de atención:");
                        Console.WriteLine("1. Urgencias");
                        Console.WriteLine("2. Consulta General");
                        Console.WriteLine("3. Prioritaria");

                        Console.Write("Seleccione una opción: ");
                        opcionTipo = int.Parse(Console.ReadLine());

                        switch (opcionTipo)
                        {
                            case 1:
                                tipos[cantidadPacientes] = "Urgencias";
                                break;

                            case 2:
                                tipos[cantidadPacientes] = "Consulta General";
                                break;

                            case 3:
                                tipos[cantidadPacientes] = "Prioritaria";
                                break;

                            default:
                                tipos[cantidadPacientes] = "No definido";
                                break;
                        }

                        Console.Write("Nivel de prioridad (1 a 5): ");
                        prioridades[cantidadPacientes] = int.Parse(Console.ReadLine());

                        cantidadPacientes++;

                        Console.WriteLine("\nPaciente registrado correctamente.");

                        break;

                    case 2:
                        Console.Clear();

                        Console.WriteLine("=== LISTADO GENERAL DE PACIENTES ===");

                        if (cantidadPacientes == 0)
                        {
                            Console.WriteLine("No hay pacientes registrados.");
                            break;
                        }

                        for (int i = 0; i < cantidadPacientes; i++)
                        {
                            Console.WriteLine("\nPaciente #" + (i + 1));

                            Console.WriteLine("Documento: " + documentos[i]);
                            Console.WriteLine("Nombre: " + nombres[i]);
                            Console.WriteLine("Edad: " + edades[i]);
                            Console.WriteLine("Tipo de atención: " + tipos[i]);
                            Console.WriteLine("Nivel de prioridad: " + prioridades[i]);
                        }

                        break;

                    case 3:
                        Console.Clear();

                        Console.WriteLine("=== BUSCAR PACIENTE ===");

                        if (cantidadPacientes == 0)
                        {
                            Console.WriteLine("No hay pacientes registrados.");
                            break;
                        }

                        Console.Write("Ingrese el número de documento: ");
                        string documentoBuscar = Console.ReadLine();

                        bool encontrado = false;

                        for (int i = 0; i < cantidadPacientes; i++)
                        {
                            if (documentos[i] == documentoBuscar)
                            {
                                Console.WriteLine("\nPaciente encontrado:");

                                Console.WriteLine("Documento: " + documentos[i]);
                                Console.WriteLine("Nombre: " + nombres[i]);
                                Console.WriteLine("Edad: " + edades[i]);
                                Console.WriteLine("Tipo de atención: " + tipos[i]);
                                Console.WriteLine("Nivel de prioridad: " + prioridades[i]);

                                encontrado = true;
                                break;
                            }
                        }

                        if (encontrado == false)
                        {
                            Console.WriteLine("Paciente no encontrado.");
                        }

                        break;
                    case 4:
                        Console.Clear();

                        Console.WriteLine("=== PACIENTES POR TIPO DE ATENCIÓN ===");

                        if (cantidadPacientes == 0)
                        {
                            Console.WriteLine("No hay pacientes registrados.");
                            break;
                        }

                        int urgencias = 0;
                        int consultaGeneral = 0;
                        int prioritaria = 0;

                        for (int i = 0; i < cantidadPacientes; i++)
                        {
                            if (tipos[i] == "Urgencias")
                            {
                                urgencias++;
                            }
                            else if (tipos[i] == "Consulta General")
                            {
                                consultaGeneral++;
                            }
                            else if (tipos[i] == "Prioritaria")
                            {
                                prioritaria++;
                            }
                        }

                        Console.WriteLine("Urgencias: " + urgencias);
                        Console.WriteLine("Consulta General: " + consultaGeneral);
                        Console.WriteLine("Prioritaria: " + prioritaria);

                        break;

                    case 5:
                        Console.Clear();

                        Console.WriteLine("=== PACIENTE CON MAYOR PRIORIDAD ===");

                        if (cantidadPacientes == 0)
                        {
                            Console.WriteLine("No hay pacientes registrados.");
                            break;
                        }

                        int posicionMayor = 0;

                        for (int i = 1; i < cantidadPacientes; i++)
                        {
                            if (prioridades[i] > prioridades[posicionMayor])
                            {
                                posicionMayor = i;
                            }
                        }

                        Console.WriteLine("Documento: " + documentos[posicionMayor]);
                        Console.WriteLine("Nombre: " + nombres[posicionMayor]);
                        Console.WriteLine("Edad: " + edades[posicionMayor]);
                        Console.WriteLine("Tipo de atención: " + tipos[posicionMayor]);
                        Console.WriteLine("Nivel de prioridad: " + prioridades[posicionMayor]);

                        break;

                    case 0:
                        Console.WriteLine("Volviendo...");
                        break;

                    default:
                        Console.WriteLine("Opción inválida");
                        break;
                }

                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();

            } while (opcion != 0);
        }

        public void RegistrarPaciente()
        {
            Console.Clear();

            Console.WriteLine("=== REGISTRAR PACIENTE ===");
        }

        public void MostrarListado()
        {
            Console.Clear();

            Console.WriteLine("=== LISTADO GENERAL ===");
        }

        public void BuscarPaciente()
        {
            Console.Clear();

            Console.WriteLine("=== BUSCAR PACIENTE ===");
        }

        public void MostrarPacientesPorTipo()
        {
            Console.Clear();

            Console.WriteLine("=== PACIENTES POR TIPO ===");
        }

        public void MostrarMayorPrioridad()
        {
            Console.Clear();

            Console.WriteLine("=== PACIENTE CON MAYOR PRIORIDAD ===");
        }
    }

}

