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
        internal class Tienda
        {
            private string nombre;
            private List<Semilla> semillasDisponibles;

            public string Nombre { get => nombre; set => nombre = value; }
            internal List<Semilla> SemillasDisponibles { get => semillasDisponibles; set => semillasDisponibles = value; }
        }
    }
}
