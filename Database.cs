using Npgsql;

namespace ConsoleApp3
{
    public static class Database
    {
        private const string Host = "80.250.189.52";
        private const string Port = "5432";
        private const string DatabaseName = "dbcourse";
        private const string Username = "mardasov_mv";
        private const string Password = "A4%2x$$2Ynr";

        public static string ConnectionString =>
            $"Host={Host};Port={Port};Database={DatabaseName};Username={Username};Password={Password};";

        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(ConnectionString);
        }
    }
}