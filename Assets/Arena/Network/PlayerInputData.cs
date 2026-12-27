using Fusion;
using UnityEngine;

namespace Arena.Network
{
    /// <summary>O que cada jogador envia ao host a cada tick. Só a intenção, nunca a posição.</summary>
    public struct PlayerInputData : INetworkInput
    {
        public Vector2 Move;
    }
}
