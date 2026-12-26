using Fusion;
using UnityEngine;

namespace Arena.Network
{
    /// <summary>Aparência do jogador: uma cor por jogador e um anel em volta do seu.</summary>
    public class PlayerView : NetworkBehaviour
    {
        [SerializeField] private SpriteRenderer _body;
        [SerializeField] private GameObject _localPlayerRing;

        private static readonly Color[] Colors =
        {
            new Color32(0x4F, 0xC3, 0xF7, 0xFF),
            new Color32(0xFF, 0x8A, 0x65, 0xFF),
            new Color32(0xAE, 0xD5, 0x81, 0xFF),
            new Color32(0xBA, 0x9B, 0xF5, 0xFF),
        };

        public override void Spawned()
        {
            _body.color = Colors[Object.InputAuthority.AsIndex % Colors.Length];
            _localPlayerRing.SetActive(HasInputAuthority);
        }
    }
}
