using Arena.Movement;
using Arena.UI;
using Fusion;
using UnityEngine;

namespace Arena.Network
{
    /// <summary>
    /// Aparência do jogador: o tanque na cor dele, um anel em volta do seu e a barra de vida.
    /// O corpo vira para onde o jogador anda e o canhão, para onde ele mira.
    /// </summary>
    public class PlayerView : NetworkBehaviour
    {
        private const float BodyTurnSpeed = 720f; // Graus por segundo.
        private const float HealthBarDistance = 0.85f;
        private const float HealthBarMargin = 0.15f;

        [SerializeField] private SpriteRenderer _body;
        [SerializeField] private SpriteRenderer _turret;
        [SerializeField] private GameObject _localPlayerRing;
        [SerializeField] private GameObject _healthBar;
        [SerializeField] private Transform _healthFill;

        private PlayerStatus _status;
        private PlayerMovement _movement;
        private PlayerCombat _combat;
        private PropertyReader<Vector2> _aimReader;

        public override void Spawned()
        {
            _status = GetComponent<PlayerStatus>();
            _movement = GetComponent<PlayerMovement>();
            _combat = GetComponent<PlayerCombat>();
            _aimReader = GetPropertyReader<Vector2>(typeof(PlayerCombat), nameof(PlayerCombat.AimDirection));

            Color color = PlayerColors.For(_status.Number);
            _body.color = color;
            _turret.color = color;

            _body.transform.rotation = LookAt(_movement.Facing);
            _turret.transform.rotation = LookAt(_combat.AimDirection);
        }

        public override void Render()
        {
            float health = (float)_status.Health / PlayerStatus.MaxHealth;
            _healthFill.localScale = new Vector3(health, 1f, 1f);
            _healthFill.localPosition = new Vector3((health - 1f) / 2f, 0f, 0f); // Esvazia da direita para a esquerda.
            _healthBar.SetActive(_status.IsAlive);
            PlaceHealthBar();

            _body.enabled = _status.IsAlive;
            _turret.enabled = _status.IsAlive;
            Turn();
            _localPlayerRing.SetActive(HasInputAuthority && _status.IsAlive);
        }

        // Fica acima do tanque. Perto da parede de cima, vai para baixo, para não cobrir o placar.
        private void PlaceHealthBar()
        {
            bool fitsAbove = transform.position.y + HealthBarDistance + HealthBarMargin < PlayerMotor.Bounds.yMax;
            _healthBar.transform.localPosition = new Vector3(0f, fitsAbove ? HealthBarDistance : -HealthBarDistance, 0f);
        }

        private void Turn()
        {
            // O teclado muda de direção de uma vez, então o corpo gira aos poucos até ela.
            _body.transform.rotation = Quaternion.RotateTowards(
                _body.transform.rotation, LookAt(_movement.Facing), BodyTurnSpeed * Time.deltaTime);

            // A mira chega uma vez por tick. O interpolador calcula o valor entre dois ticks, para o canhão não girar aos trancos.
            var interpolator = new NetworkBehaviourBufferInterpolator(_combat);
            Vector2 aim = interpolator ? interpolator.Vector2(_aimReader) : _combat.AimDirection;
            if (aim != Vector2.zero) _turret.transform.rotation = LookAt(aim);
        }

        // Os desenhos apontam para a direita, que é o ângulo zero.
        private static Quaternion LookAt(Vector2 direction)
        {
            return Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
        }
    }
}
