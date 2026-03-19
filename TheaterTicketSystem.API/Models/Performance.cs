namespace TheaterTicketSystem.API.Models;

public class Performance
{
    public int Id { get; set; }
    public string PlayName { get; set; } = "";
    public DateTime StartTime { get; set; }
    public int DurationMinutes { get; set; }
    public string Venue { get; set; } = "";
    public string Description { get; set; } = "";
    public int TotalSeats { get; set; } = 100;
    public DateTime CreatedAt { get; set; }
}
