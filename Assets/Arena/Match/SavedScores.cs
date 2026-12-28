using System.Collections.Generic;

namespace Arena.Match
{
    /// <summary>
    /// Guarda por um tempo os pontos de quem caiu. A chave identifica a PESSOA, e não o PlayerId,
    /// que muda a cada entrada na sala. O tempo vem de fora, em segundos, para dar para testar.
    /// </summary>
    public class SavedScores
    {
        public const float KeepSeconds = 60f;

        private Dictionary<string, (int, float)> savedScores = new Dictionary<string, (int, float)>();

        /// <summary>Guarda os pontos. Se a chave já existe, o valor novo substitui o antigo.</summary>
        public void Save(string playerKey, int score, float now)
        {
            // TODO 1b: guarde os pontos, que valem até now + KeepSeconds.
            savedScores[playerKey] = (score, now);
        }

        /// <summary>Devolve true e os pontos se ainda valem. Cada valor guardado só pode ser usado uma vez.</summary>
        public bool TryTake(string playerKey, float now, out int score)
        {
            if(savedScores.Remove(playerKey, out (int score, float savedAt) value))
            {
                if(now <= value.savedAt + KeepSeconds)
                {
                    score = value.score;
                    return true;
                }
            }

            score = 0;
            return false;
        }

        /// <summary>Esquece tudo. Uma partida nova não pode devolver pontos da anterior.</summary>
        public void Clear()
        {
            savedScores.Clear();
        }
    }
}
