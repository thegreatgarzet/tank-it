using System.Collections.Generic;
using Fusion;

namespace Arena.Network
{
    public static class RunnerExtensions
    {
        /// <summary>Todos os jogadores que já têm personagem na sala.</summary>
        public static List<PlayerStatus> GetPlayers(this NetworkRunner runner)
        {
            List<PlayerStatus> players = new List<PlayerStatus>();

            foreach (PlayerRef player in runner.ActivePlayers)
            {
                if (runner.TryGetPlayerObject(player, out NetworkObject playerObject))
                {
                    players.Add(playerObject.GetComponent<PlayerStatus>());
                }
            }

            return players;
        }

        /// <summary>A partida da sala, ou null enquanto ela não chega.</summary>
        public static NetworkMatch GetMatch(this NetworkRunner runner) => runner.GetComponent<MatchSpawner>().Current;
    }
}
