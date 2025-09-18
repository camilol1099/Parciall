using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;
using BLL;
using Entidades;

namespace Mi_aula
{
    public class Program
    {
        ServicioVentas servicio;
           public Program()
        {
            servicio = new ServicioVentas();
            
        }

        public void menu()
        {
            int opcion = 0;
            do
            {
                Console.WriteLine("Menu de Ventas");
                Console.WriteLine("1. Gestionar Ventas");
                Console.WriteLine("2. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        VistaVentas vista = new VistaVentas();
                        vista.Menu();
                        break;
                    case 2:
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        break;
                }
            } while (opcion != 2);
        }

    }
 }

