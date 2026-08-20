

namespace HotelManagementSystem.Domain.Entities
{
    public class AuditLog
    {
        public int Id { get; set; }
        // (Create Room, Cancel Reservation)
        public string Action { get; set; } = string.Empty;
        // (Room, Reservation)
        public string EntityName { get; set; } = string.Empty;
        public int EntityId { get; set; }
        public int UserId { get; set; }
        public DateTime ActionDate { get; set; } = DateTime.UtcNow;
        public string Details { get; set; } = string.Empty;

    }
}
