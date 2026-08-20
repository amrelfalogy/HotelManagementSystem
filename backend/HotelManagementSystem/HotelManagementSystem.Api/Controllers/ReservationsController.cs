using HotelManagementSystem.Application.Features.Reservations.Commands;
using HotelManagementSystem.Application.Features.Reservations.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HotelManagementSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // Route: api/reservations
    [Authorize] 
    public class ReservationsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ReservationsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // POST api/reservations
        [HttpPost]
        public async Task<IActionResult> CreateReservation([FromBody] CreateReservationCommand command)
        {
            try
            {
                // Extract Current User ID from JWT Token Claims safely
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out int userId))
                {
                    command.CurrentUserId = userId; // Pass employee ID to handler for Audit Logging
                }

                var reservationId = await _mediator.Send(command);
                return Ok(new { message = "Reservation confirmed successfully!", reservationId = reservationId });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET api/reservations/reports
        [HttpGet("reports")]
        public async Task<IActionResult> GetHotelReport()
        {
            try
            {
                var report = await _mediator.Send(new GetHotelReportQuery());
                return Ok(report);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

    }
}
