namespace Arena.Match
{
    public sealed class PlayerState
    {
        public int Id { get; }
        public int Health { get; set; }
        public int Score { get; set; }

        public bool IsAlive => Health > 0;

        public PlayerState(int id, int health, int score = 0)
        {
            Id = id;
            Health = health;
            Score = score;
        }
    }
}
