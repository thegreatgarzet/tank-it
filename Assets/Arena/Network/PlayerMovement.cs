using Arena.Movement;
using Fusion;
using UnityEngine;

namespace Arena.Network
{
    /// <summary>Aplica o input e o empurrão ao personagem, tick a tick.</summary>
    [RequireComponent(typeof(NetworkTransform), typeof(PlayerStatus))]
    public class PlayerMovement : NetworkBehaviour
    {
        [Networked] public Vector2 KnockbackVelocity { get; private set; }

        /// <summary>Última direção em que o jogador andou. O empurrão não muda.</summary>
        [Networked] public Vector2 Facing { get; private set; }

        private PlayerStatus _status;

        public override void Spawned()
        {
            _status = GetComponent<PlayerStatus>();

            // Nasce de frente para o centro da arena.
            if (HasStateAuthority) Facing = transform.position.x > 0f ? Vector2.left : Vector2.right;
        }

        /// <summary>Começa um empurrão. Só o host chama, quando um tiro acerta este jogador.</summary>
        public void AddKnockback(Vector2 direction)
        {
            KnockbackVelocity = direction * Knockback.Speed;
        }

        /// <summary>
        /// Roda no host e também no cliente dono do personagem (predição).
        /// Quando chega o estado do host, o Fusion volta para ele e roda este método de novo
        /// para os ticks seguintes (reconciliação).
        /// </summary>
        public override void FixedUpdateNetwork()
        {
            if (!_status.CanMove)
            {
                KnockbackVelocity = Vector2.zero;
                return;
            }

            if(GetInput(out PlayerInputData data))
            {
                Vector2 newPosition = PlayerMotor.Step(transform.position, data.Move, Runner.DeltaTime);

                transform.position = newPosition;

                // Parado, continua virado para o último lado.
                Vector2 direction = data.Move.normalized;
                if (direction != Vector2.zero) Facing = direction;
            }

            transform.position = PlayerMotor.Push(transform.position, KnockbackVelocity, Runner.DeltaTime);
            KnockbackVelocity = Knockback.Decay(KnockbackVelocity, Runner.DeltaTime);
        }
    }
}
