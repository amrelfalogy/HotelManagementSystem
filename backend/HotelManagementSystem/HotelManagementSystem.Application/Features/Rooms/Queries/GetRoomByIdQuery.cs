using HotelManagementSystem.Domain.Entities;
using HotelManagementSystem.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Application.Features.Rooms.Queries;

public sealed record GetRoomByIdQuery(int Id) : IRequest<Room?>;

public sealed class GetRoomByIdQueryHandler : IRequestHandler<GetRoomByIdQuery, Room?>
{
    private readonly ApplicationDbContext context;

    public GetRoomByIdQueryHandler(ApplicationDbContext context)
    {
        this.context = context;
    }

    public Task<Room?> Handle(GetRoomByIdQuery request, CancellationToken cancellationToken)
    {
        return context.Rooms
            .AsNoTracking()
            .FirstOrDefaultAsync(room => room.Id == request.Id, cancellationToken);
    }
}
