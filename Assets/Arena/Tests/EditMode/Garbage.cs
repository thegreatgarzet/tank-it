using NUnit.Framework;
using UnityEngine.TestTools.Constraints;

namespace Arena.Tests
{
    /// <summary>Diz se uma ação cria lixo na memória.</summary>
    public static class Garbage
    {
        private const int Attempts = 5;

        /// <summary>
        /// Mede mais de uma vez, porque às vezes aparece memória que não é da ação.
        /// Se o lixo for mesmo dela, aparece em todas as tentativas.
        /// </summary>
        public static bool IsCreatedBy(TestDelegate action)
        {
            for (int i = 0; i < Attempts; i++)
            {
                if (!new AllocatingGCMemoryConstraint().ApplyTo(action).IsSuccess) return false;
            }

            return true;
        }
    }
}
