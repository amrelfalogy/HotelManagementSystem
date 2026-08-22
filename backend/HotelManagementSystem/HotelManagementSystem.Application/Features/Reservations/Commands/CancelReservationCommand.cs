using HotelManagementSystem.Domain.Entities;
using HotelManagementSystem.Infrastructure.Data;
using HotelManagementSystem.Application.Contracts;
using MediatR;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Application.Features.Reservations.Commands;

public sealed record CancelReservationCommand(int Id, int CurrentUserId) : IRequest;

public sealed class CancelReservationCommandHandler : IRequestHandler<CancelReservationCommand>
{
    private readonly ApplicationDbContext context;
    private readonly IHubContext<HotelHub> hubContext;

    public CancelReservationCommandHandler(ApplicationDbContext context, IHubContext<HotelHub> hubContext)
    {
        this.context = context;
        this.hubContext = hubContext;
    }

    public async Task Handle(CancelReservationCommand request, CancellationToken cancellationToken)
    {
        var reservation = await context.Reservations.FirstOrDefaultAsync(
            item => item.Id == request.Id,
            cancellationToken)
            ?? throw new KeyNotFoundException("Reservation was not found.");

        if (reservation.Status == "Cancelled")
        {
            throw new InvalidOperationException("Reservation is already cancelled.");
        }

        reservation.Status = "Cancelled";
        var today = DateTime.UtcNow.Date;
        var room = await context.Rooms.FirstAsync(item => item.Id == reservation.RoomId, cancellationToken);
        room.IsAvailable = !await context.Reservations.AnyAsync(item =>
            item.Id != reservation.Id &&
            item.RoomId == reservation.RoomId &&
            item.Status == "Confirmed" &&
            item.CheckInDate.Date <= today &&
            item.CheckOutDate.Date > today,
            cancellationToken);

        context.AuditLogs.Add(new AuditLog
        {
            Action = "Cancel Reservation",
            EntityName = "Reservation",
            EntityId = reservation.Id,
            UserId = request.CurrentUserId,
            Details = $"Reservation {reservation.Id} was cancelled."
        });

        await context.SaveChangesAsync(cancellationToken);
        await hubContext.Clients.All.SendAsync(
            HotelHubEvents.ReservationCancelled,
            new ReservationChangedEvent(reservation.Id, reservation.RoomId, request.CurrentUserId),
            cancellationToken);
    }
}
