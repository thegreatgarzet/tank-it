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
            // A vida nunca fica abaixo de 0, e dano negativo não cura.

            int fixedDamage = 0;

            if (damage > 0)
            {
                fixedDamage = damage;
            }

            int finalHealth = health - fixedDamage;
            if(finalHealth < 0)
            {
                return 0;
            }

            return finalHealth;
        }

        /// <summary>Aplica todos os acertos de um tick e distribui os pontos.</summary>
        public static void ResolveTick(IReadOnlyList<PlayerState> players, IReadOnlyList<Hit> hits)
        {
            // A ordem da lista de acertos não pode mudar o resultado.
            //  - Acerto em quem já estava morto no início do tick não conta.
            //  - Quem morre neste tick ainda acerta quem mirou.
            //  - Cada morte vale 1 ponto para CADA jogador que acertou a vítima neste tick,
            //    mesmo que ele tenha acertado mais de uma vez.

            Dictionary<int, PlayerState> playersDictionary = new Dictionary<int, PlayerState>();
            HashSet<(int, int)> pointMap = new HashSet<(int, int)>();

            List<int> aliveOnTickStart = new List<int>();

            foreach (PlayerState p in players)
            {
                playersDictionary.Add(p.Id, p);
                if (p.IsAlive)
                {
                    aliveOnTickStart.Add(p.Id);
                }
            }

            foreach (Hit h in hits)
            {
                int finalHP = ApplyDamage(playersDictionary[h.TargetId].Health, h.Damage);

                playersDictionary[h.TargetId].Health = finalHP;
            }

            foreach (Hit h in hits)
            {
                if (!playersDictionary[h.TargetId].IsAlive && aliveOnTickStart.Contains(h.TargetId))
                {
                    if (pointMap.Add((h.AttackerId, h.TargetId)))
                    {
                        playersDictionary[h.AttackerId].Score++;
                    }
                }
            }
        }

        /// <summary>Devolve o Id de quem tem a maior pontuação. Com empate, devolve todos os empatados.</summary>
        public static List<int> GetLeaders(IReadOnlyList<PlayerState> players)
        {
            int leaderID = 0;
            int lastScoreChecked = -1;

            List<int> leaders = new List<int>();

            foreach(PlayerState p in players)
            {
                if(p.Score > lastScoreChecked)
                {
                    leaderID = p.Id;
                    lastScoreChecked = p.Score;
                }
            }

            leaders.Add(leaderID);

            foreach (PlayerState p in players)
            {
                if (p.Score == lastScoreChecked && p.Id != leaderID)
                {
                    leaders.Add(p.Id);
                }
            }

            return leaders;
        }

        public static List<int> GetWinners(IReadOnlyList<PlayerState> players)
        {
            List<int> currentLeaders = GetLeaders(players);

            bool allLose = true;

            foreach (PlayerState p in players)
            {
                if (p.Score != 0)
                {
                    allLose = false;
                }
            }

            if (allLose)
            {
                return new List<int>();
            }
            else
            {
                return currentLeaders;
            }
        }
    }
}
