using HotelManagementSystem.Application.Features.Reports.DTOs;
using HotelManagementSystem.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Application.Features.Reports.Queries;

public sealed record GetTopRoomsQuery(int Take = 5) : IRequest<List<TopRoomDto>>;

public sealed class GetTopRoomsQueryHandler : IRequestHandler<GetTopRoomsQuery, List<TopRoomDto>>
{
    private readonly ApplicationDbContext context;

    public GetTopRoomsQueryHandler(ApplicationDbContext context)
    {
        this.context = context;
    }

    public Task<List<TopRoomDto>> Handle(GetTopRoomsQuery request, CancellationToken cancellationToken)
    {
        var take = request.Take <= 0 ? 5 : Math.Min(request.Take, 100);

        return context.Reservations
            .AsNoTracking()
            .Where(reservation => reservation.Status == "Confirmed")
            .Join(
                context.Rooms,
                reservation => reservation.RoomId,
                room => room.Id,
                (reservation, room) => new { reservation, room })
            .GroupBy(item => new { item.room.RoomNumber, item.room.RoomType })
            .Select(group => new TopRoomDto
            {
                RoomNumber = group.Key.RoomNumber,
                RoomType = group.Key.RoomType,
                ReservationCount = group.Count(),
                TotalRevenue = group.Sum(item => item.reservation.TotalAmount)
            })
            .OrderByDescending(room => room.ReservationCount)
            .ThenBy(room => room.RoomNumber)
            .Take(take)
            .ToListAsync(cancellationToken);
    }
}
