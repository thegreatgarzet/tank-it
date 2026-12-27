using UnityEngine;

namespace Arena.Movement
{
    /// <summary>O empurrão de quem leva um tiro: começa forte e freia até parar.</summary>
    public static class Knockback
    {
        /// <summary>Velocidade no instante do tiro, em unidades por segundo.</summary>
        public const float Speed = 12f;

        /// <summary>Quanto a velocidade cai a cada segundo.</summary>
        public const float Deceleration = 40f;

        /// <summary>Devolve a velocidade do empurrão depois de um tick de freio.</summary>
        public static Vector2 Decay(Vector2 velocity, float deltaTime)
        {
            // TODO 2: diminua o tamanho da velocidade em Deceleration * deltaTime, sem mudar a direção.
            //  - Ela para em zero: nunca passa dele e volta no sentido contrário.
            //  - Dica: o Vector2 tem um método que anda de um valor até outro com um passo máximo.
            return Vector2.MoveTowards(velocity, Vector2.zero, Deceleration * deltaTime);
        }
    }
}
