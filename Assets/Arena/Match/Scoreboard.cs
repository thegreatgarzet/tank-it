using System;
using System.Collections.Generic;

namespace Arena.Match
{
    /// <summary>Prepara os dados do placar para a tela.</summary>
    public static class Scoreboard
    {
        /// <summary>Do maior para o menor. No empate, o menor Id vem primeiro, para a ordem não ficar trocando.</summary>
        public static void Rank(List<ScoreRow> rows)
        {
            rows.Sort((a, b) => 
            {
                int result = b.Score.CompareTo(a.Score);
                if (result != 0) return result;

                return a.Id.CompareTo(b.Id);
            });
        }

        /// <summary>Transforma segundos em "minutos:segundos", por exemplo 65 em "1:05".</summary>
        public static string FormatClock(float seconds)
        {
            int total = Math.Max(0, (int)MathF.Ceiling(seconds));
            return $"{total / 60:0}:{total % 60:00}";
        }
    }
}
