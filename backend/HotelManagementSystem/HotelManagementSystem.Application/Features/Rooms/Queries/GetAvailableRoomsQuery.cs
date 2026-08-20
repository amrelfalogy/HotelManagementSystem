using HotelManagementSystem.Domain.Entities;
using HotelManagementSystem.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Application.Features.Rooms.Queries
{
   
    public class GetAvailableRoomsQuery : IRequest<List<Room>>
    {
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
            return await _context.Rooms
                .Where(r => r.IsAvailable == true) // filter only available rooms
                .ToListAsync(cancellationToken);
        }
    }
}
