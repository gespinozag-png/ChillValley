using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ChillValley.Clases.Semillas;

namespace ChillValley.Clases
{
    namespace Compras
    {
        internal class Carrito
        {
            private int id;
            private List<Semilla> semillas;

            public int Id { get => id; set => id = value; }
            internal List<Semilla> Semillas { get => semillas; set => semillas = value; }
        }
    }
}
