namespace CoffeeMachineApp
{
    public class MaquinaDeCafe
    {
        public Cafetera Cafetera { get; private set; }
        public Vaso VasoPequeno { get; private set; }
        public Vaso VasoMediano { get; private set; }
        public Vaso VasoGrande { get; private set; }
        public Azucarero Azucarero { get; private set; }

        public void SetCafetera(Cafetera c) => Cafetera = c;
        public void SetVasosPequeno(Vaso v) => VasoPequeno = v;
        public void SetVasosMediano(Vaso v) => VasoMediano = v;
        public void SetVasosGrande(Vaso v) => VasoGrande = v;
        public void SetAzucarero(Azucarero a) => Azucarero = a;

        public Vaso GetTipoDeVaso(string tipo)
        {
            switch (tipo.ToLower())
            {
                case "pequeno": return VasoPequeno;
                case "mediano": return VasoMediano;
                case "grande": return VasoGrande;
                default: return null;
            }
        }

        public string GetVasoDeCafe(Vaso vaso, int cantidad, int cucharadasAzucar)
        {
            if (!vaso.HasVasos(cantidad))
                return "No hay Vasos";

            if (!Cafetera.HasCafe(vaso.ContenidoCafe * cantidad))
                return "No hay Cafe";

            if (!Azucarero.HasAzucar(cucharadasAzucar))
                return "No hay Azucar";

            vaso.GiveVasos(cantidad);
            Cafetera.GiveCafe(vaso.ContenidoCafe * cantidad);
            Azucarero.GiveAzucar(cucharadasAzucar);

            return "Felicitaciones";
        }
    }
}
