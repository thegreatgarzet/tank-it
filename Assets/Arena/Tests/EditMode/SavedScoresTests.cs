using Arena.Match;
using NUnit.Framework;

namespace Arena.Tests
{
    public class SavedScoresTests
    {
        private SavedScores _scores;

        [SetUp]
        public void SetUp() => _scores = new SavedScores();

        [Test]
        public void QuemVoltaNoPrazo_RecebeOsPontos()
        {
            _scores.Save("beto", 7, now: 100f);

            Assert.That(_scores.TryTake("beto", now: 110f, out int score), Is.True);
            Assert.That(score, Is.EqualTo(7));
        }

        [Test]
        public void DepoisDoPrazo_ComecaDoZero()
        {
            _scores.Save("beto", 7, now: 100f);

            Assert.That(_scores.TryTake("beto", 100f + SavedScores.KeepSeconds + 1f, out int score), Is.False);
            Assert.That(score, Is.EqualTo(0));
        }

        [Test]
        public void JogadorNovo_NaoRecebePontosDeOutro()
        {
            _scores.Save("beto", 7, now: 100f);

            Assert.That(_scores.TryTake("caio", 101f, out _), Is.False);
        }

        [Test]
        public void SalvarDeNovo_FicaComOUltimoValor()
        {
            _scores.Save("beto", 7, now: 100f);
            _scores.Save("beto", 8, now: 120f);

            _scores.TryTake("beto", 130f, out int score);

            Assert.That(score, Is.EqualTo(8));
        }

        [Test]
        public void PartidaNova_EsqueceTudo()
        {
            _scores.Save("beto", 7, now: 100f);

            _scores.Clear();

            Assert.That(_scores.TryTake("beto", 101f, out _), Is.False);
        }

        [Test]
        public void PontosSoPodemSerUsadosUmaVez()
        {
            _scores.Save("beto", 7, now: 100f);
            _scores.TryTake("beto", 120f, out int scoreA);
            _scores.TryTake("beto", 120f, out int scoreB);

            Assert.That(scoreA, Is.EqualTo(7));
            Assert.That(scoreB, Is.EqualTo(0));
        }
    }
}
