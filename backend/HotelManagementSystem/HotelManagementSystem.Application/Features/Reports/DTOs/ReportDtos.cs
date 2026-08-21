namespace HotelManagementSystem.Application.Features.Reports.DTOs;

public sealed class TopRoomDto
{
    public string RoomNumber { get; set; } = string.Empty;
    public string RoomType { get; set; } = string.Empty;
    public int ReservationCount { get; set; }
    public decimal TotalRevenue { get; set; }
}

public sealed class RevenueReportDto
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public int TotalReservations { get; set; }
    public int TotalNights { get; set; }
    public decimal TotalRevenue { get; set; }
    public List<RoomTypeRevenueReportDto> ByRoomType { get; set; } = new();
}

public sealed class RoomTypeRevenueReportDto
{
    public string RoomType { get; set; } = string.Empty;
    public int ReservationCount { get; set; }
    public int TotalNights { get; set; }
    public decimal TotalRevenue { get; set; }
}

public sealed class OccupancyRoomDto
{
    public int RoomId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public string RoomType { get; set; } = string.Empty;
    public int BookedNights { get; set; }
    public int AvailableNights { get; set; }
    public decimal OccupancyPercentage { get; set; }
}

