using Npgsql;
using TheaterTicketSystem.API.DTOs;
using TheaterTicketSystem.API.Models;

namespace TheaterTicketSystem.API.Repositories;

public class BookingRepository(DbConnectionFactory db)
{
    public async Task<List<Booking>> GetAllAsync()
    {
        const string sql = """
            SELECT b.id,
                   b.performance_id,
                   p.play_name,
                   TO_CHAR(p.start_time, 'DD/MM/YYYY HH24:MI') AS start_str,
                   b.customer_name,
                   b.customer_phone,
                   b.seat_type_id,
                   st.name AS seat_type_name,
                   b.quantity,
                   b.total_amount,
                   b.booking_date,
                   b.status,
                   (SELECT COUNT(*) FROM seat_assignments sa WHERE sa.booking_id = b.id) AS assigned_seats
            FROM bookings b
            JOIN performances p  ON p.id  = b.performance_id
            JOIN seat_types  st  ON st.id = b.seat_type_id
            ORDER BY b.booking_date DESC
            """;

        using var conn = db.Create();
        using var cmd = new NpgsqlCommand(sql, conn);
        var result = new List<Booking>();
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            result.Add(Map(reader));
        return result;
    }

    public async Task<Booking?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT b.id, b.performance_id, p.play_name,
                   TO_CHAR(p.start_time, 'DD/MM/YYYY HH24:MI'),
                   b.customer_name, b.customer_phone, b.seat_type_id, st.name,
                   b.quantity, b.total_amount, b.booking_date, b.status,
                   (SELECT COUNT(*) FROM seat_assignments sa WHERE sa.booking_id = b.id)
            FROM bookings b
            JOIN performances p ON p.id = b.performance_id
            JOIN seat_types st ON st.id = b.seat_type_id
            WHERE b.id = @id
            """;
        using var conn = db.Create();
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("id", id);
        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Map(reader) : null;
    }

    public async Task<Booking> CreateAsync(BookingCreateDto dto)
    {
        // Lay gia tu seat_types
        using var conn = db.Create();

        decimal price;
        using (var priceCmd = new NpgsqlCommand("SELECT price FROM seat_types WHERE id = @id", conn))
        {
            priceCmd.Parameters.AddWithValue("id", dto.SeatTypeId);
            var val = await priceCmd.ExecuteScalarAsync();
            if (val is null) throw new ArgumentException($"SeatType {dto.SeatTypeId} not found.");
            price = Convert.ToDecimal(val);
        }

        var total = price * dto.Quantity;

        using var cmd = new NpgsqlCommand("""
            INSERT INTO bookings (performance_id, customer_name, customer_phone, seat_type_id, quantity, total_amount)
            VALUES (@pid, @cname, @cphone, @stid, @qty, @total)
            RETURNING id
            """, conn);
        cmd.Parameters.AddWithValue("pid",   dto.PerformanceId);
        cmd.Parameters.AddWithValue("cname", dto.CustomerName);
        cmd.Parameters.AddWithValue("cphone", (object?)dto.CustomerPhone ?? DBNull.Value);
        cmd.Parameters.AddWithValue("stid",  dto.SeatTypeId);
        cmd.Parameters.AddWithValue("qty",   dto.Quantity);
        cmd.Parameters.AddWithValue("total", total);

        var newId = Convert.ToInt32(await cmd.ExecuteScalarAsync());
        return (await GetByIdAsync(newId))!;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var conn = db.Create();
        using var cmd = new NpgsqlCommand("DELETE FROM bookings WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    // ------ helpers ------
    private static Booking Map(NpgsqlDataReader r) => new()
    {
        Id                  = r.GetInt32(0),
        PerformanceId       = r.GetInt32(1),
        PlayName            = r.GetString(2),
        StartTimeFormatted  = r.GetString(3),
        CustomerName        = r.GetString(4),
        CustomerPhone       = r.IsDBNull(5) ? null : r.GetString(5),
        SeatTypeId          = r.GetInt32(6),
        SeatTypeName        = r.GetString(7),
        Quantity            = r.GetInt32(8),
        TotalAmount         = r.GetDecimal(9),
        BookingDate         = r.GetDateTime(10),
        Status              = r.GetString(11),
        AssignedSeats       = Convert.ToInt32(r.GetValue(12)),
    };
}
