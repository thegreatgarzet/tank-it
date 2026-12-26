namespace Arena.Match
{
    /// <summary>Um acerto já validado pelo host.</summary>
    public readonly struct Hit
    {
        public int AttackerId { get; }
        public int TargetId { get; }
        public int Damage { get; }

        public Hit(int attackerId, int targetId, int damage)
        {
            AttackerId = attackerId;
            TargetId = targetId;
            Damage = damage;
        }
    }
}
