using System;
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
        private int _shownPlayerCount;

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
            if (!_connection.InRoom) return;

            // O texto só é refeito quando o número muda. Antes, criava uma string por quadro.
            int count = _connection.Runner.GetPlayers().Count;
            if (count == _shownPlayerCount) return;

            _shownPlayerCount = count;
            _view.SetPlayerCount(count, RoomConnection.MaxPlayers);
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
                if (result.Ok) ShowRoom(code);
                else _view.ShowMenu(RoomMessages.For(result.ShutdownReason));
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                _view.ShowMenu(exception.Message);
            }
        }

        private void ShowRoom(string code)
        {
            _shownPlayerCount = 0;
            _view.SetCode(code);
            _view.ShowRoom(code);
        }

        private void OnClosed(ShutdownReason reason) => _view.ShowMenu(RoomMessages.For(reason));
    }
}
