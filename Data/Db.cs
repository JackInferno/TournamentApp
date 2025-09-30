using Npgsql;

namespace TournamentApp.Data
{
    public static class Db
    {
        private static string connectionString = "Host=localhost;Port=5432;Username=postgres;Password=admin123;Database=tournament_system";

        public static NpgsqlConnection GetConnection()
        {
            var conn = new NpgsqlConnection(connectionString);
            return conn;
        }
    }
}
