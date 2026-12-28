using System;
using System.Collections.Generic;
using Arena.Match;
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

        private readonly SavedScores _savedScores = new SavedScores();

        // Lida na entrada: quando o Fusion avisa que alguém saiu, o token dessa pessoa já não existe.
        private readonly Dictionary<PlayerRef, string> _playerKeys = new Dictionary<PlayerRef, string>();

        public void PlayerJoined(PlayerRef player)
        {
            if (!Runner.IsServer)
            {
                return;
            }

            _playerKeys[player] = ReadKey(player);

            // Quem perde a conexão pode voltar antes de o host notar a queda.
            RemoveOldConnection(player);

            int number = GetFreeNumber();
            NetworkObject playerObject = Runner.Spawn(_playerPrefab, SpawnPoints[number - 1], Quaternion.identity, player,
                (_, spawned) => spawned.GetComponent<PlayerStatus>().SetNumber(number));
            Runner.SetPlayerObject(player, playerObject);

            if (_savedScores.TryTake(_playerKeys[player], Runner.SimulationTime, out int score))
            {
                playerObject.GetComponent<PlayerStatus>().RestoreScore(score);
            }
        }

        public void PlayerLeft(PlayerRef player)
        {
            if (!Runner.IsServer)
            {
                return;
            }
            if(Runner.TryGetPlayerObject(player, out NetworkObject playerObject))
            {
                _savedScores.Save(_playerKeys[player], playerObject.GetComponent<PlayerStatus>(). Score, Runner.SimulationTime);

                Runner.Despawn(playerObject);
            }
        }

        /// <summary>Uma partida nova começa do zero para todos. Só o host chama.</summary>
        public void ForgetSavedScores() => _savedScores.Clear();

        /// <summary>Se a mesma pessoa ainda aparece com outro PlayerId, guarda os pontos e encerra a conexão antiga.</summary>
        private void RemoveOldConnection(PlayerRef player)
        {
            foreach (PlayerRef other in Runner.ActivePlayers)
            {
                if (other == player || !_playerKeys.TryGetValue(other, out string key) || key != _playerKeys[player]) continue;

                // Guarda os pontos e remove o personagem.
                PlayerLeft(other);
                Runner.Disconnect(other);
            }
        }

        /// <summary>A chave da pessoa: o token que ela enviou ao entrar. Sem token, vale o PlayerId.</summary>
        private string ReadKey(PlayerRef player)
        {
            byte[] token = Runner.GetPlayerConnectionToken(player);
            return token != null && token.Length > 0 ? Convert.ToBase64String(token) : $"player-{player.PlayerId}";
        }

        /// <summary>O menor número livre, de 1 a 4. O PlayerId não serve: ele cresce a cada entrada na sala.</summary>
        private int GetFreeNumber()
        {
            int number = 1;
            while (Runner.GetPlayers().Exists(player => player.Number == number)) number++;
            return number;
        }
    }
}
