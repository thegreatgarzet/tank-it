using System;
using Arena.Room;
using NUnit.Framework;

namespace Arena.Tests
{
    public class RoomCodeTests
    {
        [Test]
        public void CodigoGerado_EhValido()
        {
            string generated = RoomCode.Generate(new Random(42));

            Assert.That(RoomCode.TryNormalize(generated, out string code), Is.True);
            Assert.That(code, Is.EqualTo(generated));
        }

        [TestCase("ABC23", TestName = "Código certo é aceito")]
        [TestCase("abc23", TestName = "Minúsculas são aceitas")]
        [TestCase("  ABC23 ", TestName = "Espaços em volta são ignorados")]
        public void EntradaValida(string input)
        {
            Assert.That(RoomCode.TryNormalize(input, out string code), Is.True);
            Assert.That(code, Is.EqualTo("ABC23"));
        }

        [TestCase(null, TestName = "Nulo é recusado")]
        [TestCase("", TestName = "Vazio é recusado")]
        [TestCase("ABC2", TestName = "Código curto é recusado")]
        [TestCase("ABC234", TestName = "Código longo é recusado")]
        [TestCase("ABC2O", TestName = "Letra fora do alfabeto é recusada")]
        [TestCase("AB C2", TestName = "Espaço no meio é recusado")]
        public void EntradaInvalida(string input)
        {
            Assert.That(RoomCode.TryNormalize(input, out string code), Is.False);
            Assert.That(code, Is.Null);
        }
    }
}
