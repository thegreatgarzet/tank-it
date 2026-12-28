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

        /// <summary>De 1 a 4: define o nome, a cor e o ponto de nascimento.</summary>
        [Networked] public int Number { get; private set; }
        [Networked] public int Health { get; private set; }
        [Networked] public int Score { get; private set; }
        [Networked] public NetworkBool IsWinner { get; private set; }
        [Networked] private TickTimer RespawnTimer { get; set; }

        public int PlayerId => Object.InputAuthority.PlayerId;
        public bool IsAlive => Health > 0;

        // Sem partida ainda (objeto a caminho), ninguém anda nem atira.
        public bool CanMove => IsAlive && Runner.GetMatch() != null && Runner.GetMatch().AllowsMovement;
        public bool CanFight => IsAlive && Runner.GetMatch() != null && Runner.GetMatch().AllowsCombat;

        private HitboxRoot _hitboxRoot;
        private Vector3 _spawnPoint;

        public override void Spawned()
        {
            _hitboxRoot = GetComponent<HitboxRoot>();
            _spawnPoint = transform.position;

            if (HasStateAuthority) Health = MaxHealth;

            Runner.GetPlayers().Add(this);
        }

        public override void Despawned(NetworkRunner runner, bool hasState) => runner.GetPlayers().Remove(this);

        /// <summary>Devolve os pontos de quem caiu e voltou. Só o host chama.</summary>
        public void RestoreScore(int score) => Score = score;

        /// <summary>Só o host chama, ao criar o personagem.</summary>
        public void SetNumber(int number) => Number = number;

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
                Runner.GetMatch().AnnounceDeath(Number);
            }
        }

        public override void FixedUpdateNetwork()
        {
            if (!HasStateAuthority || IsAlive || !RespawnTimer.Expired(Runner)) return;

            Respawn();
        }

        /// <summary>Volta ao começo para uma partida nova. Só o host chama.</summary>
        public void ResetForMatch()
        {
            Score = 0;
            IsWinner = false;
            Respawn();
        }

        /// <summary>Marca o resultado no fim da partida. Só o host chama.</summary>
        public void SetWinner(bool isWinner) => IsWinner = isWinner;

        private void Respawn()
        {
            Health = MaxHealth;
            _hitboxRoot.HitboxRootActive = true;
            GetComponent<NetworkTransform>().Teleport(_spawnPoint);
        }

        public PlayerState GetPlayerState()
        {
            return new PlayerState(PlayerId, Health, Score);
        }
    }
}
