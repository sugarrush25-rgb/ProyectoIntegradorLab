using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratorio7
{
    public static class InventarioMod
    {
        private static string rutaArchivo = "inventario.txt";

        public static void RegistrarProducto(int id, string nombre, int cantidad, double precio)
        {
            using (StreamWriter sw = new StreamWriter(rutaArchivo, true))
            {
                sw.WriteLine($"{id},{nombre.Trim()},{cantidad},{precio}");
            }
        }

        public static void ListarProductos()
        {
            if (!File.Exists(rutaArchivo))
            {
                Console.WriteLine("El inventario está vacío. Registre un producto primero.");
                return;
            }

            Console.WriteLine($"{"ID",-5} | {"Producto",-15} | {"Stock",-8} | {"Precio (S/.)",-12} | {"Total Valor",-12}");
            Console.WriteLine("-----------------------------------------------------------------");
            using (StreamReader sr = new StreamReader(rutaArchivo))
            {
                string linea;
                while ((linea = sr.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(linea)) continue;
                    string[] datos = linea.Split(',');
                    if (datos.Length == 4)
                    {
                        int id = int.Parse(datos[0].Trim());
                        string nombre = datos[1].Trim();
                        int stock = int.Parse(datos[2].Trim());
                        double precio = double.Parse(datos[3].Trim());
                        double totalValor = stock * precio;
                        Console.WriteLine($"{id,-5} | {nombre,-15} | {stock,-8} | {precio,-12:F2} | {totalValor,-12:F2}");
                    }
                }
            }
        }

        public static string ProcesarVenta(string nombreBuscar, int cantidadVenta)
        {
            if (!File.Exists(rutaArchivo)) return "ERROR_NO_FILE";
            string archivoTemporal = "temporal.txt";
            bool encontrado = false;
            string resultadoTransaccion = "NOT_FOUND";
            nombreBuscar = nombreBuscar.Trim();
            using (StreamReader sr = new StreamReader(rutaArchivo))
            using (StreamWriter sw = new StreamWriter(archivoTemporal, false))
            {
                string linea;
                while ((linea = sr.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(linea)) continue;
                    string[] datos = linea.Split(',');
                    if (datos.Length == 4)
                    {
                        int id = int.Parse(datos[0].Trim());
                        string nombre = datos[1].Trim();
                        int stock = int.Parse(datos[2].Trim());
                        double precio = double.Parse(datos[3].Trim());
                        if (nombre.Equals(nombreBuscar, StringComparison.OrdinalIgnoreCase))
                        {
                            encontrado = true;
                            if (stock >= cantidadVenta)
                            {
                                stock -= cantidadVenta;
                                double totalPagar = cantidadVenta * precio;
                                resultadoTransaccion = $"SUCCESS|{totalPagar}";
                            }
                            else
                            {
                                resultadoTransaccion = $"INSUFFICIENT_STOCK|{stock}";
                            }
                        }
                        sw.WriteLine($"{id},{nombre},{stock},{precio}");
                    }
                }
            }

            File.Delete(rutaArchivo);
            File.Move(archivoTemporal, rutaArchivo);
            return resultadoTransaccion;
        }
    }
}
