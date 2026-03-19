using System.ComponentModel.DataAnnotations;

namespace TheaterTicketSystem.API.DTOs;

public class SeatAssignmentSaveDto
{
    [Required] public int BookingId { get; set; }
    /// <summary>Danh sach ghe chon, vd: ["A1","B3","C10"]</summary>
    [Required] public List<string> Seats { get; set; } = [];
}

public class SeatMapResponse
{
    public int BookingId { get; set; }
    public int PerformanceId { get; set; }
    public string CustomerName { get; set; } = "";
    public string PlayName { get; set; } = "";
    public string StartTime { get; set; } = "";
    public string SeatTypeName { get; set; } = "";
    public int Quantity { get; set; }
    /// <summary>Ghe da gan boi booking khac: ["A1","B2",...]</summary>
    public List<string> TakenSeats { get; set; } = [];
    /// <summary>Ghe da gan boi booking nay</summary>
    public List<string> AssignedSeats { get; set; } = [];
}

public class ReportRow
{
    public string PlayName { get; set; } = "";
    public string StartTime { get; set; } = "";
    public string SeatTypeName { get; set; } = "";
    public int TotalBooked { get; set; }
    public int TotalAssigned { get; set; }
    public decimal Revenue { get; set; }
}

public class BookingDetailRow
{
    public int BookingId { get; set; }
    public string PlayName { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public string? CustomerPhone { get; set; }
    public string SeatTypeName { get; set; } = "";
    public int Quantity { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "";
    public string AssignedSeats { get; set; } = "";
}
