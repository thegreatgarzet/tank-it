using System;
using System.Collections.Generic;
using System.Linq;

namespace Arena.Match
{
    /// <summary>Prepara os dados do placar para a tela.</summary>
    public static class Scoreboard
    {
        /// <summary>Do maior para o menor. No empate, o menor Id vem primeiro, para a ordem não ficar trocando.</summary>
        public static List<ScoreRow> Rank(IReadOnlyList<ScoreRow> rows)
        {
            // TODO 2: devolva uma lista nova, ordenada. Não mude a lista recebida.
            //  - Dica: o LINQ (using System.Linq) tem OrderByDescending, ThenBy e ToList.
            return rows.OrderByDescending(row => row.Score).ThenBy(row => row.Id).ToList();
        }

        /// <summary>Transforma segundos em "minutos:segundos", por exemplo 65 em "1:05".</summary>
        public static string FormatClock(float seconds)
        {
            // TODO 3: monte o texto do relógio.
            //  - Arredonde para CIMA: com 0,4 segundo ainda aparece "0:01". O "0:00" só aparece no fim de verdade.
            //  - Tempo negativo vira "0:00".
            //  - Os segundos têm sempre dois dígitos: em uma string com $, use {valor:00}.
            int total = Math.Max(0, (int)MathF.Ceiling(seconds));
            return $"{total / 60:0}:{total % 60:00}";
        }
    }
}
