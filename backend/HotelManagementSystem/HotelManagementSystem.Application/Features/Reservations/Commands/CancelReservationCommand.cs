using HotelManagementSystem.Domain.Entities;
using HotelManagementSystem.Infrastructure.Data;
using MediatR;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Application.Features.Reservations.Commands;

public sealed record CancelReservationCommand(int Id, int CurrentUserId) : IRequest;

public sealed class CancelReservationCommandHandler : IRequestHandler<CancelReservationCommand>
{
    private readonly ApplicationDbContext context;
    private readonly IHubContext<Hub> hubContext;

    public CancelReservationCommandHandler(ApplicationDbContext context, IHubContext<Hub> hubContext)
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
            "reservationCancelled",
            new { reservationId = reservation.Id, roomId = reservation.RoomId },
            cancellationToken);
    }
}
