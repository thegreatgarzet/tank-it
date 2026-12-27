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
        // TODO 4a: declare aqui a velocidade do empurrão, um Vector2 chamado KnockbackVelocity.
        //  Ela precisa voltar junto com a posição quando o Fusion refaz os ticks. Uma variável comum não volta.
        //  Veja como PlayerStatus declara Health.

        private PlayerStatus _status;

        public override void Spawned() => _status = GetComponent<PlayerStatus>();

        /// <summary>Começa um empurrão. Só o host chama, quando um tiro acerta este jogador.</summary>
        public void AddKnockback(Vector2 direction)
        {
            // TODO 4b: guarde em KnockbackVelocity a direção vezes Knockback.Speed.
            KnockbackVelocity = direction * Knockback.Speed;
        }

        /// <summary>
        /// Roda no host e também no cliente dono do personagem (predição).
        /// Quando chega o estado do host, o Fusion volta para ele e roda este método de novo
        /// para os ticks seguintes (reconciliação).
        /// </summary>
        public override void FixedUpdateNetwork()
        {
            // TODO 4c: quem está morto (_status.IsAlive) não anda. Zere o empurrão dele e saia do método.

            if (!_status.IsAlive)
            {
                KnockbackVelocity = Vector2.zero;
                return;
            }

            if(GetInput(out PlayerInputData data))
            {
                Vector2 newPosition = PlayerMotor.Step(transform.position, data.Move, Runner.DeltaTime);

                transform.position = newPosition;
            }

            transform.position = PlayerMotor.Push(transform.position, KnockbackVelocity, Runner.DeltaTime);
            KnockbackVelocity = Knockback.Decay(KnockbackVelocity, Runner.DeltaTime);
            // TODO 4d: aplique o empurrão deste tick com PlayerMotor.Push e depois freie com Knockback.Decay.
            //  Fica fora do if: o empurrão acontece mesmo em um tick sem input.
        }
    }
}
