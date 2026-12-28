namespace Arena.Match
{
    /// <summary>Uma linha do placar, só com o que a tela precisa mostrar.</summary>
    public readonly struct ScoreRow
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
    }
}
