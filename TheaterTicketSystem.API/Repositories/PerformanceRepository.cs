using Npgsql;
using TheaterTicketSystem.API.DTOs;
using TheaterTicketSystem.API.Models;

namespace TheaterTicketSystem.API.Repositories;

public class PerformanceRepository(DbConnectionFactory db)
{
    public async Task<List<Performance>> SearchAsync(PerformanceSearchParams p)
    {
        const string sql = """
            SELECT id, play_name, start_time, duration_minutes, venue, description, total_seats, created_at
            FROM performances
            WHERE (@name = '' OR LOWER(play_name) LIKE '%' || LOWER(@name) || '%')
              AND (@fromDate::date IS NULL OR start_time::date >= @fromDate::date)
              AND (@toDate::date  IS NULL OR start_time::date <= @toDate::date)
            ORDER BY start_time
            """;

        using var conn = db.Create();
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("name", p.Name ?? "");
        cmd.Parameters.AddWithValue("fromDate", p.FromDate.HasValue ? p.FromDate.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("toDate",   p.ToDate.HasValue  ? p.ToDate.Value  : DBNull.Value);

        var result = new List<Performance>();
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            result.Add(Map(reader));
        return result;
    }

    public async Task<Performance?> GetByIdAsync(int id)
    {
        using var conn = db.Create();
        using var cmd = new NpgsqlCommand(
            "SELECT id, play_name, start_time, duration_minutes, venue, description, total_seats, created_at FROM performances WHERE id = @id",
            conn);
        cmd.Parameters.AddWithValue("id", id);
        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Map(reader) : null;
    }

    public async Task<Performance> CreateAsync(PerformanceCreateDto dto)
    {
        using var conn = db.Create();
        using var cmd = new NpgsqlCommand("""
            INSERT INTO performances (play_name, start_time, duration_minutes, venue, description, total_seats)
            VALUES (@name, @st, @dur, @venue, @desc, @seats)
            RETURNING id, play_name, start_time, duration_minutes, venue, description, total_seats, created_at
            """, conn);
        AddParams(cmd, dto);
        await using var reader = await cmd.ExecuteReaderAsync();
        await reader.ReadAsync();
        return Map(reader);
    }

    public async Task<Performance?> UpdateAsync(int id, PerformanceUpdateDto dto)
    {
        using var conn = db.Create();
        using var cmd = new NpgsqlCommand("""
            UPDATE performances SET
                play_name = @name, start_time = @st, duration_minutes = @dur,
                venue = @venue, description = @desc, total_seats = @seats
            WHERE id = @id
            RETURNING id, play_name, start_time, duration_minutes, venue, description, total_seats, created_at
            """, conn);
        AddParams(cmd, dto);
        cmd.Parameters.AddWithValue("id", id);
        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Map(reader) : null;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var conn = db.Create();
        using var cmd = new NpgsqlCommand("DELETE FROM performances WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    // ------ helpers ------
    private static void AddParams(NpgsqlCommand cmd, PerformanceCreateDto dto)
    {
        cmd.Parameters.AddWithValue("name",  dto.PlayName);
        cmd.Parameters.AddWithValue("st",    dto.StartTime);
        cmd.Parameters.AddWithValue("dur",   dto.DurationMinutes);
        cmd.Parameters.AddWithValue("venue", dto.Venue);
        cmd.Parameters.AddWithValue("desc",  dto.Description);
        cmd.Parameters.AddWithValue("seats", dto.TotalSeats);
    }

    private static Performance Map(NpgsqlDataReader r) => new()
    {
        Id              = r.GetInt32(0),
        PlayName        = r.GetString(1),
        StartTime       = r.GetDateTime(2),
        DurationMinutes = r.GetInt32(3),
        Venue           = r.GetString(4),
        Description     = r.IsDBNull(5) ? "" : r.GetString(5),
        TotalSeats      = r.GetInt32(6),
        CreatedAt       = r.GetDateTime(7),
    };
}
