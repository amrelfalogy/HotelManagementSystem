using HotelManagementSystem.Domain.Entities;
using HotelManagementSystem.Infrastructure.Data;
using HotelManagementSystem.Application.Contracts;
using HotelManagementSystem.Application.Contracts;

using MediatR;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Application.Features.Rooms.Commands;

public sealed class UpdateRoomCommand : IRequest
{
    public int Id { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public string RoomType { get; set; } = string.Empty;
    public decimal PricePerNight { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public int CurrentUserId { get; set; }
}

public sealed class UpdateRoomCommandHandler : IRequestHandler<UpdateRoomCommand>
{
    private readonly ApplicationDbContext context;
    private readonly IHubContext<HotelHub> hubContext;

    public UpdateRoomCommandHandler(ApplicationDbContext context, IHubContext<HotelHub> hubContext)
    {
        this.context = context;
        this.hubContext = hubContext;
    }

    public async Task Handle(UpdateRoomCommand request, CancellationToken cancellationToken)
    {
        Validate(request.RoomNumber, request.RoomType, request.PricePerNight);

        var room = await context.Rooms.FirstOrDefaultAsync(room => room.Id == request.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Room was not found.");

        var duplicateNumber = await context.Rooms.AnyAsync(
            candidate => candidate.Id != request.Id && candidate.RoomNumber == request.RoomNumber,
            cancellationToken);
        if (duplicateNumber)
        {
            throw new InvalidOperationException("Room number already exists.");
        }

        room.RoomNumber = request.RoomNumber.Trim();
        room.RoomType = request.RoomType.Trim();
        room.PricePerNight = request.PricePerNight;

        context.AuditLogs.Add(new AuditLog
        {
            Action = "Update Room",
            EntityName = "Room",
            EntityId = room.Id,
            UserId = request.CurrentUserId,
            Details = $"Room {room.RoomNumber} was updated."
        });

        await context.SaveChangesAsync(cancellationToken);
        await hubContext.Clients.All.SendAsync(
            HotelHubEvents.RoomUpdated,
            new RoomChangedEvent(room.Id, request.CurrentUserId),
            cancellationToken);
    }

    private static void Validate(string roomNumber, string roomType, decimal pricePerNight)
    {
        if (string.IsNullOrWhiteSpace(roomNumber) || string.IsNullOrWhiteSpace(roomType))
        {
            throw new ArgumentException("Room number and room type are required.");
        }

        if (pricePerNight <= 0)
        {
            throw new ArgumentException("Price per night must be greater than zero.");
        }
    }
}
