using Taller_algoritmos_modulares;

internal class Program
{
    private static void Main(string[] args)
    {
        bool continuar = true;

        while (continuar)
        {
            Console.Clear();
            Console.WriteLine("======= MENÚ PRINCIPAL DE ALGORITMOS MODULARES =======");
            Console.WriteLine(" Elija una opción");
            Console.WriteLine("1. Sistema Control de Turnos (IPS)");
            Console.WriteLine("2. Inventario de cafeteria Universitaria");
            Console.WriteLine("3. Control Académico para seguimiento de notas");
            Console.WriteLine("4. Salir");
            Console.WriteLine("==========================================");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Sistema_control_de_turnos_para_IPS ips = new Sistema_control_de_turnos_para_IPS();
                    ips.MenuIPS();
                    break;

                 case "2":
                    SistemaInventarios inventario = new SistemaInventarios();
                    inventario.MenuInventario();
                    break;

                case "3":
                    SistemaAcademico academico = new SistemaAcademico();
                    academico.MenuAcademico();  
                    break;

                case "4":
                    continuar = false;
                    Console.WriteLine("\n  ¡Gracias por usar el sistema!");
                    Console.WriteLine("  Hasta luego.\n");
                    break;

                default:
                    Console.WriteLine("\n  Opción no válida. Presione una tecla para continuar...");
                    Console.ReadKey();
                    break;

            }
        }
    }
}
