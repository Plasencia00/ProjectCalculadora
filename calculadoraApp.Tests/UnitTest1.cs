using Xunit;

namespace CalculadoraApp.Tests
{
    public class CalculadoraTests
    {
        [Fact]
        public void SumarDosNumeros_VerificaResultadoCorrecto()
        {
            var calc = new calculadoraApp.Calculadora();
            var resultado = calc.Sumar(2, 3);
            Assert.Equal(5, resultado);
        }
    }
}