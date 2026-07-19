namespace SnakeTrap.Common
{
    public class User
    {
        public int    Id        { get; set; }
        public string SessionId { get; set; }
        public string Username  { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class Checkpoint
    {
        public int    Id        { get; set; }
        public string SessionId { get; set; }
        public int    Level     { get; set; }
        public int    Score     { get; set; }
        public DateTime SavedAt { get; set; }
    }

    public class LeaderboardEntry
    {
        public int    Id        { get; set; }
        public string SessionId { get; set; }
        public string Username  { get; set; }
        public int    Score     { get; set; }
        public DateTime PlayedAt { get; set; }
    }

    // DTOs que llegan desde el frontend (JSON)
    public class RegisterRequest  { public string Username  { get; set; } }
    public class CheckpointRequest { public string SessionId { get; set; } public int Level { get; set; } public int Score { get; set; } }
    public class LeaderboardRequest { public string SessionId { get; set; } public string Username { get; set; } public int Score { get; set; } }
}