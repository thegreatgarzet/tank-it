using Fusion;
using UnityEngine;

namespace Arena.Network
{
    /// <summary>
    /// Fica no prefab do NetworkRunner. O Fusion chama PlayerJoined e PlayerLeft em TODAS as máquinas.
    /// </summary>
    public class PlayerSpawner : SimulationBehaviour, IPlayerJoined, IPlayerLeft
    {
        [SerializeField] private NetworkObject _playerPrefab;

        private static readonly Vector3[] SpawnPoints =
        {
            new Vector3(-5f, 2.5f),
            new Vector3(5f, -2.5f),
            new Vector3(5f, 2.5f),
            new Vector3(-5f, -2.5f),
        };

        public void PlayerJoined(PlayerRef player)
        {
            if (!Runner.IsServer)
            {
                return;
            }

            Runner.SetPlayerObject(player, Runner.Spawn(_playerPrefab, GetSpawnPoint(player), Quaternion.identity, player));
            
        }

        public void PlayerLeft(PlayerRef player)
        {
            if (!Runner.IsServer)
            {
                return;
            }
            if(Runner.TryGetPlayerObject(player, out NetworkObject playerObject))
            {
                Runner.Despawn(playerObject);
            }
        }

        private static Vector3 GetSpawnPoint(PlayerRef player)
        {
            return SpawnPoints[player.AsIndex % SpawnPoints.Length];
        }
    }
}
