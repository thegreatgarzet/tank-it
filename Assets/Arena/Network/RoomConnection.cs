using System;
using System.Threading.Tasks;
using Fusion;
using UnityEngine;

namespace Arena.Network
{
    /// <summary>Cria, encontra e encerra a sala no Fusion. Não conhece a interface.</summary>
    public class RoomConnection : MonoBehaviour
    {
        public const int MaxPlayers = 4;

        [SerializeField] private NetworkRunner _runnerPrefab;

        /// <summary>Avisa quando uma sala que já estava aberta termina, por exemplo se o host cair.</summary>
        public event Action<ShutdownReason> Closed;

        public NetworkRunner Runner { get; private set; }
        public bool InRoom { get; private set; }

        public Task<StartGameResult> CreateRoom(string code)
        {
            StartGameArgs args = new StartGameArgs();

            args.SessionName = code;
            args.GameMode = GameMode.Host;
            args.PlayerCount = MaxPlayers;

            Task<StartGameResult> startRoomTask = StartRunner(args);

            return startRoomTask;
        }

        public Task<StartGameResult> JoinRoom(string code)
        {
            StartGameArgs args = new StartGameArgs();

            args.SessionName = code;
            args.GameMode = GameMode.Client;

            Task<StartGameResult> startRoomTask = StartRunner(args);

            return startRoomTask;
        }

        public async Task Leave()
        {
            if (Runner != null)
            {
                await Runner.Shutdown();
            }
        }

        private async Task<StartGameResult> StartRunner(StartGameArgs args)
        {
            // Um NetworkRunner não pode ser reutilizado depois de encerrado, então cada tentativa cria um novo.
            NetworkRunner runner = Instantiate(_runnerPrefab);
            Runner = runner;
            runner.GetComponent<NetworkEvents>().OnShutdown.AddListener(HandleShutdown);

            StartGameResult result = await runner.StartGame(args);
            InRoom = result.Ok && Runner == runner;
            return result;
        }

        private void HandleShutdown(NetworkRunner runner, ShutdownReason reason)
        {
            if (runner != Runner) return;

            bool wasInRoom = InRoom;
            InRoom = false;
            Runner = null;

            // Falhas ao entrar já voltam no StartGameResult; aqui só interessa a sala que estava aberta.
            if (wasInRoom) Closed?.Invoke(reason);
        }
    }
}
