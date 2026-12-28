using System.Collections.Generic;
using Arena.Match;
using Fusion;

namespace Arena.Network
{
    /// <summary>
    /// Fica no prefab do NetworkRunner. Junta os acertos do tick e, quando todos já jogaram,
    /// aplica as regras de uma vez só. Por isso dois jogadores podem se matar no mesmo tick.
    /// </summary>
    public class CombatResolver : SimulationBehaviour, IAfterTick
    {
        private readonly List<Hit> _hits = new List<Hit>();
        private readonly Dictionary<int, PlayerStatus> _currentPlayerSet = new Dictionary<int, PlayerStatus>();
        private readonly List<PlayerState> _currentPlayerStates = new List<PlayerState>();
        /// <summary>Registra um acerto validado. Só o host chama.</summary>
        public void Add(Hit hit) => _hits.Add(hit);

        /// <summary>O Fusion chama no fim de cada tick, depois do FixedUpdateNetwork de todos.</summary>
        public void AfterTick()
        {
            if (_hits.Count == 0) return;

            foreach(PlayerStatus p in Runner.GetPlayers())
            {
                _currentPlayerStates.Add(p.GetPlayerState());
                _currentPlayerSet.Add(p.Object.InputAuthority.PlayerId, p);
            }

            MatchRules.ResolveTick(_currentPlayerStates, _hits);

            foreach(PlayerState p in _currentPlayerStates)
            {
                _currentPlayerSet[p.Id].Apply(p.Health, p.Score);
            }

            _hits.Clear();
            _currentPlayerSet.Clear();
            _currentPlayerStates.Clear();
        }
    }
}
