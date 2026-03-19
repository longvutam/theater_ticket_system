using Npgsql;

namespace TheaterTicketSystem.API.Repositories;

public class DbConnectionFactory(IConfiguration config)
{
    private readonly string _connectionString =
        config.GetConnectionString("TheaterDB")
        ?? throw new InvalidOperationException("Connection string 'TheaterDB' not found.");

    public NpgsqlConnection Create()
    {
        var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        return conn;
    }
}
