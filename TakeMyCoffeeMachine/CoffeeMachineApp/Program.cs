using System;

namespace CoffeeMachineApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // --- Inicialización de componentes ---
            var cafetera = new Cafetera(100); // onzas totales
            var vasoPequeno = new Vaso(5, 3);
            var vasoMediano = new Vaso(5, 5);
            var vasoGrande = new Vaso(5, 7);
            var azucarero = new Azucarero(20);

            var maquina = new MaquinaDeCafe();
            maquina.SetCafetera(cafetera);
            maquina.SetVasosPequeno(vasoPequeno);
            maquina.SetVasosMediano(vasoMediano);
            maquina.SetVasosGrande(vasoGrande);
            maquina.SetAzucarero(azucarero);

            Console.WriteLine("=== MÁQUINA DE CAFÉ ===");
            Console.WriteLine("Bienvenido a Take My Coffee");
            Console.WriteLine();

            while (true)
            {
                Console.WriteLine("Seleccione el tamaño del vaso:");
                Console.WriteLine("1. Pequeño (3 oz)");
                Console.WriteLine("2. Mediano (5 oz)");
                Console.WriteLine("3. Grande (7 oz)");
                Console.WriteLine("0. Salir");

                Console.Write("> ");
                string opcion = Console.ReadLine();

                if (opcion == "0")
                    break;

                Vaso vasoSeleccionado = opcion switch
                {
                    "1" => maquina.GetTipoDeVaso("pequeno"),
                    "2" => maquina.GetTipoDeVaso("mediano"),
                    "3" => maquina.GetTipoDeVaso("grande"),
                    _ => null
                };

                if (vasoSeleccionado == null)
                {
                    Console.WriteLine("❌ Opción inválida.\n");
                    continue;
                }

                Console.Write("Ingrese la cantidad de vasos: ");
                int cantidad = int.TryParse(Console.ReadLine(), out int c) ? c : 0;

                Console.Write("Ingrese la cantidad de azúcar: ");
                int azucar = int.TryParse(Console.ReadLine(), out int a) ? a : 0;

                string resultado = maquina.GetVasoDeCafe(vasoSeleccionado, cantidad, azucar);
                Console.WriteLine($"➡️ {resultado}\n");

                Console.WriteLine($"Inventario: Café={cafetera.CantidadCafe} oz, Azúcar={azucarero.CantidadAzucar} cucharadas\n");
            }

            Console.WriteLine("Gracias por usar la máquina Take My Coffee ☕");
        }
    }
}

