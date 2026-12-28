using System.Collections.Generic;

namespace Arena.Match
{
    /// <summary>Quando a partida pode começar e quando ela termina.</summary>
    public static class MatchFlow
    {
        public const int MinPlayers = 2;
        public const int ScoreLimit = 10;

        /// <summary>A partida acaba quando o tempo termina ou quando alguém chega a ScoreLimit.</summary>
        public static bool ShouldEnd(IReadOnlyList<PlayerState> players, bool timeExpired)
        {
            // TODO 1: devolva true se o tempo acabou OU se algum jogador tem ScoreLimit pontos ou mais.
            foreach (PlayerState p in players)
            {
                if(p.Score >= ScoreLimit)
                {
                    return true;
                }
            }

            return timeExpired;
        }
    }
}
