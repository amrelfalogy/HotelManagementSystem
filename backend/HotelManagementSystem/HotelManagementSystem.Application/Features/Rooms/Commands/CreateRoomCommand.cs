using HotelManagementSystem.Domain.Entities;
using HotelManagementSystem.Infrastructure.Data;
using MediatR;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Application.Features.Rooms.Commands
{
    // 1. Command: Create a new room with room number, type, and price
    public class CreateRoomCommand : IRequest<int> // returns the ID of the newly created room
    {
        public string RoomNumber { get; set; } = string.Empty;
        public string RoomType { get; set; } = string.Empty;
        public decimal PricePerNight { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public int CurrentUserId { get; set; }
    }

    // 2. Handler (Business Logic)
    public class CreateRoomCommandHandler : IRequestHandler<CreateRoomCommand, int>
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<Hub> _hubContext;

        public CreateRoomCommandHandler(ApplicationDbContext context, IHubContext<Hub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        public async Task<int> Handle(CreateRoomCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.RoomNumber) || string.IsNullOrWhiteSpace(request.RoomType))
            {
                throw new ArgumentException("Room number and room type are required.");
            }

            var roomExists = await _context.Rooms.AnyAsync(r => r.RoomNumber == request.RoomNumber, cancellationToken);
            if (roomExists)
            {
                throw new Exception(" room number already exists ");
            }


            if (request.PricePerNight <= 0)
            {
                throw new Exception("price per night must be a positive value");
            }

            var newRoom = new Room
            {
                RoomNumber = request.RoomNumber,
                RoomType = request.RoomType,
                PricePerNight = request.PricePerNight,
                IsAvailable = true
            };

            _context.Rooms.Add(newRoom);
            await _context.SaveChangesAsync(cancellationToken);

            _context.AuditLogs.Add(new AuditLog
            {
                Action = "Create Room",
                EntityName = "Room",
                EntityId = newRoom.Id,
                UserId = request.CurrentUserId,
                Details = $"Room {newRoom.RoomNumber} was created."
            });
            await _context.SaveChangesAsync(cancellationToken);
            await _hubContext.Clients.All.SendAsync("roomCreated", new { roomId = newRoom.Id }, cancellationToken);

            return newRoom.Id;
        }
    }
}
