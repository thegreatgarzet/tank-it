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

            Phase = MatchPhase.Countdown;
            PhaseTimer = TickTimer.CreateFromSeconds(Runner, CountdownSeconds);
        }

        public override void FixedUpdateNetwork()
        {
            if (!HasStateAuthority) return;

            // TODO 4: troque de fase na hora certa. Use PhaseTimer.Expired(Runner) para saber se o tempo acabou.
            //
            // 4a - Contagem: em Countdown, quando o tempo acabar, passe para Playing
            //      e comece um PhaseTimer novo, de MatchSeconds.
            //

            if(PhaseTimer.Expired(Runner) && Phase == MatchPhase.Countdown)
            {
                Phase = MatchPhase.Playing;

                PhaseTimer = TickTimer.CreateFromSeconds(Runner, MatchSeconds);
            }

            // 4b - Fim: em Playing, pergunte a MatchFlow.ShouldEnd se acabou. Se sim, chame EndMatch().
            //      GetPlayerStates(), logo abaixo, já devolve a lista de PlayerState.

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
            // TODO 5: encerre a partida.
            //  - MatchRules.GetWinners, da etapa 1, devolve os ids dos vencedores.
            //  - Para cada PlayerStatus de Runner.GetPlayers(), chame SetWinner(true) ou SetWinner(false).
            //  - Passe para a fase Ended e zere o relógio com TickTimer.None.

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
            // TODO 6: o aviso "Jogador 2 foi eliminado" vai por RPC, porque é um evento passageiro:
            //         quem entrar depois não precisa dele.
            //  1. Crie abaixo um método void RPC_PlayerDied(int playerId), que só dispara o evento PlayerDied.
            //  2. Ponha nele o atributo [Rpc(quem pode enviar, quem recebe)].
            //     Envia: RpcSources.StateAuthority (só o host). Recebe: RpcTargets.All.
            //  3. Chame esse método aqui.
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
