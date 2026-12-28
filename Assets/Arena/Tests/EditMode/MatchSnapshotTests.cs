using System.Collections.Generic;
using Arena.Match;
using NUnit.Framework;

namespace Arena.Tests
{
    public class MatchSnapshotTests
    {
        private MatchSnapshot _snapshot;
        private List<ScoreRow> _rows;

        [SetUp]
        public void SetUp()
        {
            _snapshot = new MatchSnapshot();
            _rows = new List<ScoreRow> { new ScoreRow(1, 3), new ScoreRow(2, 1) };
        }

        private bool Changed(MatchPhase phase = MatchPhase.Playing, float seconds = 65.9f, bool isHost = true)
        {
            return _snapshot.Changed(phase, seconds, _rows, isHost);
        }

        [Test]
        public void PrimeiraVez_Mudou() => Assert.That(Changed(), Is.True);

        [Test]
        public void TudoIgual_NaoMudou()
        {
            Changed();

            Assert.That(Changed(), Is.False);
        }

        [Test]
        public void MesmoSegundoNaTela_NaoMudou()
        {
            Changed(seconds: 65.9f);

            Assert.That(Changed(seconds: 65.2f), Is.False);
        }

        [Test]
        public void SegundoFaseOuHostDiferente_Mudou()
        {
            Changed();

            Assert.That(Changed(seconds: 64.9f), Is.True);
            Assert.That(Changed(MatchPhase.Ended, 64.9f), Is.True);
            Assert.That(Changed(MatchPhase.Ended, 64.9f, isHost: false), Is.True);
        }

        [Test]
        public void PontoNaMesmaLista_Mudou()
        {
            Changed();
            _rows[1] = new ScoreRow(2, 2);

            Assert.That(Changed(), Is.True);
        }

        [Test]
        public void JogadorSaiu_Mudou()
        {
            Changed();
            _rows.RemoveAt(1);

            Assert.That(Changed(), Is.True);
        }

        [Test]
        public void DepoisDoReset_Mudou()
        {
            Changed();
            _snapshot.Reset();

            Assert.That(Changed(), Is.True);
        }

        [Test]
        public void SemMudanca_NaoCriaLixo()
        {
            Changed();

            Assert.That(Garbage.IsCreatedBy(() => { Changed(); }), Is.False);
        }
    }
}
