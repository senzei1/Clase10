using SnakeTrap.Common;
using SnakeTrap.DataAccess;

namespace SnakeTrap.Business
{
    /// <summary>
    /// Lógica de negocio del juego. La API llama a este servicio,
    /// nunca accede directamente a los repositorios.
    /// </summary>
    public class GameService
    {
        private readonly UserRepository        _users    = new();
        private readonly CheckpointRepository  _checkpts = new();
        private readonly LeaderboardRepository _lb       = new();

        // ── Registro ───────────────────────────────────────────────
        public string RegisterPlayer(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("El nombre de usuario es obligatorio.");
            if (username.Length > 20)
                throw new ArgumentException("El nombre no puede superar 20 caracteres.");
            return _users.Create(username.Trim());
        }

        // ── Checkpoints ────────────────────────────────────────────
        public void SaveCheckpoint(string sessionId, int level, int score)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
                throw new ArgumentException("SessionId inválido.");
            if (level < 0 || level > 5)
                throw new ArgumentException("Nivel fuera de rango.");
            _checkpts.Save(sessionId, level, score);
        }

        public Checkpoint GetCheckpoint(string sessionId)
            => _checkpts.Get(sessionId);

        public void DeleteCheckpoints(string sessionId)
            => _checkpts.Delete(sessionId);

        // ── Leaderboard ────────────────────────────────────────────
        public void SaveScore(string sessionId, string username, int score)
        {
            if (score < 0) score = 0;
            _lb.Save(sessionId, username, score);
        }

        public List<LeaderboardEntry> GetLeaderboard()
            => _lb.GetTop10();
    }
}