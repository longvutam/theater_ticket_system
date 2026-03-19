using Npgsql;
using TheaterTicketSystem.API.DTOs;
using TheaterTicketSystem.API.Models;

namespace TheaterTicketSystem.API.Repositories;

public class SeatAssignmentRepository(DbConnectionFactory db)
{
    /// <summary>
    /// Lay so do ghe cho mot booking: thong tin booking, ghe da gan, ghe cua booking khac.
    /// </summary>
    public async Task<SeatMapResponse?> GetSeatMapAsync(int bookingId)
    {
        // 1. Thong tin booking
        const string bookingSql = """
            SELECT b.id, b.performance_id, b.customer_name, b.quantity,
                   p.play_name, TO_CHAR(p.start_time,'DD/MM/YYYY HH24:MI'), st.name
            FROM bookings b
            JOIN performances p ON p.id = b.performance_id
            JOIN seat_types st  ON st.id = b.seat_type_id
            WHERE b.id = @bid
            """;

        using var conn = db.Create();
        int performanceId;
        var response = new SeatMapResponse();

        using (var cmd = new NpgsqlCommand(bookingSql, conn))
        {
            cmd.Parameters.AddWithValue("bid", bookingId);
            await using var r = await cmd.ExecuteReaderAsync();
            if (!await r.ReadAsync()) return null;
            response.BookingId     = r.GetInt32(0);
            performanceId          = r.GetInt32(1);
            response.PerformanceId = performanceId;
            response.CustomerName  = r.GetString(2);
            response.Quantity      = r.GetInt32(3);
            response.PlayName      = r.GetString(4);
            response.StartTime     = r.GetString(5);
            response.SeatTypeName  = r.GetString(6);
        }

        // 2. Ghe da gan boi booking KHAC trong cung suat dien
        using (var cmd = new NpgsqlCommand(
            "SELECT seat_row, seat_col FROM seat_assignments WHERE performance_id = @pid AND booking_id <> @bid",
            conn))
        {
            cmd.Parameters.AddWithValue("pid", performanceId);
            cmd.Parameters.AddWithValue("bid", bookingId);
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync())
                response.TakenSeats.Add($"{r.GetString(0)}{r.GetInt32(1)}");
        }

        // 3. Ghe da gan boi booking HIEN TAI
        using (var cmd = new NpgsqlCommand(
            "SELECT seat_row, seat_col FROM seat_assignments WHERE booking_id = @bid ORDER BY seat_row, seat_col",
            conn))
        {
            cmd.Parameters.AddWithValue("bid", bookingId);
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync())
                response.AssignedSeats.Add($"{r.GetString(0)}{r.GetInt32(1)}");
        }

        return response;
    }

    /// <summary>
    /// Luu danh sach ghe cho mot booking (xoa cu, insert moi, dung transaction).
    /// Kiem tra trung lap trong transaction.
    /// </summary>
    public async Task SaveSeatsAsync(SeatAssignmentSaveDto dto)
    {
        // Validate dinh dang ghe: A1 -> J10
        var validRows = "ABCDEFGHIJ";
        foreach (var seat in dto.Seats)
        {
            if (seat.Length < 2 || !validRows.Contains(seat[0])
                || !int.TryParse(seat[1..], out var col) || col < 1 || col > 10)
                throw new ArgumentException($"Seat '{seat}' is invalid. Format: A1-J10.");
        }

        using var conn = db.Create();

        // Lay thong tin booking de validate so luong
        int performanceId, quantity;
        using (var infoCmd = new NpgsqlCommand(
            "SELECT performance_id, quantity FROM bookings WHERE id = @bid", conn))
        {
            infoCmd.Parameters.AddWithValue("bid", dto.BookingId);
            await using var r = await infoCmd.ExecuteReaderAsync();
            if (!await r.ReadAsync())
                throw new KeyNotFoundException($"Booking {dto.BookingId} not found.");
            performanceId = r.GetInt32(0);
            quantity      = r.GetInt32(1);
        }

        if (dto.Seats.Count != quantity)
            throw new InvalidOperationException(
                $"Booking requires exactly {quantity} seats, but {dto.Seats.Count} were provided.");

        // Transaction: xoa cu -> kiem tra trung -> insert moi
        await using var trans = await conn.BeginTransactionAsync();
        try
        {
            // Xoa ghe cu cua booking nay
            using (var del = new NpgsqlCommand(
                "DELETE FROM seat_assignments WHERE booking_id = @bid", conn, trans))
            {
                del.Parameters.AddWithValue("bid", dto.BookingId);
                await del.ExecuteNonQueryAsync();
            }

            // Insert tung ghe, kiem tra trung lap
            foreach (var seat in dto.Seats)
            {
                var rowLabel = seat[0].ToString();
                var colNum   = int.Parse(seat[1..]);

                using var checkCmd = new NpgsqlCommand("""
                    SELECT COUNT(*) FROM seat_assignments
                    WHERE performance_id = @pid AND seat_row = @row AND seat_col = @col
                      AND booking_id <> @bid
                    """, conn, trans);
                checkCmd.Parameters.AddWithValue("pid", performanceId);
                checkCmd.Parameters.AddWithValue("row", rowLabel);
                checkCmd.Parameters.AddWithValue("col", colNum);
                checkCmd.Parameters.AddWithValue("bid", dto.BookingId);

                var count = Convert.ToInt32(await checkCmd.ExecuteScalarAsync());
                if (count > 0)
                {
                    await trans.RollbackAsync();
                    throw new InvalidOperationException($"Seat {seat} is already taken by another booking.");
                }

                using var ins = new NpgsqlCommand("""
                    INSERT INTO seat_assignments (booking_id, performance_id, seat_row, seat_col)
                    VALUES (@bid, @pid, @row, @col)
                    """, conn, trans);
                ins.Parameters.AddWithValue("bid", dto.BookingId);
                ins.Parameters.AddWithValue("pid", performanceId);
                ins.Parameters.AddWithValue("row", rowLabel);
                ins.Parameters.AddWithValue("col", colNum);
                await ins.ExecuteNonQueryAsync();
            }

            // Cap nhat trang thai booking thanh confirmed
            using (var status = new NpgsqlCommand(
                "UPDATE bookings SET status = 'confirmed' WHERE id = @bid", conn, trans))
            {
                status.Parameters.AddWithValue("bid", dto.BookingId);
                await status.ExecuteNonQueryAsync();
            }

            await trans.CommitAsync();
        }
        catch
        {
            await trans.RollbackAsync();
            throw;
        }
    }

    public async Task<List<SeatAssignment>> GetByBookingAsync(int bookingId)
    {
        using var conn = db.Create();
        using var cmd = new NpgsqlCommand("""
            SELECT id, booking_id, performance_id, seat_row, seat_col, assigned_at
            FROM seat_assignments
            WHERE booking_id = @bid
            ORDER BY seat_row, seat_col
            """, conn);
        cmd.Parameters.AddWithValue("bid", bookingId);
        var result = new List<SeatAssignment>();
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            result.Add(new SeatAssignment
            {
                Id            = r.GetInt32(0),
                BookingId     = r.GetInt32(1),
                PerformanceId = r.GetInt32(2),
                SeatRow       = r.GetString(3),
                SeatCol       = r.GetInt32(4),
                AssignedAt    = r.GetDateTime(5),
            });
        return result;
    }

    public async Task<List<ReportRow>> GetReportAsync(int? performanceId)
    {
        var whereClause = performanceId.HasValue ? "WHERE b.performance_id = @pid" : "";
        var sql = $"""
            SELECT p.play_name,
                   TO_CHAR(p.start_time, 'DD/MM/YYYY HH24:MI'),
                   st.name,
                   SUM(b.quantity)::int,
                   COUNT(DISTINCT sa.id)::int,
                   SUM(b.total_amount)
            FROM bookings b
            JOIN performances p ON p.id  = b.performance_id
            JOIN seat_types  st ON st.id = b.seat_type_id
            LEFT JOIN seat_assignments sa ON sa.booking_id = b.id
            {whereClause}
            GROUP BY p.play_name, p.start_time, st.id, st.name
            ORDER BY p.start_time, st.id
            """;

        using var conn = db.Create();
        using var cmd = new NpgsqlCommand(sql, conn);
        if (performanceId.HasValue)
            cmd.Parameters.AddWithValue("pid", performanceId.Value);

        var result = new List<ReportRow>();
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            result.Add(new ReportRow
            {
                PlayName      = r.GetString(0),
                StartTime     = r.GetString(1),
                SeatTypeName  = r.GetString(2),
                TotalBooked   = r.GetInt32(3),
                TotalAssigned = r.GetInt32(4),
                Revenue       = r.GetDecimal(5),
            });
        return result;
    }

    public async Task<List<BookingDetailRow>> GetBookingDetailsAsync(int? performanceId)
    {
        var whereClause = performanceId.HasValue ? "WHERE b.performance_id = @pid" : "";
        var sql = $"""
            SELECT b.id, p.play_name, b.customer_name, b.customer_phone,
                   st.name, b.quantity, b.total_amount, b.status,
                   STRING_AGG(sa.seat_row || sa.seat_col::text, ', ' ORDER BY sa.seat_row, sa.seat_col)
            FROM bookings b
            JOIN performances p ON p.id  = b.performance_id
            JOIN seat_types  st ON st.id = b.seat_type_id
            LEFT JOIN seat_assignments sa ON sa.booking_id = b.id
            {whereClause}
            GROUP BY b.id, p.play_name, b.customer_name, b.customer_phone, st.name, b.quantity, b.total_amount, b.status
            ORDER BY b.id DESC
            """;

        using var conn = db.Create();
        using var cmd = new NpgsqlCommand(sql, conn);
        if (performanceId.HasValue)
            cmd.Parameters.AddWithValue("pid", performanceId.Value);

        var result = new List<BookingDetailRow>();
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            result.Add(new BookingDetailRow
            {
                BookingId     = r.GetInt32(0),
                PlayName      = r.GetString(1),
                CustomerName  = r.GetString(2),
                CustomerPhone = r.IsDBNull(3) ? null : r.GetString(3),
                SeatTypeName  = r.GetString(4),
                Quantity      = r.GetInt32(5),
                TotalAmount   = r.GetDecimal(6),
                Status        = r.GetString(7),
                AssignedSeats = r.IsDBNull(8) ? "" : r.GetString(8),
            });
        return result;
    }
}
