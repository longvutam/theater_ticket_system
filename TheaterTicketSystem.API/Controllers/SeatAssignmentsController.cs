using Microsoft.AspNetCore.Mvc;
using TheaterTicketSystem.API.DTOs;
using TheaterTicketSystem.API.Repositories;

namespace TheaterTicketSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SeatAssignmentsController(SeatAssignmentRepository repo) : ControllerBase
{
    /// <summary>Lay so do ghe va thong tin booking</summary>
    [HttpGet("seatmap/{bookingId:int}")]
    public async Task<IActionResult> GetSeatMap(int bookingId)
    {
        var map = await repo.GetSeatMapAsync(bookingId);
        return map is null ? NotFound() : Ok(map);
    }

    /// <summary>Lay danh sach ghe da gan cua mot booking</summary>
    [HttpGet("booking/{bookingId:int}")]
    public async Task<IActionResult> GetByBooking(int bookingId)
        => Ok(await repo.GetByBookingAsync(bookingId));

    /// <summary>Luu danh sach ghe cho mot booking (xoa cu + insert moi, dung transaction)</summary>
    [HttpPost]
    public async Task<IActionResult> SaveSeats([FromBody] SeatAssignmentSaveDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            await repo.SaveSeatsAsync(dto);
            return Ok(new { message = $"Saved {dto.Seats.Count} seats for booking {dto.BookingId}." });
        }
        catch (KeyNotFoundException ex) { return NotFound(new { error = ex.Message }); }
        catch (ArgumentException ex)    { return BadRequest(new { error = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { error = ex.Message }); }
    }

    /// <summary>Lay bao cao thong ke theo suat dien (performanceId = null -> tat ca)</summary>
    [HttpGet("report")]
    public async Task<IActionResult> GetReport([FromQuery] int? performanceId)
        => Ok(await repo.GetReportAsync(performanceId));

    /// <summary>Lay chi tiet booking kem ghe da gan</summary>
    [HttpGet("report/details")]
    public async Task<IActionResult> GetBookingDetails([FromQuery] int? performanceId)
        => Ok(await repo.GetBookingDetailsAsync(performanceId));
}
