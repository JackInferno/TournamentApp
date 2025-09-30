using Npgsql;
using TournamentApp.Data;
using TournamentApp.Models;
using System.Collections.Generic;
using System.Windows;

namespace TournamentApp.Repositories
{
    public static class ResultRepository
    {
        public static List<Result> GetByTournament(int tournamentId)
        {
            using var conn = Db.GetConnection();
            conn.Open();
            var sql = @"SELECT tournament_id, participant_id, place, points FROM Results WHERE tournament_id = @tournamentId";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@tournamentId", tournamentId);
            var results = new List<Result>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                results.Add(new Result
                {
                    TournamentId = reader.GetInt32(0),
                    ParticipantId = reader.GetInt32(1),
                    Place = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
                    Points = reader.IsDBNull(3) ? 0 : reader.GetInt32(3)
                });
            }
            return results;
        }

        public static void AddOrUpdatePoints(int tournamentId, int participantId, int pointsToAdd)
        {
            using var conn = Db.GetConnection();
            conn.Open();
            using var checkCmd = new NpgsqlCommand(
                @"SELECT id, points FROM Results 
          WHERE tournament_id = @tid AND participant_id = @pid", conn);
            checkCmd.Parameters.AddWithValue("@tid", tournamentId);
            checkCmd.Parameters.AddWithValue("@pid", participantId);
            using var reader = checkCmd.ExecuteReader();
            if (reader.Read())
            {
                int id = reader.GetInt32(0);
                int existingPoints = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                reader.Close();
                using var updateCmd = new NpgsqlCommand(
                    "UPDATE Results SET points = @pts WHERE id = @id", conn);
                updateCmd.Parameters.AddWithValue("@pts", existingPoints + pointsToAdd);
                updateCmd.Parameters.AddWithValue("@id", id);
                updateCmd.ExecuteNonQuery();
            }
            else
            {
                reader.Close();
                using var insertCmd = new NpgsqlCommand(
                    "INSERT INTO Results (tournament_id, participant_id, points) VALUES (@tid, @pid, @pts)", conn);
                insertCmd.Parameters.AddWithValue("@tid", tournamentId);
                insertCmd.Parameters.AddWithValue("@pid", participantId);
                insertCmd.Parameters.AddWithValue("@pts", pointsToAdd);
                insertCmd.ExecuteNonQuery();
            }
        }
    }
}