using Microsoft.Data.Sqlite;

namespace SnakeTrap.DataAccess
{
    /// <summary>
    /// Inicializa la base de datos SQLite y crea las tablas si no existen.
    /// SQLite guarda todo en un solo archivo — ideal para demos y deploys sencillos.
    /// </summary>
    public static class Database
    {
        public static string ConnectionString { get; private set; }

        public static void Initialize(string dbPath = "snaketrap.db")
        {
            ConnectionString = $"Data Source={dbPath}";
            using var con = new SqliteConnection(ConnectionString);
            con.Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                    SessionId TEXT NOT NULL UNIQUE,
                    Username  TEXT NOT NULL,
                    CreatedAt TEXT NOT NULL DEFAULT (datetime('now'))
                );
                CREATE TABLE IF NOT EXISTS Checkpoints (
                    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                    SessionId TEXT NOT NULL,
                    Level     INTEGER NOT NULL,
                    Score     INTEGER NOT NULL DEFAULT 0,
                    SavedAt   TEXT NOT NULL DEFAULT (datetime('now'))
                );
                CREATE TABLE IF NOT EXISTS Leaderboard (
                    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                    SessionId TEXT NOT NULL,
                    Username  TEXT NOT NULL,
                    Score     INTEGER NOT NULL,
                    PlayedAt  TEXT NOT NULL DEFAULT (datetime('now'))
                );
            ";
            cmd.ExecuteNonQuery();
        }
    }
}