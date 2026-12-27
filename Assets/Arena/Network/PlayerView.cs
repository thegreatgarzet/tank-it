using Fusion;
using UnityEngine;

namespace Arena.Network
{
    /// <summary>Aparência do jogador: uma cor por jogador, um anel em volta do seu e a vida na transparência.</summary>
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

        private PlayerStatus _status;

        public override void Spawned()
        {
            _status = GetComponent<PlayerStatus>();
            _body.color = Colors[Object.InputAuthority.AsIndex % Colors.Length];
        }

        public override void Render()
        {
            // Provisório: a barra de vida e o placar entram na etapa 5.
            Color color = _body.color;
            color.a = Mathf.Lerp(0.25f, 1f, (float)_status.Health / PlayerStatus.MaxHealth);
            _body.color = color;

            _body.enabled = _status.IsAlive;
            _localPlayerRing.SetActive(HasInputAuthority && _status.IsAlive);
        }
    }
}
