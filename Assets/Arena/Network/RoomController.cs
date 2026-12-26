using System;
using System.Linq;
using System.Threading.Tasks;
using Arena.Room;
using Arena.UI;
using Fusion;
using UnityEngine;

namespace Arena.Network
{
    /// <summary>Liga a tela (RoomView) à conexão (RoomConnection).</summary>
    public class RoomController : MonoBehaviour
    {
        [SerializeField] private RoomView _view;
        [SerializeField] private RoomConnection _connection;

        private readonly System.Random _random = new System.Random();

        private void OnEnable()
        {
            _view.CreateClicked += OnCreateClicked;
            _view.JoinClicked += OnJoinClicked;
            _view.LeaveClicked += OnLeaveClicked;
            _connection.Closed += OnClosed;
        }

        private void OnDisable()
        {
            _view.CreateClicked -= OnCreateClicked;
            _view.JoinClicked -= OnJoinClicked;
            _view.LeaveClicked -= OnLeaveClicked;
            _connection.Closed -= OnClosed;
        }

        private void Update()
        {
            if (_connection.InRoom)
            {
                _view.SetPlayerCount(_connection.Runner.ActivePlayers.Count(), RoomConnection.MaxPlayers);
            }
        }

        private async void OnCreateClicked()
        {
            string code = RoomCode.Generate(_random);
            await Open(code, () => _connection.CreateRoom(code));
        }

        private async void OnJoinClicked(string input)
        {
            if (!RoomCode.TryNormalize(input, out string code))
            {
                _view.ShowMenu(RoomMessages.InvalidCode);
                return;
            }

            await Open(code, () => _connection.JoinRoom(code));
        }

        private async void OnLeaveClicked() => await _connection.Leave();

        private async Task Open(string code, Func<Task<StartGameResult>> start)
        {
            _view.ShowBusy(RoomMessages.Connecting);

            try
            {
                StartGameResult result = await start();
                if (result.Ok) _view.ShowRoom(code);
                else _view.ShowMenu(RoomMessages.For(result.ShutdownReason));
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                _view.ShowMenu(exception.Message);
            }
        }

        private void OnClosed(ShutdownReason reason) => _view.ShowMenu(RoomMessages.For(reason));
    }
}
