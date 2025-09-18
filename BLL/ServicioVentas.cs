using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Entidades;
using DLL;

namespace BLL
{



    public class ServicioVentas : IcrudVentas
    {
        private Repositorio repositorio = new Repositorio();
       
        public void Agregar(Ventas venta)
        {
            double porcentaje;

            if (venta.subtotal < 30000)
            {
                porcentaje = 0.0;
                venta.Porcentajedescuento =0.0;
            }
            else if (venta.subtotal <= 70000)
            {
                porcentaje = 0.05;
                venta.Porcentajedescuento = 0.05;
            }
            else
            {
                porcentaje = 0.08;
                venta.Porcentajedescuento = 0.08;
            }

            
            venta.descuento = venta.subtotal * porcentaje;
            venta.total = venta.subtotal - venta.descuento;

            repositorio.GuardarEnArchivo(venta);
        }

        public List<Ventas> ObtenerTodos()
        {
            return repositorio.ObtenerTodas();
        }

        public void Eliminar(int id)
        {
            //repositorio.Eliminar(id);
        }


    }
}
