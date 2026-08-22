using HotelManagementSystem.Domain.Entities;
using HotelManagementSystem.Infrastructure.Data;
using HotelManagementSystem.Application.Contracts;
using MediatR;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace HotelManagementSystem.Application.Features.Rooms.Commands
{
    // 1. Command: Create a new room with room number, type, and price
    public class CreateRoomCommand : IRequest<int> // returns the ID of the newly created room
    {
        [Required]
        [StringLength(20)]
        public string RoomNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string RoomType { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "1000000")]
        public decimal PricePerNight { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public int CurrentUserId { get; set; }
    }

    // 2. Handler (Business Logic)
    public class CreateRoomCommandHandler : IRequestHandler<CreateRoomCommand, int>
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<HotelHub> _hubContext;

        public CreateRoomCommandHandler(ApplicationDbContext context, IHubContext<HotelHub> hubContext)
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
                throw new InvalidOperationException("Room number already exists.");
            }


            if (request.PricePerNight <= 0)
            {
                throw new ArgumentException("Price per night must be greater than zero.");
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var newRoom = new Room
            {
                RoomNumber = request.RoomNumber.Trim(),
                RoomType = request.RoomType.Trim(),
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
            await transaction.CommitAsync(cancellationToken);

            await _hubContext.Clients.All.SendAsync(
                HotelHubEvents.RoomCreated,
                new RoomChangedEvent(newRoom.Id, request.CurrentUserId),
                cancellationToken);

            return newRoom.Id;
        }
    }
}
