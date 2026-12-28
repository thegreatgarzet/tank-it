using System;

namespace Arena.Match
{
    /// <summary>Uma linha do placar, só com o que a tela precisa mostrar.</summary>
    public readonly struct ScoreRow : IEquatable<ScoreRow>
    {
        public int Id { get; }
        public int Score { get; }
        public bool IsLocal { get; }
        public bool IsWinner { get; }

        public ScoreRow(int id, int score, bool isLocal = false, bool isWinner = false)
        {
            Id = id;
            Score = score;
            IsLocal = isLocal;
            IsWinner = isWinner;
        }

        // Sem este Equals, comparar duas structs passa por object e cria lixo na memória.
        public bool Equals(ScoreRow other)
        {
            return Id == other.Id && Score == other.Score && IsLocal == other.IsLocal && IsWinner == other.IsWinner;
        }

        public override bool Equals(object other) => other is ScoreRow row && Equals(row);

        public override int GetHashCode() => (Id, Score, IsLocal, IsWinner).GetHashCode();
    }
}
