using System;
using System.Collections.Generic;
using System.Text;

namespace Taller_algoritmos_modulares
{
    internal class SistemaInventarios
    {
        static string[] codigos = new string[20];
        static string[] nombres = new string[20];
        static double[] precios = new double[20];
        static int[] cantidades = new int[20];
        static string[] categorias = new string[20];

        static int cantidadProductos = 0;
        static double totalVendido = 0;

        public void MenuInventario()
        {
            int opcion;

            do
            {
                Console.Clear();

                Console.WriteLine("========= SISTEMA DE INVENTARIO =============");
                Console.WriteLine("¿Qué tramite desea realizar?");
                Console.WriteLine("1. Registrar productos");
                Console.WriteLine("2. Realizar venta");
                Console.WriteLine("3. Actualizar inventario");  
                Console.WriteLine("4. Mostrar productos agotados"); 
                Console.WriteLine("5. Mostrar total vendidos");       
                Console.WriteLine("0. Volver al menú principal");
                Console.WriteLine("===========================================");
                Console.Write("Seleccione una opción: ");

                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        RegistrarProducto();
                        break;

                    case 2:
                        RealizarVenta();
                        break;

                    case 3:
                        ActualizarInventario();  
                        break;

                    case 4:
                        MostrarAgotados();
                        break;

                    case 5:
                        Console.Clear();
                        Console.WriteLine("Total vendido del día: " + totalVendido);
                        Console.ReadKey();
                        break;

                    case 0:
                        Console.WriteLine("Volviendo al menú principal...");
                        break;

                    default:
                        Console.WriteLine("Opción inválida");
                        Console.ReadKey();
                        break;
                }

            } while (opcion != 0);
        }

        static void RegistrarProducto()
        {
            Console.Clear();

            if (cantidadProductos >= 20)
            {
                Console.WriteLine("No se pueden registrar más productos. Capacidad máxima alcanzada (20).");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("=== REGISTRAR NUEVO PRODUCTO ===\n");

            Console.Write("Código: ");
            codigos[cantidadProductos] = Console.ReadLine();

            Console.Write("Nombre: ");
            nombres[cantidadProductos] = Console.ReadLine();

            Console.Write("Precio: ");
            precios[cantidadProductos] = double.Parse(Console.ReadLine());

            Console.Write("Cantidad disponible: ");
            cantidades[cantidadProductos] = int.Parse(Console.ReadLine());

            Console.Write("Categoría: ");
            categorias[cantidadProductos] = Console.ReadLine();

            cantidadProductos++;

            Console.WriteLine("\n✓ Producto registrado correctamente.");
            Console.ReadKey();
        }

        static void ActualizarInventario()
        {
            Console.Clear();

            if (cantidadProductos == 0)
            {
                Console.WriteLine("No hay productos registrados.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("=== ACTUALIZAR INVENTARIO ===\n");

            Console.WriteLine("Productos disponibles:");
            Console.WriteLine("──────────────────────────────────────────────────");
            for (int i = 0; i < cantidadProductos; i++)
            {
                Console.WriteLine($"{i + 1}. Código: {codigos[i]} | Nombre: {nombres[i]} | Stock: {cantidades[i]}");
            }
            Console.WriteLine("──────────────────────────────────────────────────");

            Console.Write("\nIngrese el código del producto a actualizar: ");
            string codigo = Console.ReadLine();

            int posicion = BuscarProducto(codigo);

            if (posicion == -1)
            {
                Console.WriteLine("Producto no encontrado.");
                Console.ReadKey();
                return;
            }

            Console.Clear();
            Console.WriteLine("=== ACTUALIZANDO PRODUCTO ===\n");
            Console.WriteLine($"Producto seleccionado: {nombres[posicion]}");
            Console.WriteLine($"Stock actual: {cantidades[posicion]}");
            Console.WriteLine("\n¿Qué desea actualizar?");
            Console.WriteLine("1. Nombre");
            Console.WriteLine("2. Precio");
            Console.WriteLine("3. Cantidad (stock)");
            Console.WriteLine("4. Categoría");
            Console.WriteLine("5. Actualizar todo");
            Console.Write("Seleccione una opción: ");

            int opcionActualizar = int.Parse(Console.ReadLine());

            switch (opcionActualizar)
            {
                case 1:
                    Console.Write("Nuevo nombre: ");
                    nombres[posicion] = Console.ReadLine();
                    Console.WriteLine("\n✓ Nombre actualizado correctamente.");
                    break;

                case 2:
                    Console.Write("Nuevo precio: ");
                    precios[posicion] = double.Parse(Console.ReadLine());
                    Console.WriteLine("\n✓ Precio actualizado correctamente.");
                    break;

                case 3:
                    Console.Write("Nueva cantidad (stock): ");
                    cantidades[posicion] = int.Parse(Console.ReadLine());
                    Console.WriteLine("\n✓ Cantidad actualizada correctamente.");
                    break;

                case 4:
                    Console.Write("Nueva categoría: ");
                    categorias[posicion] = Console.ReadLine();
                    Console.WriteLine("\n✓ Categoría actualizada correctamente.");
                    break;

                case 5:
                    Console.Write("Nuevo nombre: ");
                    nombres[posicion] = Console.ReadLine();
                    Console.Write("Nuevo precio: ");
                    precios[posicion] = double.Parse(Console.ReadLine());
                    Console.Write("Nueva cantidad (stock): ");
                    cantidades[posicion] = int.Parse(Console.ReadLine());
                    Console.Write("Nueva categoría: ");
                    categorias[posicion] = Console.ReadLine();
                    Console.WriteLine("\n✓ Producto actualizado completamente.");
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }

            Console.ReadKey();
        }

        static void RealizarVenta()
        {
            Console.Clear();

            Console.Write("Ingrese código del producto: ");
            string codigo = Console.ReadLine();

            int posicion = BuscarProducto(codigo);

            if (posicion == -1)
            {
                Console.WriteLine("Producto no encontrado.");
            }
            else
            {
                Console.WriteLine($"Producto: {nombres[posicion]} | Stock: {cantidades[posicion]} | Precio: {precios[posicion]:C}");
                Console.Write("Cantidad a vender: ");
                int venta = int.Parse(Console.ReadLine());

                if (venta <= cantidades[posicion])
                {
                    cantidades[posicion] -= venta;
                    double total = venta * precios[posicion];
                    totalVendido += total;

                    Console.WriteLine($"\n✓ Venta realizada correctamente.");
                    Console.WriteLine($"  Total de la venta: {total:C}");
                }
                else
                {
                    Console.WriteLine("No hay suficiente stock.");
                }
            }

            Console.ReadKey();
        }

        static int BuscarProducto(string codigo)
        {
            for (int i = 0; i < cantidadProductos; i++)
            {
                if (codigos[i] == codigo)
                {
                    return i;
                }
            }
            return -1;
        }

        static void MostrarAgotados()
        {
            Console.Clear();

            Console.WriteLine("=== PRODUCTOS AGOTADOS (Stock = 0) ===\n");

            bool hayAgotados = false;

            for (int i = 0; i < cantidadProductos; i++)
            {
                if (cantidades[i] == 0)
                {
                    Console.WriteLine($"• {nombres[i]} (Código: {codigos[i]})");
                    hayAgotados = true;
                }
            }

            if (!hayAgotados)
            {
                Console.WriteLine("No hay productos agotados.");
            }

            Console.ReadKey();
        }
    }
}
