using HotelManagementSystem.Application.Features.Reservations.DTOs;
using HotelManagementSystem.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Application.Features.Reservations.Queries
{
 
    public class GetHotelReportQuery : IRequest<HotelReportDto>
    {
    }

    // Query Handler
    public class GetHotelReportQueryHandler : IRequestHandler<GetHotelReportQuery, HotelReportDto>
    {
        private readonly ApplicationDbContext _context;

        public GetHotelReportQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<HotelReportDto> Handle(GetHotelReportQuery request, CancellationToken cancellationToken)
        {
            //  Calculate Total Revenue from Confirmed bookings
            var totalRevenue = await _context.Reservations
                .Where(r => r.Status == "Confirmed")
                .SumAsync(r => r.TotalAmount, cancellationToken);

            // Calculate Occupancy Rate Percentage
            var totalRoomsCount = await _context.Rooms.CountAsync(cancellationToken);
            double occupancyRate = 0;

            if (totalRoomsCount > 0)
            {
                var occupiedRoomsCount = await _context.Rooms.CountAsync(r => !r.IsAvailable, cancellationToken);
                occupancyRate = Math.Round(((double)occupiedRoomsCount / totalRoomsCount) * 100, 2);
            }

            // Calculate Revenue grouped by RoomType using LINQ 
            var revenueByRoomType = await _context.Reservations
                .Where(r => r.Status == "Confirmed")
                .Join(_context.Rooms,
                    res => res.RoomId,
                    room => room.Id,
                    (res, room) => new { room.RoomType, res.TotalAmount })
                .GroupBy(x => x.RoomType)
                .Select(g => new RoomTypeRevenueDto
                {
                    RoomType = g.Key,
                    TotalRevenue = g.Sum(x => x.TotalAmount)
                })
                .ToListAsync(cancellationToken);

            return new HotelReportDto
            {
                TotalRevenue = totalRevenue,
                OccupancyRatePercentage = occupancyRate,
                RevenueByRoomType = revenueByRoomType
            };
        }
    }
}
