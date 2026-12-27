using Arena.Match;
using Fusion;
using UnityEngine;

namespace Arena.Network
{
    /// <summary>Vida e pontos do jogador. Só o host escreve; os clientes recebem prontos.</summary>
    [RequireComponent(typeof(NetworkTransform), typeof(HitboxRoot))]
    public class PlayerStatus : NetworkBehaviour
    {
        public const int MaxHealth = 100;
        public const float RespawnDelay = 2f;

        [Networked] public int Health { get; private set; }
        [Networked] public int Score { get; private set; }
        [Networked] private TickTimer RespawnTimer { get; set; }

        public bool IsAlive => Health > 0;

        private HitboxRoot _hitboxRoot;
        private Vector3 _spawnPoint;

        public override void Spawned()
        {
            _hitboxRoot = GetComponent<HitboxRoot>();
            _spawnPoint = transform.position;

            if (HasStateAuthority) Health = MaxHealth;
        }

        /// <summary>Grava o resultado do tick. Só o host chama.</summary>
        public void Apply(int health, int score)
        {
            bool diedNow = IsAlive && health <= 0;

            Health = health;
            Score = score;

            if (diedNow)
            {
                RespawnTimer = TickTimer.CreateFromSeconds(Runner, RespawnDelay);
                _hitboxRoot.HitboxRootActive = false;
            }
        }

        public override void FixedUpdateNetwork()
        {
            if (!HasStateAuthority || IsAlive || !RespawnTimer.Expired(Runner)) return;

            Health = MaxHealth;
            _hitboxRoot.HitboxRootActive = true;
            GetComponent<NetworkTransform>().Teleport(_spawnPoint);
        }

        public PlayerState GetPlayerState()
        {
            return new PlayerState(Object.InputAuthority.PlayerId, Health, Score);
        }
    }
}
