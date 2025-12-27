namespace ChillValley
{
    public class CultivoSlot
    {
        public int DiaPlantado { get; set; }
        public int DiasParaCosechar { get; set; }
        public bool EstaListoParaCosechar => DiaPlantado > 0 && (DiaActual - DiaPlantado) == DiasParaCosechar;
        public string Nombre { get; set; }
        public int DiaActual { get; set; }
        public int Id { get; set; }

        public CultivoSlot() { }

        public void Plantar(int dia, int diasParaCosecha)
        {
            DiaPlantado = dia;
            DiasParaCosechar = diasParaCosecha;
        }
    }
}
