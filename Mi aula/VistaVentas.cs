using BLL;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mi_aula
{
    public class VistaVentas
    {
        ServicioVentas servicioVentas = new ServicioVentas();
        public VistaVentas()
        {
            ServicioVentas servicioVentas = new ServicioVentas();   
        }
        private void MostrarVentas()
        {
            int salto = 0;
            Console.Clear();
            Console.SetCursorPosition(12, 2); Console.WriteLine("L I S T A D O  D E  V E N T A S");
            Console.SetCursorPosition(12, 3); Console.WriteLine("=========================================================================");
            Console.SetCursorPosition(12, 4); Console.WriteLine("ID        CLIENTE          SUBTOTAL            DESCUENTO           TOTAL");
            Console.SetCursorPosition(12, 5); Console.WriteLine("=========================================================================");

            foreach (var item in servicioVentas.ObtenerTodos())
            {
                Console.SetCursorPosition(12, 6 + salto); Console.Write(item.id);
                Console.SetCursorPosition(22, 6 + salto); Console.Write(item.Cliente);
                Console.SetCursorPosition(42, 6 + salto); Console.Write(item.subtotal);
                Console.SetCursorPosition(62, 6 + salto); Console.Write(item.Porcentajedescuento);
                Console.SetCursorPosition(82, 6 + salto); Console.Write(item.total);
                salto++;
            }

            Console.SetCursorPosition(12, 7 + salto);
            Console.WriteLine("==========================================================================");
            Console.ReadKey();
        }

        public void AgregarVenta()
        {

            Ventas venta = new Ventas();
            Console.Clear();
            Console.WriteLine("=== INFORMACIÓN DE LA VENTA ===");
            Console.Write("Cliente: ");
            venta.Cliente = Console.ReadLine();
            Console.Write("ID: ");
            venta.id = int.Parse(Console.ReadLine());
            Console.Write("Subtotal: ");
            venta.subtotal = double.Parse(Console.ReadLine());
            servicioVentas.Agregar(venta);
            Console.ReadKey();

        }
       
        

        public void EliminarVenta()
        {
            Console.WriteLine("Ingrese el ID de la venta a eliminar:");
            int id = int.Parse(Console.ReadLine());
            servicioVentas.Eliminar(id);
            Console.WriteLine("Venta eliminada exitosamente.");
        }

        public void Menu()
        {
            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("Menu de Ventas");
                Console.WriteLine("1. Mostrar Ventas");
                Console.WriteLine("2. Agregar Venta");
                Console.WriteLine("3. Eliminar Venta");
                Console.WriteLine("4. Salir");
                Console.WriteLine("Seleccione una opcion:");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        MostrarVentas();
                        break;
                    case 2:
                        AgregarVenta();
                        break;
                    case 3:
                        EliminarVenta();
                        break;
                    case 4:
                        Console.WriteLine("Saliendo...");
                        break;
                    default:
                        Console.WriteLine("Opcion no valida.");
                        break;
                }
            } while (opcion != 4);
        }
    }
}
