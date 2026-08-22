using HotelManagementSystem.Domain.Entities;
using HotelManagementSystem.Infrastructure.Data;
using HotelManagementSystem.Application.Contracts;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace HotelManagementSystem.Application.Features.Reservations.Commands
{

    public class CreateReservationCommand : IRequest<int>
    {
        [Range(1, int.MaxValue)]
        public int RoomId { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string GuestName { get; set; } = string.Empty;

        [Required]
        public DateTime CheckInDate { get; set; }

        [Required]
        public DateTime CheckOutDate { get; set; }

        // pass the current user ID from the controller after extracting it from the JWT token
        [System.Text.Json.Serialization.JsonIgnore]
        public int CurrentUserId { get; set; }
    }

    // 2. Handler (Business Logic)
    public class CreateReservationCommandHandler : IRequestHandler<CreateReservationCommand, int>
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<HotelHub> _hubContext;


        public CreateReservationCommandHandler(ApplicationDbContext context, IHubContext<HotelHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        public async Task<int> Handle(CreateReservationCommand request, CancellationToken cancellationToken)
        {
            if (request.CurrentUserId <= 0)
            {
                throw new UnauthorizedAccessException("A valid authenticated user is required.");
            }

            if (string.IsNullOrWhiteSpace(request.GuestName))
            {
                throw new ArgumentException("Guest name is required.");
            }

            // check the business rules and constraints before creating the reservation

            if (request.CheckInDate.Date < DateTime.UtcNow.Date)
            {
                throw new ArgumentException("Check-in date cannot be in the past.");
            }

            if (request.CheckOutDate.Date <= request.CheckInDate.Date)
            {
                throw new ArgumentException("Check-out date must be after check-in date.");
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);
            try
            {
                var room = await _context.Rooms.FirstOrDefaultAsync(
                    r => r.Id == request.RoomId,
                    cancellationToken);
                if (room == null)
                {
                    throw new KeyNotFoundException("The requested room was not found.");
                }

                var isOverlapping = await _context.Reservations.AnyAsync(r =>
                    r.RoomId == request.RoomId &&
                    r.Status == "Confirmed" &&
                    request.CheckInDate.Date < r.CheckOutDate.Date &&
                    request.CheckOutDate.Date > r.CheckInDate.Date,
                    cancellationToken);

                if (isOverlapping)
                {
                    throw new InvalidOperationException("This room is already reserved for the selected dates.");
                }

                var totalNights = (request.CheckOutDate.Date - request.CheckInDate.Date).Days;
                var totalAmount = totalNights * room.PricePerNight;

                var reservation = new Reservation
                {
                    RoomId = request.RoomId,
                    GuestName = request.GuestName.Trim(),
                    CheckInDate = request.CheckInDate.Date,
                    CheckOutDate = request.CheckOutDate.Date,
                    TotalAmount = totalAmount,
                    Status = "Confirmed",
                    CreatedByUserId = request.CurrentUserId
                };

                _context.Reservations.Add(reservation);

                var today = DateTime.UtcNow.Date;
                if (reservation.CheckInDate <= today && reservation.CheckOutDate > today)
                {
                    room.IsAvailable = false;
                }

                _context.AuditLogs.Add(new AuditLog
                {
                    Action = "Create Reservation",
                    EntityName = "Reservation",
                    EntityId = reservation.Id,
                    UserId = request.CurrentUserId,
                    Details = $"Reservation created for {request.GuestName.Trim()} in room {room.RoomNumber}."
                });
                await _context.SaveChangesAsync(cancellationToken);

                // confirm the transaction
                await transaction.CommitAsync(cancellationToken);

                // Broadcast to all connected clients on the registered hotelHub route
                await _hubContext.Clients.All.SendAsync(
                    HotelHubEvents.ReservationCreated,
                    new ReservationChangedEvent(reservation.Id, request.RoomId, request.CurrentUserId),
                    cancellationToken);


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
