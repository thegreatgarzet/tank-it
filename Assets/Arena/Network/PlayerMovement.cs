using Arena.Movement;
using Fusion;
using UnityEngine;

namespace Arena.Network
{
    /// <summary>Aplica o input ao personagem, tick a tick.</summary>
    [RequireComponent(typeof(NetworkTransform))]
    public class PlayerMovement : NetworkBehaviour
    {
        /// <summary>
        /// Roda no host e também no cliente dono do personagem (predição).
        /// Quando chega o estado do host, o Fusion volta para ele e roda este método de novo
        /// para os ticks seguintes (reconciliação).
        /// </summary>
        public override void FixedUpdateNetwork()
        {
            // TODO 3: aqui o personagem anda. É o outro lado do TODO 2: lá você fechou o envelope, aqui você abre.
            //
            // Passo 1 - ABRIR: pegue o PlayerInputData deste tick com GetInput(out ...).
            //   GetInput já existe no NetworkBehaviour. Ele devolve um bool e entrega o dado pelo "out".
            //   Se devolver false, não há input para este personagem neste tick: saia do método com return.
            //
            if(GetInput(out PlayerInputData data))
            {
                Vector2 newPosition = PlayerMotor.Step(transform.position, data.Move, Runner.DeltaTime);

                transform.position = newPosition;
            }
            // Passo 2 - CALCULAR: chame PlayerMotor.Step e guarde a nova posição em um Vector2.
            //   Ele pede três coisas: a posição atual, a direção (o campo Move do input) e o tempo de um tick.
            //   O tempo de um tick está no Runner, que também já existe aqui. Não use Time.deltaTime:
            //   ele muda com o FPS de cada computador, e o host e o cliente chegariam a posições diferentes.
            //
            // Passo 3 - APLICAR: coloque a nova posição em transform.position.
            //   O NetworkTransform deste objeto copia a posição do host para os outros jogadores.
        }
    }
}
