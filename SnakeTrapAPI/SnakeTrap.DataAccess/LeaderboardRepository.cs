using Microsoft.Data.Sqlite;
using SnakeTrap.Common;

namespace SnakeTrap.DataAccess
{
    public class LeaderboardRepository
    {
        public void Save(string sessionId, string username, int score)
        {
            using var con = new SqliteConnection(Database.ConnectionString);
            con.Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Leaderboard (SessionId, Username, Score)
                VALUES (@sid, @name, @sc)";
            cmd.Parameters.AddWithValue("@sid",  sessionId);
            cmd.Parameters.AddWithValue("@name", username);
            cmd.Parameters.AddWithValue("@sc",   score);
            cmd.ExecuteNonQuery();
        }

        /// <summary>Top 10 jugadores ordenados por puntaje.</summary>
        public List<LeaderboardEntry> GetTop10()
        {
            using var con = new SqliteConnection(Database.ConnectionString);
            con.Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, SessionId, Username, Score, PlayedAt
                FROM Leaderboard
                ORDER BY Score DESC
                LIMIT 10";
            var list = new List<LeaderboardEntry>();
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new LeaderboardEntry
                {
                    Id        = r.GetInt32(0),
                    SessionId = r.GetString(1),
                    Username  = r.GetString(2),
                    Score     = r.GetInt32(3)
                });
            return list;
        }
    }
}