using System;
using System.Linq;

namespace Arena.Room
{
    /// <summary>Código que os jogadores usam para entrar na mesma sala.</summary>
    public static class RoomCode
    {
        public const int Length = 5;

        // Sem I, L, O, 0 e 1, que são fáceis de confundir ao ditar o código.
        public const string Alphabet = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";

        public static string Generate(Random random)
        {
            var chars = new char[Length];
            for (int i = 0; i < Length; i++)
            {
                chars[i] = Alphabet[random.Next(Alphabet.Length)];
            }

            return new string(chars);
        }

        /// <summary>
        /// Limpa o que o jogador digitou. Devolve false se não puder ser um código válido.
        /// </summary>
        public static bool TryNormalize(string input, out string code)
        {
            if (string.IsNullOrEmpty(input))
            {
                code = null;
                return false;
            }

            string modifiedString = input;
            char[] validChars = Alphabet.ToCharArray();
            modifiedString = modifiedString.Trim().ToUpper();

            if(modifiedString.Length != Length || !modifiedString.All(c => validChars.Contains(c)))
            {
                code = null;
                return false;
            }

            code = modifiedString;

            return true;
        }
    }
}
