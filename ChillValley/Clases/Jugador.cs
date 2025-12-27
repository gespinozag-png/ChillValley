using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChillValley.Clases
{
    namespace Juego
    {
        public interface IJuego
        {
            void Comprar();
        }

        public class Jugador
        {
            private int id;
            private string nombre;
            private string apellido;
            private DateTime fechaNacimiento;
            private int dinero;
            private int agua;
            private List<Plantacion> plantaciones;

            public event Action? DineroCambiado;

            public int Id { get => id; set => id = value; }
            public string Nombre { get => nombre; set => nombre = value; }
            public int Dinero
            {
                get => dinero;
                set
                {
                    if (dinero != value)
                    {
                        dinero = value;
                        DineroCambiado?.Invoke();
                    }
                }
            }
            public int Agua { get => agua; set => agua = value; }
            internal List<Plantacion> Plantaciones { get => plantaciones; set => plantaciones = value; }
            public string Apellido { get => apellido; set => apellido = value; }
            public DateTime FechaNacimiento { get => fechaNacimiento; set => fechaNacimiento = value; }

            public void Comprar() { }
            
            public Jugador()
            {
                Dinero = 10;
                Agua = 5;
                Nombre = "Default";
                Apellido = "Default";

                plantaciones = new List<Plantacion>(); // Inicialización de la lista
            }
        }
    }
}
