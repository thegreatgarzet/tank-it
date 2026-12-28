using System.Collections.Generic;
using System.Linq;
using Arena.Match;
using NUnit.Framework;
using UnityEngine.TestTools.Constraints;
using Is = NUnit.Framework.Is;

namespace Arena.Tests
{
    public class MatchFlowTests
    {
        // --- ShouldEnd ---

        [TestCase(0, 9, false, false, TestName = "Com tempo e sem limite, continua")]
        [TestCase(0, 0, true, true, TestName = "Tempo esgotado termina")]
        [TestCase(3, 10, false, true, TestName = "Limite de pontos termina")]
        [TestCase(3, 11, false, true, TestName = "Passar do limite também termina")]
        public void ShouldEnd(int scoreAna, int scoreBeto, bool timeExpired, bool expected)
        {
            var players = new[] { new PlayerState(1, 100, scoreAna), new PlayerState(2, 100, scoreBeto) };

            Assert.That(MatchFlow.ShouldEnd(players, timeExpired), Is.EqualTo(expected));
        }

        [Test]
        public void DoisChegamAoLimiteNoMesmoTick_OsDoisVencem()
        {
            PlayerState[] players = new[] { new PlayerState(1, 25, 9), new PlayerState(2, 25, 9) };
            Hit[] hits = new Hit[] { new Hit(1, 2, 25), new Hit(2, 1, 25) };

            MatchRules.ResolveTick(players, hits);

            bool shouldEnd = MatchFlow.ShouldEnd(players, false);
            List<int> winners = MatchRules.GetWinners(players);

            Assert.That(shouldEnd, Is.True);
            Assert.That(winners, Is.EquivalentTo(new[] { 1, 2 }));
        }

        // --- Rank ---

        [Test]
        public void Rank_MaiorPrimeiro_EmpatePeloMenorId()
        {
            var rows = new List<ScoreRow> { new ScoreRow(3, 2), new ScoreRow(2, 5), new ScoreRow(1, 2) };

            Scoreboard.Rank(rows);

            Assert.That(rows.Select(row => row.Id), Is.EqualTo(new[] { 2, 1, 3 }));
        }

        [Test]
        public void Rank_NaoCriaLixo()
        {
            var rows = new List<ScoreRow> { new ScoreRow(3, 2), new ScoreRow(2, 5), new ScoreRow(1, 2) };
            Scoreboard.Rank(rows);

            Assert.That(Garbage.IsCreatedBy(() => { Scoreboard.Rank(rows); }), Is.False);
        }

        // --- FormatClock ---

        [TestCase(120f, "2:00", TestName = "Dois minutos")]
        [TestCase(65f, "1:05", TestName = "Segundos com dois dígitos")]
        [TestCase(59.2f, "1:00", TestName = "Arredonda para cima")]
        [TestCase(0.4f, "0:01", TestName = "Ainda resta um pouco")]
        [TestCase(0f, "0:00", TestName = "Tempo zerado")]
        [TestCase(-3f, "0:00", TestName = "Tempo negativo vira zero")]
        public void FormatClock(float seconds, string expected)
        {
            Assert.That(Scoreboard.FormatClock(seconds), Is.EqualTo(expected));
        }
    }
}
