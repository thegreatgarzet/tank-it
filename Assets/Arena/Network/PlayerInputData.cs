using Fusion;
using UnityEngine;

namespace Arena.Network
{
    /// <summary>O que cada jogador envia ao host a cada tick. Só a intenção: nunca a posição nem "acertei".</summary>
    public struct PlayerInputData : INetworkInput
    {
        public Vector2 Move;

        /// <summary>Direção da mira. (0, 0) quando não há mira.</summary>
        public Vector2 Aim;

        /// <summary>O botão de tiro está apertado neste tick.</summary>
        public NetworkBool Fire;
    }
}
