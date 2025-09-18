using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Ventas
    {
        public int id { get; set; }
        public double subtotal { get; set; }
        public string Cliente { get; set; }
        public double descuento { get; set; }
        public double Porcentajedescuento { get; set; }
        public double total { get; set; }
    }
}
