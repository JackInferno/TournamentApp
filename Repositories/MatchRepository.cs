using Npgsql;
using TournamentApp.Data;
using TournamentApp.Models;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Diagnostics;

namespace TournamentApp.Repositories
{
    public static class MatchRepository
    {

        public static List<Match> GetAll()
        {
            var matches = new List<Match>();

            try
            {
                using var conn = Db.GetConnection();
                conn.Open();
                using var cmd = new NpgsqlCommand(
                    "SELECT id, tournament_id, participant1_id, participant2_id, score, match_date, round, winner_id FROM Matches", conn);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    matches.Add(new Match
                    {
                        Id = reader.GetInt32(0),
                        TournamentId = reader.GetInt32(1),
                        Participant1Id = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2),
                        Participant2Id = reader.IsDBNull(3) ? (int?)null : reader.GetInt32(3),
                        Score = reader.IsDBNull(4) ? null : reader.GetString(4),
                        MatchDate = reader.IsDBNull(5) ? (DateTime?)null : reader.GetDateTime(5),
                        Round = reader.IsDBNull(6) ? null : reader.GetString(6),
                        WinnerId = reader.IsDBNull(7) ? (int?)null : reader.GetInt32(7)
                    });
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка завантаження матчів: {ex.Message}");
            }

            return matches;
        }
        public static List<Match> GetByTournament(int tournamentId)
        {
            var matches = new List<Match>();

            try
            {
                using var conn = Db.GetConnection();
                conn.Open();

                var sql = @"
            SELECT
                m.id,
                m.tournament_id,
                m.participant1_id,
                u1.full_name,
                m.participant2_id,
                u2.full_name,
                m.score,
                m.match_date,
                m.round,
                m.winner_id
            FROM Matches m
            LEFT JOIN Users u1 ON m.participant1_id = u1.id
            LEFT JOIN Users u2 ON m.participant2_id = u2.id
            WHERE m.tournament_id = @tid
        ";

                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("tid", tournamentId);

                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var match = new Match
                    {
                        Id = reader.GetInt32(0),
                        TournamentId = reader.GetInt32(1),
                        Participant1Id = reader.IsDBNull(2) ? null : reader.GetInt32(2),
                        Participant1Name = reader.IsDBNull(3) ? null : reader.GetString(3),
                        Participant2Id = reader.IsDBNull(4) ? null : reader.GetInt32(4),
                        Participant2Name = reader.IsDBNull(5) ? null : reader.GetString(5),
                        Score = reader.IsDBNull(6) ? null : reader.GetString(6),
                        MatchDate = reader.IsDBNull(7) ? null : reader.GetDateTime(7),
                        Round = reader.IsDBNull(8) ? null : reader.GetString(8),
                        WinnerId = reader.IsDBNull(9) ? null : reader.GetInt32(9)
                    };

                    matches.Add(match);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка завантаження матчів: {ex.Message}");
            }

            return matches;
        }
        public static Match GetById(int id)
        {
            Match match = null;

            try
            {
                using var conn = Db.GetConnection();
                conn.Open();

                var sql = @"
            SELECT id, tournament_id, participant1_id, participant2_id, score, match_date, round, winner_id
            FROM Matches WHERE id = @id";

                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("id", id);

                using var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    match = new Match
                    {
                        Id = reader.GetInt32(0),
                        TournamentId = reader.GetInt32(1),
                        Participant1Id = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2),
                        Participant2Id = reader.IsDBNull(3) ? (int?)null : reader.GetInt32(3),
                        Score = reader.IsDBNull(4) ? null : reader.GetString(4),
                        MatchDate = reader.IsDBNull(5) ? (DateTime?)null : reader.GetDateTime(5),
                        Round = reader.IsDBNull(6) ? null : reader.GetString(6),
                        WinnerId = reader.IsDBNull(7) ? (int?)null : reader.GetInt32(7)
                    };
                }

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка завантаження матчу: {ex.Message}");
            }

            return match;
        }

        public static void InsertMatch(Match match)
        {
            try
            {
                using var conn = Db.GetConnection();
                conn.Open();

                var sql = @"
            INSERT INTO Matches(tournament_id, participant1_id, participant2_id, score, match_date, round, winner_id)
            VALUES (@tournament_id, @p1, @p2, @score, @date, @round, @winner_id)";

                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("tournament_id", match.TournamentId);
                cmd.Parameters.AddWithValue("p1", (object)match.Participant1Id ?? DBNull.Value);
                cmd.Parameters.AddWithValue("p2", (object)match.Participant2Id ?? DBNull.Value);
                cmd.Parameters.AddWithValue("score", (object)match.Score ?? DBNull.Value);
                cmd.Parameters.AddWithValue("date", (object)match.MatchDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("round", (object)match.Round ?? DBNull.Value);
                cmd.Parameters.AddWithValue("winner_id", (object)match.WinnerId ?? DBNull.Value);

                cmd.ExecuteNonQuery();

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка додавання матчу: {ex.Message}");
                throw;
            }
        }

        public static void UpdateMatch(Match match)
        {
            try
            {
                using var conn = Db.GetConnection();
                conn.Open();

                var sql = @"
            UPDATE Matches SET
                participant1_id = @p1,
                participant2_id = @p2,
                score = @score,
                match_date = @date,
                round = @round,
                winner_id = @winner_id
            WHERE id = @id";

                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("p1", (object)match.Participant1Id ?? DBNull.Value);
                cmd.Parameters.AddWithValue("p2", (object)match.Participant2Id ?? DBNull.Value);
                cmd.Parameters.AddWithValue("score", (object)match.Score ?? DBNull.Value);
                cmd.Parameters.AddWithValue("date", (object)match.MatchDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("round", (object)match.Round ?? DBNull.Value);
                cmd.Parameters.AddWithValue("winner_id", (object)match.WinnerId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("id", match.Id);

                cmd.ExecuteNonQuery();

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка оновлення матчу: {ex.Message}");
                throw;
            }
        }
    }
}
