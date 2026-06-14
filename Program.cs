using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratorio7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion = 0;
            while (opcion != 4)
            {
                Console.Clear();
                Console.WriteLine("==================================================");
                Console.WriteLine("    PROYECTO INTEGRADOR: GESTIÓN DE INVENTARIO    ");
                Console.WriteLine("==================================================");
                Console.WriteLine("1. Registrar Producto (Escritura Append)");
                Console.WriteLine("2. Ver Reporte de Inventario (Lectura y Cálculo)");
                Console.WriteLine("3. Simular Venta (Búsqueda y Modificación)");
                Console.WriteLine("4. Salir de la Aplicación");
                Console.WriteLine("==================================================");
                Console.Write("Seleccione una opción (1-4): ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Error: Por favor, ingrese un número entero de opción válido.");
                    Pausar();
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        Console.Clear();
                        Console.WriteLine("--- REGISTRO DE NUEVO PRODUCTO ---");
                        try
                        {
                            Console.Write("Ingrese Código ID (Numérico): ");
                            int id = int.Parse(Console.ReadLine());

                            Console.Write("Ingrese Nombre del Producto: ");
                            string nom = Console.ReadLine();

                            Console.Write("Ingrese Stock Inicial: ");
                            int st = int.Parse(Console.ReadLine());

                            Console.Write("Ingrese Precio Unitario (S/.): ");
                            double pr = double.Parse(Console.ReadLine());

                            // Invocación modular externa
                            InventarioMod.RegistrarProducto(id, nom, st, pr);
                            Console.WriteLine("\nProducto guardado de forma persistente.");
                        }
                        catch (Exception)
                        {
                            Console.WriteLine("Error de Formato: No se pudieron procesar los valores numéricos.");
                        }
                        Pausar();
                        break;

                    case 2:
                        Console.Clear();
                        Console.WriteLine("--- REPORTE ACTUAL DE INVENTARIO ---");
                        InventarioMod.ListarProductos();
                        Pausar();
                        break;

                    case 3:
                        Console.Clear();
                        Console.WriteLine("--- MÓDULO DE TRANSACCIONES / VENTAS ---");
                        Console.Write("Ingrese el nombre del producto a vender: ");
                        string buscar = Console.ReadLine();
                        Console.Write("Ingrese la cantidad a solicitar: ");

                        if (int.TryParse(Console.ReadLine(), out int cant))
                        {
                            // Llamado al procesamiento lógico del archivo
                            string respuesta = InventarioMod.ProcesarVenta(buscar, cant);
                            string[] partes = respuesta.Split('|');

                            if (partes[0] == "SUCCESS")
                            {
                                Console.WriteLine($"\n¡Venta realizada con éxito!");
                                Console.WriteLine($"-> Total neto a cobrar al cliente: S/. {double.Parse(partes[1]):F2}");
                            }
                            else if (partes[0] == "INSUFFICIENT_STOCK")
                            {
                                Console.WriteLine($"\nOperación Rechazada: Stock insuficiente. Solo quedan {partes[1]} unidades.");
                            }
                            else if (partes[0] == "NOT_FOUND")
                            {
                                Console.WriteLine("\nError: El artículo especificado no existe en la base de datos.");
                            }
                            else
                            {
                                Console.WriteLine("\nError del Sistema: Archivo base de datos inexistente.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Error: La cantidad ingresada debe ser un valor entero.");
                        }
                        Pausar();
                        break;

                    case 4:
                        Console.WriteLine("\nCerrando canales de persistencia y saliendo del sistema...");
                        break;

                    default:
                        Console.WriteLine("Opción inválida. Intente una opción dentro del rango (1-4).");
                        Pausar();
                        break;
                }
            }
        }

        static void Pausar()
        {
            Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
            Console.ReadKey();
        }
    }
}
