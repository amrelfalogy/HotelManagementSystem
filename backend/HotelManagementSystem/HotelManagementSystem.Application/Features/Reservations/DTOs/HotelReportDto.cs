namespace HotelManagementSystem.Application.Features.Reservations.DTOs
{
    public class HotelReportDto
    {
        public decimal TotalRevenue { get; set; }
        public double OccupancyRatePercentage { get; set; }
        public List<RoomTypeRevenueDto> RevenueByRoomType { get; set; } = new();
    }

    public class RoomTypeRevenueDto
    {
        public string RoomType { get; set; } = string.Empty;
        public decimal TotalRevenue { get; set; }
    }
}
