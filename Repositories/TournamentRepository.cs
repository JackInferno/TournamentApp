using System.Windows;
using Npgsql;
using TournamentApp.Data;
using TournamentApp.Models;
using TournamentApp.Views;

namespace TournamentApp.Repositories
{
    public static class TournamentRepository
    {
        public static List<Tournament> GetAllSorted()
        {
            using var conn = Db.GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand(
                "SELECT id, name, location, start_date, end_date, description, organizer, status " +
                "FROM Tournaments ORDER BY start_date ASC", conn);

            using var reader = cmd.ExecuteReader();
            var tournaments = new List<Tournament>();
            while (reader.Read())
            {
                tournaments.Add(new Tournament
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Location = reader.IsDBNull(2) ? null : reader.GetString(2),
                    StartDate = reader.IsDBNull(3) ? null : reader.GetDateTime(3),
                    EndDate = reader.IsDBNull(4) ? null : reader.GetDateTime(4),
                    Description = reader.IsDBNull(5) ? null : reader.GetString(5),
                    Organizer = reader.IsDBNull(6) ? null : reader.GetString(6),
                    Status = reader.IsDBNull(7) ? null : reader.GetString(7)
                });
            }
            conn.Close();
            return tournaments;
        }
        public static List<Tournament> GetFiltered(DateTime? start, DateTime? end, string? city, string? status)
        {
            using var conn = Db.GetConnection();
            conn.Open();

            var conditions = new List<string>();
            var cmd = new NpgsqlCommand();

            if (start.HasValue)
            {
                conditions.Add("start_date >= @start");
                cmd.Parameters.AddWithValue("start", start.Value);
            }
            if (end.HasValue)
            {
                conditions.Add("end_date <= @end");
                cmd.Parameters.AddWithValue("end", end.Value);
            }
            if (!string.IsNullOrEmpty(city))
            {
                conditions.Add("location = @loc");
                cmd.Parameters.AddWithValue("loc", city);
            }
            if (!string.IsNullOrEmpty(status))
            {
                conditions.Add("status = @st");
                cmd.Parameters.AddWithValue("st", status);
            }

            var whereClause = conditions.Count > 0 ? $"WHERE {string.Join(" AND ", conditions)}" : "";
            cmd.CommandText = $"SELECT id, name, location, start_date, end_date, description, organizer, status FROM Tournaments {whereClause} ORDER BY start_date ASC";
            cmd.Connection = conn;

            using var reader = cmd.ExecuteReader();
            var result = new List<Tournament>();
            while (reader.Read())
            {
                result.Add(new Tournament
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Location = reader.IsDBNull(2) ? null : reader.GetString(2),
                    StartDate = reader.IsDBNull(3) ? null : reader.GetDateTime(3),
                    EndDate = reader.IsDBNull(4) ? null : reader.GetDateTime(4),
                    Description = reader.IsDBNull(5) ? null : reader.GetString(5),
                    Organizer = reader.IsDBNull(6) ? null : reader.GetString(6),
                    Status = reader.IsDBNull(7) ? "planned" : reader.GetString(7)
                });
            }

            return result;
        }

        public static void UpdateTournamentStatuses()
        {
            using var conn = Db.GetConnection();
            conn.Open();

            using var cmd = new NpgsqlCommand(@"
        UPDATE Tournaments
        SET status = CASE
            WHEN start_date > CURRENT_DATE THEN 'planned'
            WHEN start_date <= CURRENT_DATE AND end_date >= CURRENT_DATE THEN 'active'
            WHEN end_date < CURRENT_DATE THEN 'completed'
            ELSE status
        END
    ", conn);

            cmd.ExecuteNonQuery();
            conn.Close();
        }

        public static void UpdateTournament(Tournament t)
        {
            using var conn = Db.GetConnection();
            conn.Open();

            var cmd = new NpgsqlCommand("UPDATE Tournaments SET name = @n, location = @l, start_date = @s, end_date = @e, description = @d, organizer = @o, status = @st WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("n", t.Name);
            cmd.Parameters.AddWithValue("l", (object?)t.Location ?? DBNull.Value);
            cmd.Parameters.AddWithValue("s", (object?)t.StartDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("e", (object?)t.EndDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("d", (object?)t.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("o", (object?)t.Organizer ?? DBNull.Value);
            cmd.Parameters.AddWithValue("st", t.Status);
            cmd.Parameters.AddWithValue("id", t.Id);
            cmd.ExecuteNonQuery();
        }
        public static void InsertTournament(Tournament t)
        {
            using var conn = Db.GetConnection();
            conn.Open();

            var cmd = new NpgsqlCommand(@"
                INSERT INTO Tournaments (name, location, start_date, end_date, description, organizer, status)
                VALUES (@n, @l, @s, @e, @d, @o, @st)
            ", conn);

            cmd.Parameters.AddWithValue("n", t.Name);
            cmd.Parameters.AddWithValue("l", (object?)t.Location ?? DBNull.Value);
            cmd.Parameters.AddWithValue("s", (object?)t.StartDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("e", (object?)t.EndDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("d", (object?)t.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("o", (object?)t.Organizer ?? DBNull.Value);
            cmd.Parameters.AddWithValue("st", t.Status);

            cmd.ExecuteNonQuery();
        }
    }
}
