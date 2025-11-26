namespace CoffeeMachineApp
{
    public class Cafetera
    {
        public int CantidadCafe { get; private set; }

        public Cafetera(int cantidadCafe)
        {
            CantidadCafe = cantidadCafe;
        }

        public bool HasCafe(int cantidad)
        {
            return CantidadCafe >= cantidad;
        }

        public void GiveCafe(int cantidad)
        {
            if (cantidad <= CantidadCafe)
                CantidadCafe -= cantidad;
        }
    }
}
