using HotelManagementSystem.Domain.Entities;
using HotelManagementSystem.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Application.Features.Rooms.Queries
{

    public class GetAvailableRoomsQuery : IRequest<List<Room>>
    {
        public string? RoomType { get; init; }
        public decimal? MinPrice { get; init; }
        public decimal? MaxPrice { get; init; }
        public DateTime? From { get; init; }
        public DateTime? To { get; init; }
    }

    // 2. Handler (Business Logic) 
    public class GetAvailableRoomsQueryHandler : IRequestHandler<GetAvailableRoomsQuery, List<Room>>
    {
        private readonly ApplicationDbContext _context;

        public GetAvailableRoomsQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Room>> Handle(GetAvailableRoomsQuery request, CancellationToken cancellationToken)
        {
            if (request.From.HasValue != request.To.HasValue)
            {
                throw new ArgumentException("Both from and to dates are required for date-range availability.");
            }

            if (request.From.HasValue && request.To <= request.From)
            {
                throw new ArgumentException("The to date must be after the from date.");
            }

            var rooms = _context.Rooms
                .AsNoTracking()
                .AsQueryable();

            if (!request.From.HasValue)
            {
                rooms = rooms.Where(room => room.IsAvailable);
            }

            if (!string.IsNullOrWhiteSpace(request.RoomType))
            {
                rooms = rooms.Where(room => room.RoomType == request.RoomType);
            }

            if (request.MinPrice.HasValue)
            {
                rooms = rooms.Where(room => room.PricePerNight >= request.MinPrice.Value);
            }

            if (request.MaxPrice.HasValue)
            {
                rooms = rooms.Where(room => room.PricePerNight <= request.MaxPrice.Value);
            }

            if (request.From.HasValue && request.To.HasValue)
            {
                var from = request.From.Value.Date;
                var to = request.To.Value.Date;
                rooms = rooms.Where(room => !_context.Reservations.Any(reservation =>
                    reservation.RoomId == room.Id &&
                    reservation.Status == "Confirmed" &&
                    from < reservation.CheckOutDate &&
                    to > reservation.CheckInDate));
            }

            return await rooms
                .OrderBy(room => room.RoomNumber)
                .ToListAsync(cancellationToken);
        }
    }
}
