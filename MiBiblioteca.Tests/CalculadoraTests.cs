

namespace MiBiblioteca.Tests
{
    [TestClass]
    public class CalculadoraTests
    {
        [TestMethod]
        public void Sumar_DosNumeros_RetornaSumaCorrecta()
        {
            var calc = new Calculadora();
            int resultado = calc.Sumar(3, 2);
            Assert.AreEqual(5, resultado);
        }

        [TestMethod]
        public void Restar_DosNumeros_RetornaRestaCorrecta()
        {
            var calc = new Calculadora();
            int resultado = calc.Restar(10, 4);
            Assert.AreEqual(6, resultado);
        }

        [TestMethod]
        public void Multiplicar_DosNumeros_RetornaMultiplicacionCorrecta()
        {
            var calc = new Calculadora();
            int resultado = calc.Multiplicar(3, 4);
            Assert.AreEqual(12, resultado);
        }

        [TestMethod]
        public void Dividir_DosNumeros_RetornaDivisionCorrecta()
        {
            var calc = new Calculadora();
            double resultado = calc.Dividir(10, 2);
            Assert.AreEqual(5, resultado);
        }

        [TestMethod]
        [ExpectedException(typeof(DivideByZeroException))]
        public void Dividir_EntreCero_LanzaExcepcion()
        {
            var calc = new Calculadora();
            calc.Dividir(10, 0);
        }

        [TestMethod]
        public void EsPar_NumeroPar_RetornaTrue()
        {
            var calc = new Calculadora();
            bool esPar = calc.EsPar(4);
            Assert.IsTrue(esPar);
        }

        [TestMethod]
        public void EsPar_NumeroImpar_RetornaFalse()
        {
            var calc = new Calculadora();
            bool esPar = calc.EsPar(5);
            Assert.IsFalse(esPar);
        }
    }
}
