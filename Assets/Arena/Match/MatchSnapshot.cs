using System;
using System.Collections.Generic;

namespace Arena.Match
{
    /// <summary>Lembra o que a tela já está mostrando, para ela só ser refeita quando algo mudar.</summary>
    public class MatchSnapshot
    {
        private readonly List<ScoreRow> _rows = new List<ScoreRow>();
        private MatchPhase _phase;
        private int _seconds;
        private bool _isHost;
        private bool _hasValue;

        /// <summary>Esquece o que estava na tela. A próxima chamada de Changed devolve true.</summary>
        public void Reset() => _hasValue = false;

        /// <summary>Devolve true se algo que aparece na tela mudou, e guarda os valores novos.</summary>
        public bool Changed(MatchPhase phase, float secondsLeft, List<ScoreRow> rows, bool isHost)
        {
            // O relógio só mostra segundos inteiros: de 65,9 para 65,2 a tela não muda.
            int seconds = (int)Math.Ceiling(secondsLeft);

            bool rowsChanged = false;

            if(_rows.Count != rows.Count)
            {
                rowsChanged = true;
            }
            else
            {
                for (int i = 0; i < rows.Count; i++)
                {
                    if (!rows[i].Equals(_rows[i]))
                    {
                        rowsChanged = true;
                    }
                }
            }

            if (_hasValue && _phase == phase && _seconds == seconds && _isHost == isHost && !rowsChanged)
            {
                return false;
            }

            _hasValue = true;

            _phase = phase;
            _seconds = seconds;
            _isHost = isHost;
            _rows.Clear();
            _rows.AddRange(rows);

            return true;
        }
    }
}
