using Microsoft.Data.Sqlite;
using SnakeTrap.Common;

namespace SnakeTrap.DataAccess
{
    public class UserRepository
    {
        public string Create(string username)
        {
            var sessionId = Guid.NewGuid().ToString();
            using var con = new SqliteConnection(Database.ConnectionString);
            con.Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "INSERT INTO Users (SessionId, Username) VALUES (@sid, @name)";
            cmd.Parameters.AddWithValue("@sid",  sessionId);
            cmd.Parameters.AddWithValue("@name", username);
            cmd.ExecuteNonQuery();
            return sessionId;
        }

        public User GetBySession(string sessionId)
        {
            using var con = new SqliteConnection(Database.ConnectionString);
            con.Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT * FROM Users WHERE SessionId = @sid LIMIT 1";
            cmd.Parameters.AddWithValue("@sid", sessionId);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return new User { Id = r.GetInt32(0), SessionId = r.GetString(1), Username = r.GetString(2) };
        }
    }
}