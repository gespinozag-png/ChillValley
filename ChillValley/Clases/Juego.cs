using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChillValley.Clases
{
    namespace Juego
    {
        public class Juego
        {
            private int dia;
            private int id;

            public int Dia { get => dia; set => dia = value; }
            public int Id { get => id; set => id = value; }

            public Juego()
            {
                dia = 1;
                id = 0;
            }
        }

        
    }
}
