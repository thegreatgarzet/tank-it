using Arena.Movement;
using NUnit.Framework;
using UnityEngine;

namespace Arena.Tests
{
    public class KnockbackTests
    {
        private const float Tick = 1f / 60f;
        private const float Tolerance = 0.0001f;

        private static readonly Vector2 Center = PlayerMotor.Bounds.center;

        [Test]
        public void Push_AndaVelocidadeVezesTempo()
        {
            Vector2 result = PlayerMotor.Push(Center, new Vector2(12f, 0f), Tick);

            Assert.That(result.x, Is.EqualTo(Center.x + 12f * Tick).Within(Tolerance));
            Assert.That(result.y, Is.EqualTo(Center.y).Within(Tolerance));
        }

        [Test]
        public void Push_NaoAtravessaAParede()
        {
            Vector2 result = PlayerMotor.Push(Center, new Vector2(-12f, 0f), 100f);

            Assert.That(result.x, Is.EqualTo(PlayerMotor.Bounds.xMin + PlayerMotor.Radius).Within(Tolerance));
        }

        [Test]
        public void Decay_FreiaSemMudarADirecao()
        {
            Vector2 velocity = new Vector2(3f, 4f) * 2f;

            Vector2 result = Knockback.Decay(velocity, Tick);

            Assert.That(result.magnitude, Is.EqualTo(10f - Knockback.Deceleration * Tick).Within(Tolerance));
            Assert.That(Vector2.Angle(velocity, result), Is.EqualTo(0f).Within(0.1f));
        }

        [Test]
        public void Decay_ParaEmZero_SemVoltar()
        {
            Assert.That(Knockback.Decay(new Vector2(0.1f, 0f), 1f), Is.EqualTo(Vector2.zero));
        }

        [Test]
        public void Empurrao_TerminaSozinho()
        {
            const int ticksInOneSecond = 60;

            Vector2 position = Center;
            Vector2 velocity = Vector2.right * Knockback.Speed;

            for (int i = 0; i < ticksInOneSecond; i++)
            {
                position = PlayerMotor.Push(position, velocity, Tick);
                velocity = Knockback.Decay(velocity, Tick);
            }

            float distance = position.x - Center.x;

            Assert.That(velocity, Is.EqualTo(Vector2.zero));
            Assert.That(distance, Is.GreaterThan(0f).And.LessThan(3f));
        }
    }
}
