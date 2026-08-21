using HotelManagementSystem.Domain.Entities;
using HotelManagementSystem.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Application.Features.Rooms.Queries;

public sealed record GetRoomsQuery : IRequest<List<Room>>;

public sealed class GetRoomsQueryHandler : IRequestHandler<GetRoomsQuery, List<Room>>
{
    private readonly ApplicationDbContext context;

    public GetRoomsQueryHandler(ApplicationDbContext context)
    {
        this.context = context;
    }

    public Task<List<Room>> Handle(GetRoomsQuery request, CancellationToken cancellationToken)
    {
        return context.Rooms
            .AsNoTracking()
            .OrderBy(room => room.RoomNumber)
            .ToListAsync(cancellationToken);
    }
}
