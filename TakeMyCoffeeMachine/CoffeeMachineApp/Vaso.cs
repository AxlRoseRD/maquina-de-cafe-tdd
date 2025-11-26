namespace CoffeeMachineApp
{
    public class Vaso
    {
        public int CantidadVasos { get; private set; }
        // Se agregó propiedad ContenidoCafe para futuras pruebas
        public int ContenidoCafe { get; private set; } // onzas por vaso

        public Vaso(int cantidadVasos, int contenidoCafe)
        {
            CantidadVasos = cantidadVasos;
            ContenidoCafe = contenidoCafe;
        }

        public bool HasVasos(int cantidad)
        {
            return CantidadVasos >= cantidad;
        }

        public void GiveVasos(int cantidad)
        {
            if (cantidad <= CantidadVasos)
                CantidadVasos -= cantidad;
        }
    }
}
