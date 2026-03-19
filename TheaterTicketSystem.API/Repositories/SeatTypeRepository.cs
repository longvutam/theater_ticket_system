using Npgsql;
using TheaterTicketSystem.API.Models;

namespace TheaterTicketSystem.API.Repositories;

public class SeatTypeRepository(DbConnectionFactory db)
{
    public async Task<List<SeatType>> GetAllAsync()
    {
        using var conn = db.Create();
        using var cmd = new NpgsqlCommand("SELECT id, name, price, description FROM seat_types ORDER BY id", conn);
        var result = new List<SeatType>();
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            result.Add(new SeatType
            {
                Id          = reader.GetInt32(0),
                Name        = reader.GetString(1),
                Price       = reader.GetDecimal(2),
                Description = reader.IsDBNull(3) ? "" : reader.GetString(3),
            });
        return result;
    }
}
