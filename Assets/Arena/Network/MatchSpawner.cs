using System.Collections.Generic;
using Fusion;
using UnityEngine;

namespace Arena.Network
{
    /// <summary>Fica no prefab do NetworkRunner. O host cria a partida da sala, e todos a encontram por aqui.</summary>
    public class MatchSpawner : SimulationBehaviour, IPlayerJoined
    {
        [SerializeField] private NetworkMatch _matchPrefab;

        /// <summary>A partida desta sala, ou null enquanto ela não chega.</summary>
        public NetworkMatch Current { get; set; }

        /// <summary>Os personagens desta sala. Cada um entra ao nascer e sai ao ser removido.</summary>
        public List<PlayerStatus> Players { get; } = new List<PlayerStatus>();

        public void PlayerJoined(PlayerRef player)
        {
            if (Runner.IsServer && player == Runner.LocalPlayer) Runner.Spawn(_matchPrefab);
        }
    }
}
