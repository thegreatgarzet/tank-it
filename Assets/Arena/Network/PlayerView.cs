using Arena.UI;
using Fusion;
using UnityEngine;

namespace Arena.Network
{
    /// <summary>Aparência do jogador: uma cor por jogador, um anel em volta do seu e a barra de vida.</summary>
    public class PlayerView : NetworkBehaviour
    {
        [SerializeField] private SpriteRenderer _body;
        [SerializeField] private GameObject _localPlayerRing;
        [SerializeField] private GameObject _healthBar;
        [SerializeField] private Transform _healthFill;

        private PlayerStatus _status;

        public override void Spawned()
        {
            _status = GetComponent<PlayerStatus>();
            _body.color = PlayerColors.For(_status.PlayerId);
        }

        public override void Render()
        {
            float health = (float)_status.Health / PlayerStatus.MaxHealth;
            _healthFill.localScale = new Vector3(health, 1f, 1f);
            _healthFill.localPosition = new Vector3((health - 1f) / 2f, 0f, 0f); // Esvazia da direita para a esquerda.
            _healthBar.SetActive(_status.IsAlive);

            _body.enabled = _status.IsAlive;
            _localPlayerRing.SetActive(HasInputAuthority && _status.IsAlive);
        }
    }
}
