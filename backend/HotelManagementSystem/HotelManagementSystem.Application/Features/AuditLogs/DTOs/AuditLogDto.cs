namespace HotelManagementSystem.Application.Features.AuditLogs.DTOs;

public sealed class AuditLogDto
{
    public int Id { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public int EntityId { get; set; }
    public int UserId { get; set; }
    public DateTime ActionDate { get; set; }
    public string Details { get; set; } = string.Empty;
}