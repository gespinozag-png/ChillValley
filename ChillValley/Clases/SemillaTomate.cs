using ChillValley.Clases.Semillas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChillValley.Clases
{
    namespace Semillas
    {
        public class SemillaTomate : Semilla
        {
            private int cantidad;
            public event Action? TomateCambiado;
            private int usado;


            

            public int Usado
            {
                get => usado;
                set
                {
                    if (usado != value)
                    {
                        usado = value;
                        TomateCambiado?.Invoke();
                    }
                }
            }

            public int Cantidad { get => cantidad; set => cantidad = value; }

            public SemillaTomate() { Cantidad = 0;
                Usado = 0;
            }
        }
    }
}
