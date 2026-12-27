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

            // TODO 6: ligue a rede às regras que você escreveu na etapa 1.
            //
            // Passo 1 - LER: para cada PlayerStatus de GetPlayers(), crie um PlayerState (id, vida, pontos).
            //   O id tem que ser o mesmo do TODO 5: Object.InputAuthority.PlayerId.
            //

            foreach(PlayerStatus p in GetPlayers())
            {
                _currentPlayerStates.Add(p.GetPlayerState());
                _currentPlayerSet.Add(p.Object.InputAuthority.PlayerId, p);
            }

            // Passo 2 - RESOLVER: chame MatchRules.ResolveTick com os PlayerState e _hits.
            //
            MatchRules.ResolveTick(_currentPlayerStates, _hits);
            // Passo 3 - GRAVAR: devolva a vida e os pontos de cada um com PlayerStatus.Apply.


            foreach(PlayerState p in _currentPlayerStates)
            {
                _currentPlayerSet[p.Id].Apply(p.Health, p.Score);
            }

            _hits.Clear();
            _currentPlayerSet.Clear();
            _currentPlayerStates.Clear();
        }

        private List<PlayerStatus> GetPlayers()
        {
            List<PlayerStatus> players = new List<PlayerStatus>();

            foreach (PlayerRef player in Runner.ActivePlayers)
            {
                if (Runner.TryGetPlayerObject(player, out NetworkObject playerObject))
                {
                    players.Add(playerObject.GetComponent<PlayerStatus>());
                }
            }

            return players;
        }
    }
}
