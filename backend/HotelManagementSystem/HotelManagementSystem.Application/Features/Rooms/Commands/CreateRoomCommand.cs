using HotelManagementSystem.Domain.Entities;
using HotelManagementSystem.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Application.Features.Rooms.Commands
{
    // 1. Command: Create a new room with room number, type, and price
    public class CreateRoomCommand : IRequest<int> // returns the ID of the newly created room
    {
        public string RoomNumber { get; set; } = string.Empty;
        public string RoomType { get; set; } = string.Empty;
        public decimal PricePerNight { get; set; }
    }

    // 2. Handler (Business Logic)
    public class CreateRoomCommandHandler : IRequestHandler<CreateRoomCommand, int>
    {
        private readonly ApplicationDbContext _context;

        public CreateRoomCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(CreateRoomCommand request, CancellationToken cancellationToken)
        {
            // check if the room number already exists in the database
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

            return newRoom.Id;
        }
    }
}
