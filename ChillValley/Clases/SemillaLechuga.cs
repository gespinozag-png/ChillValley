using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChillValley.Clases
{
    namespace Semillas
    {
        public class SemillaLechuga : Semilla
        {

            private int cantidad;
            private int usado;
            public event Action? LechugaCambiada;

            public int Usado
            {
                get => usado;
                set
                {
                    if (usado != value)
                    {
                        usado = value;
                        LechugaCambiada?.Invoke();
                    }
                }
            }
            public int Cantidad
            { get => cantidad; set => cantidad = value; }

            public SemillaLechuga() { cantidad = 0; }
        }
    }
}
