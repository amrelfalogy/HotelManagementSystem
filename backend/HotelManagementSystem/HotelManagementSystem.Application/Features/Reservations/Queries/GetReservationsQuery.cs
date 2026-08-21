using HotelManagementSystem.Domain.Entities;
using HotelManagementSystem.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Application.Features.Reservations.Queries;

public sealed class GetReservationsQuery : IRequest<List<Reservation>>
{
    public string? GuestName { get; init; }
    public string? RoomNumber { get; init; }
    public DateTime? CheckInDate { get; init; }
    public DateTime? CheckOutDate { get; init; }
    public string? Status { get; init; }
}

public sealed class GetReservationsQueryHandler : IRequestHandler<GetReservationsQuery, List<Reservation>>
{
    private readonly ApplicationDbContext context;

    public GetReservationsQueryHandler(ApplicationDbContext context)
    {
        this.context = context;
    }

    public async Task<List<Reservation>> Handle(GetReservationsQuery request, CancellationToken cancellationToken)
    {
        var query = context.Reservations
            .Include(reservation => reservation.Room)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.GuestName))
        {
            query = query.Where(reservation => reservation.GuestName.Contains(request.GuestName));
        }

        if (!string.IsNullOrWhiteSpace(request.RoomNumber))
        {
            query = query.Where(reservation => reservation.Room != null && reservation.Room.RoomNumber.Contains(request.RoomNumber));
        }

        if (request.CheckInDate.HasValue)
        {
            query = query.Where(reservation => reservation.CheckInDate.Date >= request.CheckInDate.Value.Date);
        }

        if (request.CheckOutDate.HasValue)
        {
            query = query.Where(reservation => reservation.CheckOutDate.Date <= request.CheckOutDate.Value.Date);
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(reservation => reservation.Status == request.Status);
        }

        return await query
            .OrderByDescending(reservation => reservation.CheckInDate)
            .ToListAsync(cancellationToken);
    }
}
