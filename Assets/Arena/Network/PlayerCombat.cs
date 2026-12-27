using Arena.Match;
using Fusion;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Arena.Network
{
    /// <summary>O tiro. O dono prevê o disparo na hora; só o host decide se houve dano.</summary>
    [RequireComponent(typeof(PlayerStatus))]
    public class PlayerCombat : NetworkBehaviour
    {
        public const int Damage = 25;
        public const float FireInterval = 0.3f;
        public const float Range = 10f;

        // Ignora quem atirou e usa a posição exata entre dois ticks, como na tela de quem atirou.
        private const HitOptions Options = HitOptions.IgnoreInputAuthority | HitOptions.SubtickAccuracy;

        [Networked] private TickTimer Cooldown { get; set; }

        // Último tiro, para desenhar o traço em todas as telas.
        [Networked] public int ShotCount { get; private set; }
        [Networked] public Vector2 ShotStart { get; private set; }
        [Networked] public Vector2 ShotEnd { get; private set; }

        private PlayerStatus _status;
        private CombatResolver _resolver;

        public override void Spawned()
        {
            _status = GetComponent<PlayerStatus>();
            _resolver = Runner.GetComponent<CombatResolver>();
        }

        /// <summary>Roda no host e no dono do personagem, como o movimento.</summary>
        public override void FixedUpdateNetwork()
        {
            if (!_status.IsAlive || !GetInput(out PlayerInputData data) || !data.Fire) return;

            // Normaliza de novo: o valor veio do cliente e pode estar adulterado.
            Vector2 direction = data.Aim.normalized;
            if (direction == Vector2.zero) return;

            // TODO 5: dispare. São três passos, e só o último é exclusivo do host.
            //
            // Passo 1 - CADÊNCIA: se o Cooldown ainda está correndo, saia. Senão, comece outro de FireInterval segundos.
            //   Métodos: Cooldown.ExpiredOrNotRunning(Runner) e TickTimer.CreateFromSeconds(Runner, ...).

            if (!Cooldown.ExpiredOrNotRunning(Runner))
            {
                return;
            }

            // Passo 2 - RAIO: chame FindTarget (logo abaixo). Ele devolve se acertou alguém e já desenha o traço.
            //

            if(FindTarget(direction, out PlayerStatus target) && Runner.IsServer)
            {
                _resolver.Add(new Hit(_status.Object.InputAuthority.PlayerId, target.Object.InputAuthority.PlayerId, Damage));
                target.GetComponent<PlayerMovement>().AddKnockback(direction);
            }

            Cooldown = TickTimer.CreateFromSeconds(Runner, FireInterval);
            // Passo 3 - DANO: se acertou E esta máquina é o host, registre o acerto:
            //   - _resolver.Add(new Hit(quem atirou, quem levou, Damage)). O id de um jogador é Object.InputAuthority.PlayerId.
            //   - AddKnockback(direction) no PlayerMovement do alvo.
            //   Não mexa em Health aqui: o tick ainda não acabou, e outro jogador pode estar atirando nele também.

        }

        /// <summary>
        /// Lança o raio com lag compensation: no host, os alvos voltam para onde quem atirou os via.
        /// </summary>
        private bool FindTarget(Vector2 direction, out PlayerStatus target)
        {
            Vector2 start = transform.position;
            bool found = Runner.LagCompensation.Raycast(
                start, direction, Range, Object.InputAuthority, out LagCompensatedHit hit, options: Options);

            target = found ? hit.Hitbox.Root.GetComponent<PlayerStatus>() : null;

            ShotStart = start;
            ShotEnd = found ? (Vector2)hit.Point : start + direction * Range;
            ShotCount++;
            return found;
        }
    }
}
