using Npgsql;
using TournamentApp.Data;
using TournamentApp.Models;
using System.Collections.Generic;
using System.Windows;

namespace TournamentApp.Repositories
{
    public static class UserRepository
    {
        public static List<User> GetAll()
        {
            var users = new List<User>();

            using var conn = Db.GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT id, full_name, birth_date, gender, rating FROM Users", conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                users.Add(new User
                {
                    Id = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    BirthDate = reader.GetDateTime(2),
                    Gender = reader.GetString(3)[0],
                    Rating = reader.GetInt32(4)
                });
            }

            conn.Close();
            return users;
        }

        public static void AddToUserRating(int userId, int pointsToAdd)
        {
            using var conn = Db.GetConnection();
            conn.Open();

            using var cmd = new NpgsqlCommand(
                @"UPDATE Users SET rating = rating + @pts WHERE id = @uid", conn);
            cmd.Parameters.AddWithValue("@pts", pointsToAdd);
            cmd.Parameters.AddWithValue("@uid", userId);

            cmd.ExecuteNonQuery();
        }

        public static List<User> GetPlayersByTournament(int tournamentId)
        {
            var users = new List<User>();

            try
            {
                using var conn = Db.GetConnection();
                conn.Open();

                var sql = @"
            SELECT u.id, u.full_name, u.birth_date, u.gender, u.rating
            FROM Users u
            INNER JOIN TournamentPlayers tp ON u.id = tp.user_id
            WHERE tp.tournament_id = @tid";

                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("tid", tournamentId);

                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    users.Add(new User
                    {
                        Id = reader.GetInt32(0),
                        FullName = reader.GetString(1),
                        BirthDate = reader.GetDateTime(2),
                        Gender = reader.GetString(3)[0],
                        Rating = reader.IsDBNull(4) ? 0 : reader.GetInt32(4)
                    });
                }

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка завантаження гравців: {ex.Message}");
            }

            return users;
        }
        public static void InsertUser(User user)
        {
            using var conn = Db.GetConnection();
            conn.Open();

            var sql = @"INSERT INTO Users (full_name, birth_date, gender, rating)
                VALUES (@fullName, @birthDate, @gender, @rating)";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@fullName", user.FullName);
            cmd.Parameters.AddWithValue("@birthDate", user.BirthDate);
            cmd.Parameters.AddWithValue("@gender", user.Gender);
            cmd.Parameters.AddWithValue("@rating", user.Rating);

            cmd.ExecuteNonQuery();
        }

    }
}
