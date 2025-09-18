using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades;

namespace DLL
{
    public class Repositorio
    {

        string ruta = "Ventas-Guardado.txt";
        public void GuardarEnArchivo(Ventas venta)
        {


            try
            {
                using (StreamWriter writer = new StreamWriter(ruta, true))
                {
                    writer.WriteLine($"{venta.id};{venta.Cliente};{venta.subtotal};" +
                                     $"{venta.total};");
                }
            }
            catch (Exception)
            {
                Console.WriteLine($" Error al guardar en archivo ");
            }
        }

        public List<Ventas> ObtenerTodas()
        {
            List<Ventas> lista = new List<Ventas>();

            try
            {
                if (File.Exists(ruta))
                {
                    using (StreamReader reader = new StreamReader(ruta))
                    {
                        string linea;
                        while ((linea = reader.ReadLine()) != null)
                        {
                            var datos = linea.Split(';');
                            Ventas venta = new Ventas
                            {
                                id = int.Parse(datos[0]),
                                Cliente = datos[1],
                                subtotal = double.Parse(datos[2]),
                                total = double.Parse(datos[3]),

                            };
                            lista.Add(venta);
                        }
                    }
                }
            }
            catch (Exception)
            {
                Console.WriteLine($" Error al leer archivo: ");
            }

            return lista;
        }
    }
    }
