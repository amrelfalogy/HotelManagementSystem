using HotelManagementSystem.Application.Features.Reports.DTOs;
using HotelManagementSystem.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Application.Features.Reports.Queries;

public sealed record GetRevenueReportQuery(DateTime From, DateTime To) : IRequest<RevenueReportDto>;

public sealed class GetRevenueReportQueryHandler : IRequestHandler<GetRevenueReportQuery, RevenueReportDto>
{
    private readonly ApplicationDbContext context;

    public GetRevenueReportQueryHandler(ApplicationDbContext context)
    {
        this.context = context;
    }

    public async Task<RevenueReportDto> Handle(GetRevenueReportQuery request, CancellationToken cancellationToken)
    {
        ValidateDates(request.From, request.To);

        var from = request.From.Date;
        var to = request.To.Date;
        var reservations = await context.Reservations
            .AsNoTracking()
            .Where(reservation => reservation.Status == "Confirmed"
                && reservation.CheckInDate.Date < to
                && reservation.CheckOutDate.Date > from)
            .Join(
                context.Rooms,
                reservation => reservation.RoomId,
                room => room.Id,
                (reservation, room) => new { reservation, room })
            .ToListAsync(cancellationToken);

        var rows = reservations.Select(item => new
        {
            item.room.RoomType,
            Nights = GetOverlappingNights(item.reservation.CheckInDate, item.reservation.CheckOutDate, from, to),
            Revenue = item.reservation.TotalAmount * GetOverlappingNights(item.reservation.CheckInDate, item.reservation.CheckOutDate, from, to)
                / (item.reservation.CheckOutDate.Date - item.reservation.CheckInDate.Date).Days
        }).ToList();

        return new RevenueReportDto
        {
            From = from,
            To = to,
            TotalReservations = rows.Count,
            TotalNights = rows.Sum(row => row.Nights),
            TotalRevenue = rows.Sum(row => row.Revenue),
            ByRoomType = rows
                .GroupBy(row => row.RoomType)
                .Select(group => new RoomTypeRevenueReportDto
                {
                    RoomType = group.Key,
                    ReservationCount = group.Count(),
                    TotalNights = group.Sum(row => row.Nights),
                    TotalRevenue = group.Sum(row => row.Revenue)
                })
                .OrderBy(row => row.RoomType)
                .ToList()
        };
    }

    private static int GetOverlappingNights(DateTime checkIn, DateTime checkOut, DateTime from, DateTime to)
    {
        var start = checkIn.Date > from ? checkIn.Date : from;
        var end = checkOut.Date < to ? checkOut.Date : to;
        return Math.Max(0, (end - start).Days);
    }

    private static void ValidateDates(DateTime from, DateTime to)
    {
        if (to.Date <= from.Date)
        {
            throw new ArgumentException("The to date must be after the from date.");
        }
    }
}
