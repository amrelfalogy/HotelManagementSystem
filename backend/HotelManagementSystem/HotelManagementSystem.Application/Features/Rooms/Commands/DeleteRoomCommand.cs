using HotelManagementSystem.Domain.Entities;
using HotelManagementSystem.Infrastructure.Data;
using HotelManagementSystem.Application.Contracts;
using MediatR;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Application.Features.Rooms.Commands;

public sealed record DeleteRoomCommand(int Id, int CurrentUserId) : IRequest;

public sealed class DeleteRoomCommandHandler : IRequestHandler<DeleteRoomCommand>
{
    private readonly ApplicationDbContext context;
    private readonly IHubContext<HotelHub> hubContext;

    public DeleteRoomCommandHandler(ApplicationDbContext context, IHubContext<HotelHub> hubContext)
    {
        this.context = context;
        this.hubContext = hubContext;
    }

    public async Task Handle(DeleteRoomCommand request, CancellationToken cancellationToken)
    {
        var room = await context.Rooms.FirstOrDefaultAsync(room => room.Id == request.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Room was not found.");

        var hasFutureReservations = await context.Reservations.AnyAsync(
            reservation => reservation.RoomId == request.Id
                && reservation.Status == "Confirmed"
                && reservation.CheckOutDate.Date > DateTime.UtcNow.Date,
            cancellationToken);
        if (hasFutureReservations)
        {
            throw new InvalidOperationException("A room with future confirmed reservations cannot be deleted.");
        }

        context.Rooms.Remove(room);
        context.AuditLogs.Add(new AuditLog
        {
            Action = "Delete Room",
            EntityName = "Room",
            EntityId = room.Id,
            UserId = request.CurrentUserId,
            Details = $"Room {room.RoomNumber} was deleted."
        });

        await context.SaveChangesAsync(cancellationToken);
        await hubContext.Clients.All.SendAsync(
            HotelHubEvents.RoomDeleted,
            new RoomChangedEvent(request.Id, request.CurrentUserId),
            cancellationToken);
    }
}
