using System;
using System.Collections.Generic;
using System.Linq;
using Arena.Match;
using UnityEngine;
using UnityEngine.UIElements;

namespace Arena.UI
{
    /// <summary>Relógio, placar e avisos da partida. Só mostra o que recebe: não conhece o Fusion.</summary>
    [RequireComponent(typeof(UIDocument))]
    public class MatchView : MonoBehaviour
    {
        private const float DeathNoticeSeconds = 2f;

        public event Action StartClicked;

        private VisualElement _match;
        private VisualElement _scores;
        private Label _clock;
        private Label _title;
        private Label _subtitle;
        private Label _deathNotice;
        private Button _startButton;
        private float _hideNoticeAt;
        private readonly MatchSnapshot _snapshot = new MatchSnapshot();

        private void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            root.pickingMode = PickingMode.Ignore;
            _match = root.Q("match");
            _scores = root.Q("scores");
            _clock = root.Q<Label>("clock");
            _title = root.Q<Label>("title");
            _subtitle = root.Q<Label>("subtitle");
            _deathNotice = root.Q<Label>("death-notice");
            _startButton = root.Q<Button>("start");
            _startButton.clicked += () => StartClicked?.Invoke();

            Hide();
        }

        private void Update() => _deathNotice.EnableInClassList("death-notice--visible", Time.time < _hideNoticeAt);

        public void Hide()
        {
            SetVisible(_match, false);
            _snapshot.Reset();
        }

        public void Show(MatchPhase phase, float secondsLeft, List<ScoreRow> rows, bool isHost)
        {
            if (!_snapshot.Changed(phase, secondsLeft, rows, isHost)) return;

            SetVisible(_match, true);
            ShowScores(rows);

            SetVisible(_clock, phase == MatchPhase.Playing);
            if (phase == MatchPhase.Playing) _clock.text = Scoreboard.FormatClock(secondsLeft);

            _title.text = TitleFor(phase, secondsLeft, rows);
            SetVisible(_title, phase != MatchPhase.Playing);

            bool canStart = phase == MatchPhase.Waiting || phase == MatchPhase.Ended;
            bool enoughPlayers = rows.Count >= MatchFlow.MinPlayers;

            _startButton.text = phase == MatchPhase.Ended ? "Jogar de novo" : "Começar partida";
            _startButton.SetEnabled(enoughPlayers);
            SetVisible(_startButton, canStart && isHost);

            _subtitle.text = !enoughPlayers ? "Esperando mais um jogador" : "Esperando o host começar";
            SetVisible(_subtitle, canStart && !(isHost && enoughPlayers));
        }

        /// <summary>Mostra por um instante que alguém morreu.</summary>
        public void ShowDeath(int playerId)
        {
            _deathNotice.text = $"{NameOf(playerId)} foi eliminado";
            _hideNoticeAt = Time.time + DeathNoticeSeconds;
        }

        private void ShowScores(IReadOnlyList<ScoreRow> rows)
        {
            while (_scores.childCount < rows.Count)
            {
                Label label = new Label();
                label.AddToClassList("score");
                _scores.Add(label);
            }

            for (int i = 0; i < _scores.childCount; i++)
            {
                Label label = (Label)_scores[i];
                SetVisible(label, i < rows.Count);
                if (i >= rows.Count) continue;

                label.text = $"{NameOf(rows[i].Id)}   <b>{rows[i].Score}</b>";
                label.style.borderBottomColor = PlayerColors.For(rows[i].Id);
                label.EnableInClassList("score--local", rows[i].IsLocal);
            }
        }

        private static string TitleFor(MatchPhase phase, float secondsLeft, IReadOnlyList<ScoreRow> rows)
        {
            switch (phase)
            {
                case MatchPhase.Waiting: return "Aquecimento";
                case MatchPhase.Countdown: return Mathf.CeilToInt(secondsLeft).ToString();
                case MatchPhase.Ended: return ResultFor(rows);
                default: return string.Empty;
            }
        }

        private static string ResultFor(IReadOnlyList<ScoreRow> rows)
        {
            List<string> winners = rows.Where(row => row.IsWinner).Select(row => NameOf(row.Id)).ToList();

            if (winners.Count == 0) return "Ninguém venceu";
            if (winners.Count == 1) return $"{winners[0]} venceu!";
            return $"Empate: {string.Join(", ", winners)}";
        }

        private static string NameOf(int playerId) => $"Jogador {playerId}";

        private static void SetVisible(VisualElement element, bool visible)
        {
            element.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
