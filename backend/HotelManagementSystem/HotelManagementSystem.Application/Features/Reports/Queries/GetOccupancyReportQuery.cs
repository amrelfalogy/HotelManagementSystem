using HotelManagementSystem.Application.Features.Reports.DTOs;
using HotelManagementSystem.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Application.Features.Reports.Queries;

public sealed record GetOccupancyReportQuery(DateTime From, DateTime To) : IRequest<List<OccupancyRoomDto>>;

public sealed class GetOccupancyReportQueryHandler : IRequestHandler<GetOccupancyReportQuery, List<OccupancyRoomDto>>
{
    private readonly ApplicationDbContext context;

    public GetOccupancyReportQueryHandler(ApplicationDbContext context)
    {
        this.context = context;
    }

    public async Task<List<OccupancyRoomDto>> Handle(GetOccupancyReportQuery request, CancellationToken cancellationToken)
    {
        if (request.To.Date <= request.From.Date)
        {
            throw new ArgumentException("The to date must be after the from date.");
        }

        var from = request.From.Date;
        var to = request.To.Date;
        var availableNights = (to - from).Days;
        var rooms = await context.Rooms
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        var reservations = await context.Reservations
            .AsNoTracking()
            .Where(reservation => reservation.Status == "Confirmed"
                && reservation.CheckInDate.Date < to
                && reservation.CheckOutDate.Date > from)
            .ToListAsync(cancellationToken);

        return rooms
            .Select(room =>
            {
                var bookedNights = reservations
                    .Where(reservation => reservation.RoomId == room.Id)
                    .Sum(reservation => GetOverlappingNights(reservation.CheckInDate, reservation.CheckOutDate, from, to));

                return new OccupancyRoomDto
                {
                    RoomId = room.Id,
                    RoomNumber = room.RoomNumber,
                    RoomType = room.RoomType,
                    BookedNights = bookedNights,
                    AvailableNights = availableNights,
                    OccupancyPercentage = availableNights == 0
                        ? 0
                        : Math.Round((decimal)bookedNights / availableNights * 100, 2)
                };
            })
            .OrderBy(room => room.RoomNumber)
            .ToList();
    }

    private static int GetOverlappingNights(DateTime checkIn, DateTime checkOut, DateTime from, DateTime to)
    {
        var start = checkIn.Date > from ? checkIn.Date : from;
        var end = checkOut.Date < to ? checkOut.Date : to;
        return Math.Max(0, (end - start).Days);
    }
}
