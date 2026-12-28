using System.Collections.Generic;
using Arena.Match;
using Arena.UI;
using UnityEngine;

namespace Arena.Network
{
    /// <summary>Liga a partida (NetworkMatch) à tela (MatchView). É o único que conhece os dois lados.</summary>
    public class MatchController : MonoBehaviour
    {
        [SerializeField] private MatchView _view;
        [SerializeField] private RoomConnection _connection;

        private NetworkMatch _match;

        private readonly List<ScoreRow> _scoreRows = new List<ScoreRow>();

        private void OnEnable() => _view.StartClicked += OnStartClicked;

        private void OnDisable()
        {
            _view.StartClicked -= OnStartClicked;
            SetMatch(null);
        }

        private void Update()
        {
            SetMatch(_connection.InRoom ? _connection.Runner.GetMatch() : null);

            if (_match == null)
            {
                _view.Hide();
                return;
            }

            _scoreRows.Clear();

            foreach (PlayerStatus player in _match.Runner.GetPlayers())
            {
                _scoreRows.Add(new ScoreRow(player.Number, player.Score, player.HasInputAuthority, player.IsWinner));
            }

            Scoreboard.Rank(_scoreRows);

            _view.Show(_match.Phase, _match.SecondsLeft, _scoreRows, _match.HasStateAuthority);
        }

        private void OnStartClicked()
        {
            if (_match != null) _match.StartMatch();
        }

        private void SetMatch(NetworkMatch match)
        {
            if (ReferenceEquals(_match, match)) return;

            if (!ReferenceEquals(_match, null)) _match.PlayerDied -= _view.ShowDeath;
            _match = match;
            if (!ReferenceEquals(_match, null)) _match.PlayerDied += _view.ShowDeath;
        }
    }
}
