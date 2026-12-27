using UnityEngine;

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
            // TODO 1:
            //  - Ande Speed unidades por segundo na direção do input.
            //  - O tamanho do input nunca vale mais que 1. Isso corrige a diagonal e barra input adulterado.
            //    Um input menor que 1 (analógico pela metade) continua mais lento.
            //  - O corpo inteiro fica dentro de Bounds: considere o Radius.

            Vector2 clampedInput = Vector2.ClampMagnitude(input,1f);

            Vector2 newPos = position + (clampedInput * Speed) * deltaTime;

            newPos.x = Mathf.Clamp(newPos.x, Bounds.xMin + Radius, Bounds.xMax - Radius);
            newPos.y = Mathf.Clamp(newPos.y, Bounds.yMin + Radius, Bounds.yMax - Radius);

            return newPos;
        }
    }
}
