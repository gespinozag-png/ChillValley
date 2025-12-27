namespace ChillValley.Clases.Juego
{
    public class JugadorSingleton
    {
        private static Jugador instancia;

        private JugadorSingleton() { }

        public static Jugador Instancia
        {
            get
            {
                if (instancia == null)
                {
                    instancia = new Jugador();
                }
                return instancia;
            }
        }
    }

    public class JuegoSingleton
    {
        private static Juego instancia;

        private JuegoSingleton() { }

        public static Juego Instancia
        {
            get
            {
                if (instancia == null)
                {
                    instancia = new Juego();
                }
                return instancia;
            }
        }
    }
}