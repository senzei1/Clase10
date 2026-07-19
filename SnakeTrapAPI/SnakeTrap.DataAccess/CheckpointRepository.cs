using Microsoft.Data.Sqlite;
using SnakeTrap.Common;

namespace SnakeTrap.DataAccess
{
    public class CheckpointRepository
    {
        /// <summary>Guarda o actualiza el checkpoint de la sesión.</summary>
        public void Save(string sessionId, int level, int score)
        {
            using var con = new SqliteConnection(Database.ConnectionString);
            con.Open();
            // Borrar el checkpoint anterior de esta sesión antes de guardar el nuevo
            using var del = con.CreateCommand();
            del.CommandText = "DELETE FROM Checkpoints WHERE SessionId = @sid";
            del.Parameters.AddWithValue("@sid", sessionId);
            del.ExecuteNonQuery();

            using var ins = con.CreateCommand();
            ins.CommandText = "INSERT INTO Checkpoints (SessionId, Level, Score) VALUES (@sid, @lv, @sc)";
            ins.Parameters.AddWithValue("@sid", sessionId);
            ins.Parameters.AddWithValue("@lv",  level);
            ins.Parameters.AddWithValue("@sc",  score);
            ins.ExecuteNonQuery();
        }

        /// <summary>Retorna el checkpoint más reciente de la sesión, o null si no hay.</summary>
        public Checkpoint Get(string sessionId)
        {
            using var con = new SqliteConnection(Database.ConnectionString);
            con.Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT * FROM Checkpoints WHERE SessionId = @sid LIMIT 1";
            cmd.Parameters.AddWithValue("@sid", sessionId);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return new Checkpoint
            {
                Id        = r.GetInt32(0),
                SessionId = r.GetString(1),
                Level     = r.GetInt32(2),
                Score     = r.GetInt32(3)
            };
        }

        /// <summary>Elimina todos los checkpoints de la sesión al terminar el juego.</summary>
        public void Delete(string sessionId)
        {
            using var con = new SqliteConnection(Database.ConnectionString);
            con.Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "DELETE FROM Checkpoints WHERE SessionId = @sid";
            cmd.Parameters.AddWithValue("@sid", sessionId);
            cmd.ExecuteNonQuery();
        }
    }
}