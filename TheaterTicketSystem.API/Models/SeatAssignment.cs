namespace TheaterTicketSystem.API.Models;

public class SeatAssignment
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public int PerformanceId { get; set; }
    public string SeatRow { get; set; } = "";
    public int SeatCol { get; set; }
    public DateTime AssignedAt { get; set; }
    public string SeatLabel => $"{SeatRow}{SeatCol}";
}
