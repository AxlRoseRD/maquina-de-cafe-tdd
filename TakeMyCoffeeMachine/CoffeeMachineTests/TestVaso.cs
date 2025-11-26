using NUnit.Framework;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using CoffeeMachineApp;
using Assert = Microsoft.VisualStudio.TestTools.UnitTesting.Assert;


namespace CoffeeMachineTests
{
    public class TestVaso
    {
        [Test]
        public void DeberiaDevolverVerdaderoSiExistenVasos()
        {
            var vaso = new Vaso(2, 10);
            Assert.IsTrue(vaso.HasVasos(1));
        }

        [Test]
        public void DeberiaDevolverFalsoSiNoExistenVasos()
        {
            var vaso = new Vaso(1, 10);
            Assert.IsFalse(vaso.HasVasos(2));
        }

        [Test]
        public void DeberiaRestarCantidadDeVaso()
        {
            var vaso = new Vaso(5, 10);
            vaso.GiveVasos(1);
            Assert.AreEqual(4, vaso.CantidadVasos);
        }
    }
}

