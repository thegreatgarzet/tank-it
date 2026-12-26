using Arena.Match;
using NUnit.Framework;

namespace Arena.Tests
{
    public class MatchRulesTests
    {
        // --- ApplyDamage ---

        [TestCase(100, 30, 70, TestName = "Dano reduz a vida")]
        [TestCase(30, 30, 0, TestName = "Dano igual à vida zera")]
        [TestCase(10, 30, 0, TestName = "Vida não fica negativa")]
        [TestCase(50, -20, 50, TestName = "Dano negativo não cura")]
        public void ApplyDamage(int health, int damage, int expected)
        {
            Assert.That(MatchRules.ApplyDamage(health, damage), Is.EqualTo(expected));
        }

        // --- ResolveTick ---

        [Test]
        public void AcertoSemMorte_TiraVidaENaoPontua()
        {
            var ana = new PlayerState(1, 100);
            var beto = new PlayerState(2, 100);

            MatchRules.ResolveTick(new[] { ana, beto }, new[] { new Hit(1, 2, 30) });

            Assert.That(beto.Health, Is.EqualTo(70));
            Assert.That(ana.Score, Is.EqualTo(0));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void TrocaNoMesmoTick_OsDoisMorremEPontuam(bool inverterOrdem)
        {
            var ana = new PlayerState(1, 1);
            var beto = new PlayerState(2, 1);
            var hits = new[] { new Hit(1, 2, 10), new Hit(2, 1, 10) };
            if (inverterOrdem) System.Array.Reverse(hits);

            MatchRules.ResolveTick(new[] { ana, beto }, hits);

            Assert.That(ana.IsAlive, Is.False);
            Assert.That(beto.IsAlive, Is.False);
            Assert.That(ana.Score, Is.EqualTo(1));
            Assert.That(beto.Score, Is.EqualTo(1));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void DoisAtacantesNaMesmaMorte_OsDoisPontuam(bool inverterOrdem)
        {
            var ana = new PlayerState(1, 100);
            var beto = new PlayerState(2, 100);
            var caio = new PlayerState(3, 10);
            var hits = new[] { new Hit(1, 3, 10), new Hit(2, 3, 10) };
            if (inverterOrdem) System.Array.Reverse(hits);

            MatchRules.ResolveTick(new[] { ana, beto, caio }, hits);

            Assert.That(ana.Score, Is.EqualTo(1));
            Assert.That(beto.Score, Is.EqualTo(1));
        }

        [Test]
        public void DoisTirosDoMesmoAtacante_ValemUmPonto()
        {
            var ana = new PlayerState(1, 100);
            var beto = new PlayerState(2, 20);

            MatchRules.ResolveTick(new[] { ana, beto }, new[] { new Hit(1, 2, 10), new Hit(1, 2, 10) });

            Assert.That(beto.IsAlive, Is.False);
            Assert.That(ana.Score, Is.EqualTo(1));
        }
        [TestCase(false)]
        [TestCase(true)]
        public void PrimeiroTiroNaoLetal_OsDoisPontuam(bool inverterOrdem)
        {
            var ana = new PlayerState(1, 100);
            var beto = new PlayerState(2, 100);
            var caio = new PlayerState(3, 20);
            var hits = new[] { new Hit(1, 3, 10), new Hit(2, 3, 10) };
            if (inverterOrdem) System.Array.Reverse(hits);

            MatchRules.ResolveTick(new[] { ana, beto, caio }, hits);

            Assert.That(ana.Score, Is.EqualTo(1));
            Assert.That(beto.Score, Is.EqualTo(1));
        }

        [Test]
        public void DoisTirosLetaisDoMesmoAtacante_ValemUmPonto()
        {
            var ana = new PlayerState(1, 100);
            var beto = new PlayerState(2, 10);

            MatchRules.ResolveTick(new[] { ana, beto }, new[] { new Hit(1, 2, 10), new Hit(1, 2, 10) });

            Assert.That(beto.IsAlive, Is.False);
            Assert.That(ana.Score, Is.EqualTo(1));
        }

        [Test]
        public void AcertoEmQuemJaEstavaMorto_NaoPontua()
        {
            var ana = new PlayerState(1, 100);
            var beto = new PlayerState(2, 0);

            MatchRules.ResolveTick(new[] { ana, beto }, new[] { new Hit(1, 2, 10)});

            Assert.That(ana.Score, Is.EqualTo(0));
        }

        // --- GetLeaders ---

        [Test]
        public void MaiorPontuacao_LideraSozinho()
        {
            var players = new[] { new PlayerState(1, 100, 2), new PlayerState(2, 0, 5), new PlayerState(3, 100, 1) };

            Assert.That(MatchRules.GetLeaders(players), Is.EqualTo(new[] { 2 }));
        }

        [Test]
        public void Empate_DevolveTodosOsLideres()
        {
            var players = new[] { new PlayerState(1, 100, 3), new PlayerState(2, 100, 1), new PlayerState(3, 100, 3) };

            Assert.That(MatchRules.GetLeaders(players), Is.EquivalentTo(new[] { 1, 3 }));
        }

        [Test]
        public void VencedorUnico()
        {
            var players = new[] { new PlayerState(1, 100, 2), new PlayerState(2, 0), new PlayerState(3, 100) };

            Assert.That(MatchRules.GetWinners(players), Is.EqualTo(new[] { 1}));
        }

        [Test]
        public void Empate()
        {
            var players = new[] { new PlayerState(1, 100, 2), new PlayerState(2, 0, 2), new PlayerState(3, 100, 1) };

            Assert.That(MatchRules.GetWinners(players), Is.EquivalentTo(new[] { 1,2}));
        }

        [Test]
        public void TodosPerdem()
        {
            var players = new[] { new PlayerState(1, 100), new PlayerState(2, 0), new PlayerState(3, 100) };

            Assert.That(MatchRules.GetWinners(players), Is.Empty);
        }
    }
}
