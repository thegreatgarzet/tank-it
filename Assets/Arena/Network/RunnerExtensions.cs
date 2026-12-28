using System.Collections.Generic;
using Fusion;

namespace Arena.Network
{
    public static class RunnerExtensions
    {
        /// <summary>
        /// Todos os jogadores com personagem na sala. É sempre a mesma lista, para não criar lixo: só leia.
        /// </summary>
        public static List<PlayerStatus> GetPlayers(this NetworkRunner runner) => runner.GetComponent<MatchSpawner>().Players;

        /// <summary>A partida da sala, ou null enquanto ela não chega.</summary>
        public static NetworkMatch GetMatch(this NetworkRunner runner) => runner.GetComponent<MatchSpawner>().Current;
    }
}
