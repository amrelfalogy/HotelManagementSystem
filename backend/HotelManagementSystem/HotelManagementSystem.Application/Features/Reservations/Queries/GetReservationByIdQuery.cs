using HotelManagementSystem.Domain.Entities;
using HotelManagementSystem.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Application.Features.Reservations.Queries;

public sealed record GetReservationByIdQuery(int Id) : IRequest<Reservation?>;

public sealed class GetReservationByIdQueryHandler : IRequestHandler<GetReservationByIdQuery, Reservation?>
{
    private readonly ApplicationDbContext context;

    public GetReservationByIdQueryHandler(ApplicationDbContext context)
    {
        this.context = context;
    }

    public Task<Reservation?> Handle(GetReservationByIdQuery request, CancellationToken cancellationToken)
    {
        return context.Reservations
            .Include(reservation => reservation.Room)
            .AsNoTracking()
            .FirstOrDefaultAsync(reservation => reservation.Id == request.Id, cancellationToken);
    }
}
