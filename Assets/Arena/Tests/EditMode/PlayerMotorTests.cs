using Arena.Movement;
using NUnit.Framework;
using UnityEngine;

namespace Arena.Tests
{
    public class PlayerMotorTests
    {
        private const float Tick = 1f / 60f;
        private const float Tolerance = 0.0001f;

        private static readonly Vector2 Center = PlayerMotor.Bounds.center;

        [Test]
        public void SemInput_FicaParado()
        {
            Assert.That(PlayerMotor.Step(Center, Vector2.zero, Tick), Is.EqualTo(Center));
        }

        [Test]
        public void Direita_AndaVelocidadeVezesTempo()
        {
            Vector2 result = PlayerMotor.Step(Center, Vector2.right, Tick);

            Assert.That(result.x, Is.EqualTo(Center.x + PlayerMotor.Speed * Tick).Within(Tolerance));
            Assert.That(result.y, Is.EqualTo(Center.y).Within(Tolerance));
        }

        [TestCase(1f, 1f, 1f, TestName = "Diagonal não é mais rápida")]
        [TestCase(50f, 0f, 1f, TestName = "Input adulterado não é mais rápido")]
        [TestCase(0.5f, 0f, 0.5f, TestName = "Analógico pela metade anda metade")]
        public void Velocidade(float x, float y, float expectedFactor)
        {
            Vector2 result = PlayerMotor.Step(Center, new Vector2(x, y), Tick);

            float expected = PlayerMotor.Speed * Tick * expectedFactor;
            Assert.That(Vector2.Distance(Center, result), Is.EqualTo(expected).Within(Tolerance));
        }

        [Test]
        public void Parede_SeguraOCorpoInteiro()
        {
            Vector2 result = PlayerMotor.Step(Center, Vector2.right, 100f);

            Assert.That(result.x, Is.EqualTo(PlayerMotor.Bounds.xMax - PlayerMotor.Radius).Within(Tolerance));
        }

        [Test]
        public void EncostadoNaParede_AindaDesliza()
        {
            // TODO 4: comece encostado na parede da direita, ande na diagonal (1, 1)
            // e confira que o x não muda e o y aumenta. Depois apague o Assert.Fail.

            Vector2 spawnPos = new Vector2(PlayerMotor.Bounds.xMax - PlayerMotor.Radius, PlayerMotor.Bounds.yMin + PlayerMotor.Radius);

            Vector2 result = PlayerMotor.Step(spawnPos, new Vector2(1,1), 100f);

            Assert.That(result.x, Is.EqualTo(spawnPos.x).Within(Tolerance));
            Assert.That(result.y, Is.GreaterThan(spawnPos.y));
        }
    }
}
