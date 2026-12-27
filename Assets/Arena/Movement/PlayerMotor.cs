using UnityEngine;
using UnityEngine.UIElements;

namespace Arena.Movement
{
    /// <summary>
    /// Calcula o movimento de um tick. O host e o cliente rodam esta mesma função:
    /// com a mesma entrada, o resultado precisa ser o mesmo.
    /// </summary>
    public static class PlayerMotor
    {
        public const float Speed = 6f;
        public const float Radius = 0.5f;

        /// <summary>Área da arena, de parede a parede.</summary>
        public static readonly Rect Bounds = new Rect(-8f, -4.6f, 16f, 8f);

        /// <summary>Devolve a nova posição do jogador depois de um tick.</summary>
        public static Vector2 Step(Vector2 position, Vector2 input, float deltaTime)
        {
            // O tamanho do input nunca vale mais que 1. Isso corrige a diagonal e barra input adulterado.
            Vector2 clampedInput = Vector2.ClampMagnitude(input,1f);

            Vector2 newPos = position + (clampedInput * Speed) * deltaTime;

            newPos = KeepInside(newPos);

            return newPos;
        }

        /// <summary>Move o jogador com uma velocidade qualquer, em unidades por segundo. Usado no knockback.</summary>
        public static Vector2 Push(Vector2 position, Vector2 velocity, float deltaTime)
        {
            // TODO 1: parecido com o Step, mas a velocidade já vem pronta: não há Speed nem limite de tamanho.
            //  - Ande "velocity" unidades por segundo.
            //  - O corpo inteiro continua dentro de Bounds. O Step já faz essa conta: em vez de copiar,
            //    leve o clamp para um método privado (por exemplo KeepInside) e chame dos dois lugares.
            
            return KeepInside(position + (velocity * deltaTime));
        }

        public static Vector2 KeepInside(Vector2 position)
        {
            position.x = Mathf.Clamp(position.x, Bounds.xMin + Radius, Bounds.xMax - Radius);
            position.y = Mathf.Clamp(position.y, Bounds.yMin + Radius, Bounds.yMax - Radius);

            return position;
        }
    }
}
