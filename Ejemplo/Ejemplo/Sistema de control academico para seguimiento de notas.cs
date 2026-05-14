using System;
using System.Collections.Generic;
using System.Text;

namespace Taller_algoritmos_modulares
{
    public class SistemaAcademico
    {

        const int MAX_ESTUDIANTES = 25;

        static string[] codigos = new string[MAX_ESTUDIANTES];
        static string[] nombres = new string[MAX_ESTUDIANTES];
        static double[,] notas = new double[MAX_ESTUDIANTES, 3];
        static double[] asistencia = new double[MAX_ESTUDIANTES];
        static double[] definitivas = new double[MAX_ESTUDIANTES];
        static string[] estados = new string[MAX_ESTUDIANTES];

        static int totalEstudiantes = 0;

        public void MenuAcademico()
        {
            int opcion;

            do
            {
                MostrarMenu();

                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        RegistrarEstudiante();
                        break;

                    case 2:
                        CalcularDefinitivas();
                        break;

                    case 3:
                        MostrarEstados();
                        break;

                    case 4:
                        MostrarPromedioGeneral();
                        break;

                    case 5:
                        MostrarMejorYPeor();
                        break;

                    case 6:
                        MostrarTodosEstudiantes();
                        break;

                    case 0:
                        Console.WriteLine("Volviendo...");
                        break;

                    default:
                        Console.WriteLine("Opción inválida");
                        break;
                }

                Console.ReadKey();

            } while (opcion != 0);
        }

        static void MostrarMenu()
        {
            Console.Clear();

            Console.WriteLine("===== SISTEMA ACADEMICO =====");
            Console.WriteLine("¿Qué tramite desea realizar?");
            Console.WriteLine("1. Registrar estudiante");
            Console.WriteLine("2. Calcular definitivas");
            Console.WriteLine("3. Ver estados");
            Console.WriteLine("4. Promedio general");
            Console.WriteLine("5. Mejor y peor promedio");
            Console.WriteLine("6. Listar estudiantes");
            Console.WriteLine("0. Volver al menu principal");
        }


        static void RegistrarEstudiante()
        {
            Console.Clear();

            if (totalEstudiantes >= MAX_ESTUDIANTES)
            {
                Console.WriteLine("No hay más cupos.");
                return;
            }

            Console.WriteLine("=== REGISTRAR ESTUDIANTE ===");

            Console.Write("Código: ");
            codigos[totalEstudiantes] = Console.ReadLine();

            Console.Write("Nombre: ");
            nombres[totalEstudiantes] = Console.ReadLine();

            for (int i = 0; i < 3; i++)
            {
                Console.Write("Nota " + (i + 1) + ": ");
                notas[totalEstudiantes, i] = double.Parse(Console.ReadLine());
            }

            Console.Write("Asistencia (%): ");
            asistencia[totalEstudiantes] = double.Parse(Console.ReadLine());

            totalEstudiantes++;

            Console.WriteLine("Estudiante registrado correctamente.");
        }

        static void CalcularDefinitivas()
        {
            Console.Clear();
            Console.WriteLine("=== CALCULAR DEFINITIVAS ===\n");

            if (totalEstudiantes == 0)
            {
                Console.WriteLine("No hay estudiantes registrados.");
                Console.ReadKey();
                return;
            }

            for (int i = 0; i < totalEstudiantes; i++)
            {
                // Calcular definitiva
                definitivas[i] = (notas[i, 0] * 0.30) + (notas[i, 1] * 0.30) + (notas[i, 2] * 0.40);

                // Determinar estado
                if (asistencia[i] < 70)
                {
                    estados[i] = "Reprueba";
                }
                else if (definitivas[i] >= 3.0 && asistencia[i] >= 75)
                {
                    estados[i] = "Aprobado";
                }
                else if ((definitivas[i] >= 2.5 && definitivas[i] < 3.0) || (asistencia[i] >= 70 && asistencia[i] < 75))
                {
                    estados[i] = "Habilita";
                }
                else
                {
                    estados[i] = "Reprueba";
                }

                // Mostrar CADA estudiante (DENTRO del bucle)
                Console.WriteLine($"Estudiante: {nombres[i]}");
                Console.WriteLine($"  Código: {codigos[i]}");
                Console.WriteLine($"  Notas: {notas[i, 0]:F1} - {notas[i, 1]:F1} - {notas[i, 2]:F1}");
                Console.WriteLine($"  Asistencia: {asistencia[i]}%");
                Console.WriteLine($"  Definitiva: {definitivas[i]:F2}");
                Console.WriteLine($"  Estado: {estados[i]}");
                Console.WriteLine("---");
            }

            Console.WriteLine($"\n✓ Definitivas calculadas para {totalEstudiantes} estudiante(s).");
            Console.ReadKey();
        }

        static void MostrarEstados()
        {
            Console.Clear();

            if (totalEstudiantes == 0)
            {
                Console.WriteLine("No hay estudiantes.");
                return;
            }

            Console.WriteLine("=== ESTADOS ACADEMICOS ===");

            for (int i = 0; i < totalEstudiantes; i++)
            {
                Console.WriteLine("----------------------------");
                Console.WriteLine("Código: " + codigos[i]);
                Console.WriteLine("Nombre: " + nombres[i]);
                Console.WriteLine("Definitiva: " + definitivas[i]);
                Console.WriteLine("Estado: " + estados[i]);
            }
        }

        static void MostrarPromedioGeneral()
        {
            Console.Clear();

            if (totalEstudiantes == 0)
            {
                Console.WriteLine("No hay estudiantes.");
                return;
            }

            double suma = 0;

            for (int i = 0; i < totalEstudiantes; i++)
            {
                suma += definitivas[i];
            }

            double promedio = suma / totalEstudiantes;

            Console.WriteLine("Promedio general: " + promedio);
        }

        static void MostrarMejorYPeor()
        {
            Console.Clear();

            if (totalEstudiantes == 0)
            {
                Console.WriteLine("No hay estudiantes.");
                return;
            }

            int mejor = 0;
            int peor = 0;

            for (int i = 1; i < totalEstudiantes; i++)
            {
                if (definitivas[i] > definitivas[mejor])
                {
                    mejor = i;
                }

                if (definitivas[i] < definitivas[peor])
                {
                    peor = i;
                }
            }

            Console.WriteLine("=== MEJOR PROMEDIO ===");
            Console.WriteLine("Nombre: " + nombres[mejor]);
            Console.WriteLine("Definitiva: " + definitivas[mejor]);

            Console.WriteLine();

            Console.WriteLine("=== PEOR PROMEDIO ===");
            Console.WriteLine("Nombre: " + nombres[peor]);
            Console.WriteLine("Definitiva: " + definitivas[peor]);
        }
        static void MostrarTodosEstudiantes()
        {
            Console.Clear();

            if (totalEstudiantes == 0)
            {
                Console.WriteLine("No hay estudiantes.");
                return;
            }

            Console.WriteLine("=== LISTADO DE ESTUDIANTES ===");

            for (int i = 0; i < totalEstudiantes; i++)
            {
                Console.WriteLine("----------------------------");
                Console.WriteLine("Código: " + codigos[i]);
                Console.WriteLine("Nombre: " + nombres[i]);
                Console.WriteLine("Nota 1: " + notas[i, 0]);
                Console.WriteLine("Nota 2: " + notas[i, 1]);
                Console.WriteLine("Nota 3: " + notas[i, 2]);
                Console.WriteLine("Asistencia: " + asistencia[i]);
                Console.WriteLine("Definitiva: " + definitivas[i]);
                Console.WriteLine("Estado: " + estados[i]);
            }
        }

    }
}
