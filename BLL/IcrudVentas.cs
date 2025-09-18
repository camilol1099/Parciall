using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades;

namespace BLL
{
    public interface IcrudVentas
    {
        void Agregar(Ventas venta);
        List<Ventas> ObtenerTodos();
        void Eliminar(int id);

    }
}
