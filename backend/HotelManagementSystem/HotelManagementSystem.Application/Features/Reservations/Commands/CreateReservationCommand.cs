using HotelManagementSystem.Domain.Entities;
using HotelManagementSystem.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;

namespace HotelManagementSystem.Application.Features.Reservations.Commands
{
    
    public class CreateReservationCommand : IRequest<int>
    {
        public int RoomId { get; set; }
        public string GuestName { get; set; } = string.Empty;
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }

        // pass the current user ID from the controller after extracting it from the JWT token
        [System.Text.Json.Serialization.JsonIgnore]
        public int CurrentUserId { get; set; }
    }

    // 2. Handler (Business Logic)
    public class CreateReservationCommandHandler : IRequestHandler<CreateReservationCommand, int>
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<Hub> _hubContext; // Injecting SignalR Context


        public CreateReservationCommandHandler(ApplicationDbContext context, IHubContext<Hub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        public async Task<int> Handle(CreateReservationCommand request, CancellationToken cancellationToken)
        {
            // check the business rules and constraints before creating the reservation

            if (request.CheckInDate.Date < DateTime.UtcNow.Date)
            {
                throw new Exception(" check-in date cannot be in the past!");
            }

            if (request.CheckOutDate.Date <= request.CheckInDate.Date)
            {
                throw new Exception("check-out date cannot be before or on the same day as the check-in date!");
            }

            // check if the room exists
            var room = await _context.Rooms.FirstOrDefaultAsync(r => r.Id == request.RoomId, cancellationToken);
            if (room == null)
            {
                throw new Exception("الغرفة المطلوبة غير موجودة بالنظام!");
            }

            // overlapping reservation check
            var isOverlapping = await _context.Reservations.AnyAsync(r =>
                r.RoomId == request.RoomId &&
                r.Status == "Confirmed" &&
                request.CheckInDate.Date < r.CheckOutDate.Date &&
                request.CheckOutDate.Date > r.CheckInDate.Date,
                cancellationToken);

            if (isOverlapping)
            {
                throw new Exception("this room is already reserved for the selected date");
            }

            // calculate total amount
            int totalNights = (request.CheckOutDate.Date - request.CheckInDate.Date).Days;
            decimal totalAmount = totalNights * room.PricePerNight;


            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
               
                var reservation = new Reservation
                {
                    RoomId = request.RoomId,
                    GuestName = request.GuestName,
                    CheckInDate = request.CheckInDate.Date,
                    CheckOutDate = request.CheckOutDate.Date,
                    TotalAmount = totalAmount,
                    Status = "Confirmed",
                    CreatedByUserId = request.CurrentUserId == 0 ? 1 : request.CurrentUserId 
                };

                _context.Reservations.Add(reservation);

    
                var auditLog = new AuditLog
                {
                    Action = "Create Reservation",
                    EntityName = "Reservation",
                    EntityId = reservation.Id, //  0 initially, after SaveChangesAsync, it will be set to the actual ID
                    UserId = request.CurrentUserId == 0 ? 1 : request.CurrentUserId,
                    Details = $"تم إنشاء حجز للنزيل {request.GuestName} في الغرفة رقم {room.RoomNumber} بمبلغ إجمالي {totalAmount}"
                };

                _context.AuditLogs.Add(auditLog);

                // save all changes to the database
                await _context.SaveChangesAsync(cancellationToken);

                // confirm the transaction
                await transaction.CommitAsync(cancellationToken);

                // Broadcast to all connected clients on the registered hotelHub route
                await _hubContext.Clients.All.SendAsync("RoomStatusUpdated", new { roomId = request.RoomId, status = "Occupied" }, cancellationToken);


                return reservation.Id;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}
