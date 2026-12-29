using AotServiceProvider;
using System;
using System.Threading.Tasks;

namespace Authi.Server.Database
{
    [Service]
    internal interface IDatabase
    {
        IDatabaseScope CreateScope();
        Task<long> GetSizeAsync();
        Task<bool> CanConnectAsync(string connectionString);
    }

    internal class Database : IDatabase
    {
        public IDatabaseScope CreateScope()
        {
            return new DatabaseScope();
        }

        public async Task<long> GetSizeAsync()
        {
            var configuration = AotServiceProvider.Services.Current.Get<Services.IConfiguration>();
            await using var connection = new MySqlConnector.MySqlConnection(configuration.ConnectionString);
            await connection.OpenAsync();

            await using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT COALESCE(SUM(data_length + index_length), 0)
                FROM information_schema.tables
                WHERE table_schema = DATABASE()
                """;

            return Convert.ToInt64(await command.ExecuteScalarAsync());
        }

        public async Task<bool> CanConnectAsync(string connectionString)
        {
            try
            {
                var parsed = new MySqlConnector.MySqlConnectionStringBuilder(connectionString);
                if (string.IsNullOrWhiteSpace(parsed.Server) ||
                    parsed.Server.Contains('/') ||
                    parsed.Server.Contains('\\'))
                {
                    return false;
                }

                var builder = new MySqlConnector.MySqlConnectionStringBuilder
                {
                    Server = parsed.Server,
                    Database = parsed.Database,
                    UserID = parsed.UserID,
                    Password = parsed.Password,
                };

                await using var connection = new MySqlConnector.MySqlConnection(builder.ConnectionString);
                await connection.OpenAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
