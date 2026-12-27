using Arena.Movement;
using Fusion;
using UnityEngine;

namespace Arena.Network
{
    /// <summary>Desenha o traço do tiro por um instante, em todas as telas.</summary>
    [RequireComponent(typeof(PlayerCombat))]
    public class ShotView : NetworkBehaviour
    {
        private const float Duration = 0.08f;

        [SerializeField] private LineRenderer _line;

        private PlayerCombat _combat;
        private int _lastShot;
        private float _hideAt;

        public override void Spawned()
        {
            _combat = GetComponent<PlayerCombat>();
            _lastShot = _combat.ShotCount;
        }

        public override void Render()
        {
            if (_combat.ShotCount > _lastShot)
            {
                _line.SetPosition(0, _combat.ShotStart);
                _line.SetPosition(1, StopAtWall(_combat.ShotStart, _combat.ShotEnd));
                _hideAt = Time.time + Duration;
            }

            _lastShot = _combat.ShotCount;
            _line.enabled = Time.time < _hideAt;
        }

        private static Vector2 StopAtWall(Vector2 start, Vector2 end)
        {
            Rect bounds = PlayerMotor.Bounds;
            Vector2 path = end - start;
            float fraction = 1f;

            if (path.x != 0f) fraction = Mathf.Min(fraction, ((path.x > 0f ? bounds.xMax : bounds.xMin) - start.x) / path.x);
            if (path.y != 0f) fraction = Mathf.Min(fraction, ((path.y > 0f ? bounds.yMax : bounds.yMin) - start.y) / path.y);

            return start + path * fraction;
        }
    }
}
