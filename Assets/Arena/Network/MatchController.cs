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

            // TODO 7: traduza a rede para a tela. A MatchView não pode receber nada do Fusion.
            //  1. Crie uma List<ScoreRow> com uma linha para cada jogador de _match.Runner.GetPlayers().
            //     PlayerStatus tem PlayerId, Score, HasInputAuthority (é o jogador deste computador?) e IsWinner.
            //  2. Ordene com Scoreboard.Rank.
            //  3. Chame _view.Show(fase, segundos restantes, linhas, é o host?).
            //     A fase e os segundos estão em _match. Para o host, use _match.HasStateAuthority.
            List<ScoreRow> scoreRows = new List<ScoreRow>();

            foreach (PlayerStatus player in _match.Runner.GetPlayers())
            {
                scoreRows.Add(new ScoreRow(player.Object.InputAuthority.PlayerId, player.Score, player.HasInputAuthority, player.IsWinner));
            }

            scoreRows = Scoreboard.Rank(scoreRows);

            _view.Show(_match.Phase, _match.SecondsLeft, scoreRows, _match.HasStateAuthority);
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
