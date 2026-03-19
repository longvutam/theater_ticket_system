using System.ComponentModel.DataAnnotations;

namespace TheaterTicketSystem.API.DTOs;

public class BookingCreateDto
{
    [Required] public int PerformanceId { get; set; }
    [Required] public string CustomerName { get; set; } = "";
    public string? CustomerPhone { get; set; }
    [Required] public int SeatTypeId { get; set; }
    [Range(1, 50)] public int Quantity { get; set; }
}
