using System;
using System.Collections.Generic;
using Arena.Match;
using Fusion;

namespace Arena.Network
{
    /// <summary>A partida: fase e relógio. O host cria uma por sala, e só ele escreve.</summary>
    public class NetworkMatch : NetworkBehaviour
    {
        public const float CountdownSeconds = 3f;
        public const float MatchSeconds = 120f;

        [Networked] public MatchPhase Phase { get; private set; }

        // Guarda o tick em que a fase termina, e não o tempo restante. Muda uma vez por fase.
        [Networked] private TickTimer PhaseTimer { get; set; }

        /// <summary>Avisa, em cada máquina, que um jogador morreu.</summary>
        public event Action<int> PlayerDied;

        public float SecondsLeft => PhaseTimer.RemainingTime(Runner) ?? 0f;
        public bool AllowsMovement => Phase == MatchPhase.Waiting || Phase == MatchPhase.Playing;
        public bool AllowsCombat => Phase == MatchPhase.Playing;

        public override void Spawned() => Runner.GetComponent<MatchSpawner>().Current = this;

        /// <summary>Começa uma partida nova. Só funciona no host.</summary>
        public void StartMatch()
        {
            if (!HasStateAuthority || Phase == MatchPhase.Countdown || Phase == MatchPhase.Playing) return;

            List<PlayerStatus> players = Runner.GetPlayers();
            if (players.Count < MatchFlow.MinPlayers) return;

            foreach (PlayerStatus player in players) player.ResetForMatch();
            Runner.GetComponent<PlayerSpawner>().ForgetSavedScores();

            Phase = MatchPhase.Countdown;
            PhaseTimer = TickTimer.CreateFromSeconds(Runner, CountdownSeconds);
        }

        public override void FixedUpdateNetwork()
        {
            if (!HasStateAuthority) return;

            if(PhaseTimer.Expired(Runner) && Phase == MatchPhase.Countdown)
            {
                Phase = MatchPhase.Playing;

                PhaseTimer = TickTimer.CreateFromSeconds(Runner, MatchSeconds);
            }

            if (Phase == MatchPhase.Playing)
            {
                if (MatchFlow.ShouldEnd(GetPlayerStates(), PhaseTimer.Expired(Runner)))
                {
                    EndMatch();
                }
            }
        }

        private void EndMatch()
        {
            List<int> winners = MatchRules.GetWinners(GetPlayerStates());

            foreach (PlayerStatus player in Runner.GetPlayers())
            {
                player.SetWinner(winners.Contains(player.PlayerId));
            }

            Phase = MatchPhase.Ended;

            PhaseTimer = TickTimer.None;
        }

        /// <summary>Avisa a todos que um jogador morreu. Só o host chama.</summary>
        public void AnnounceDeath(int playerId)
        {
            RPC_PlayerDied(playerId);
        }

        [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
        private void RPC_PlayerDied(int playerID)
        {
            PlayerDied?.Invoke(playerID);
        }

        private List<PlayerState> GetPlayerStates()
        {
            List<PlayerState> states = new List<PlayerState>();
            foreach (PlayerStatus player in Runner.GetPlayers()) states.Add(player.GetPlayerState());
            return states;
        }
    }
}
