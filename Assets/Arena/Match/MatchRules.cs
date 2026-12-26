using System;
using System.Collections.Generic;

namespace Arena.Match
{
    /// <summary>Regras da partida. Só o host vai chamar esta classe.</summary>
    public static class MatchRules
    {
        /// <summary>Devolve a vida depois do dano.</summary>
        public static int ApplyDamage(int health, int damage)
        {
            // TODO 1: a vida nunca fica abaixo de 0, e dano negativo não cura.
            throw new NotImplementedException("TODO 1: ApplyDamage");
        }

        /// <summary>Aplica todos os acertos de um tick e distribui os pontos.</summary>
        public static void ResolveTick(IReadOnlyList<PlayerState> players, IReadOnlyList<Hit> hits)
        {
            // TODO 2: a ordem da lista de acertos não pode mudar o resultado.
            //  - Acerto em quem já estava morto no início do tick não conta.
            //  - Quem morre neste tick ainda acerta quem mirou.
            //  - Cada morte vale 1 ponto para CADA jogador que acertou a vítima neste tick,
            //    mesmo que ele tenha acertado mais de uma vez.
            throw new NotImplementedException("TODO 2: ResolveTick");
        }

        /// <summary>Devolve o Id de quem tem a maior pontuação. Com empate, devolve todos os empatados.</summary>
        public static List<int> GetLeaders(IReadOnlyList<PlayerState> players)
        {
            // TODO 3
            throw new NotImplementedException("TODO 3: GetLeaders");
        }
    }
}
