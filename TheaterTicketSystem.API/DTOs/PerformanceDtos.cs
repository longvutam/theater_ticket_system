using System.ComponentModel.DataAnnotations;

namespace TheaterTicketSystem.API.DTOs;

public class PerformanceCreateDto
{
    [Required] public string PlayName { get; set; } = "";
    [Required] public DateTime StartTime { get; set; }
    [Range(1, 999)] public int DurationMinutes { get; set; }
    [Required] public string Venue { get; set; } = "";
    public string Description { get; set; } = "";
    [Range(1, 100)] public int TotalSeats { get; set; } = 100;
}

public class PerformanceUpdateDto : PerformanceCreateDto { }

public class PerformanceSearchParams
{
    public string? Name { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}
