using HotelManagementSystem.Application.Features.AuditLogs.DTOs;
using HotelManagementSystem.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Application.Features.AuditLogs.Queries;

public sealed record GetAuditLogsQuery : IRequest<List<AuditLogDto>>;

public sealed class GetAuditLogsQueryHandler : IRequestHandler<GetAuditLogsQuery, List<AuditLogDto>>
{
    private readonly ApplicationDbContext context;

    public GetAuditLogsQueryHandler(ApplicationDbContext context)
    {
        this.context = context;
    }

    public async Task<List<AuditLogDto>> Handle(GetAuditLogsQuery request, CancellationToken cancellationToken)
    {
        return await context.AuditLogs
            .AsNoTracking()
            .OrderByDescending(log => log.ActionDate)
            .Select(log => new AuditLogDto
            {
                Id = log.Id,
                Action = log.Action,
                EntityName = log.EntityName,
                EntityId = log.EntityId,
                UserId = log.UserId,
                ActionDate = log.ActionDate,
                Details = log.Details
            })
            .ToListAsync(cancellationToken);
    }
}
