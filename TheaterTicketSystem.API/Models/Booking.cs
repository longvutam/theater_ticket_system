namespace TheaterTicketSystem.API.Models;

public class Booking
{
    public int Id { get; set; }
    public int PerformanceId { get; set; }
    public string PlayName { get; set; } = "";
    public string StartTimeFormatted { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public string? CustomerPhone { get; set; }
    public int SeatTypeId { get; set; }
    public string SeatTypeName { get; set; } = "";
    public int Quantity { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime BookingDate { get; set; }
    public string Status { get; set; } = "pending";
    public int AssignedSeats { get; set; }
}
