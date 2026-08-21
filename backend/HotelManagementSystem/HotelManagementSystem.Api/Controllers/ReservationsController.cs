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
                command.CurrentUserId = GetCurrentUserId();

                var reservationId = await _mediator.Send(command);
                return Ok(new { message = "Reservation confirmed successfully!", reservationId = reservationId });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetReservations([FromQuery] GetReservationsQuery query)
        {
            return Ok(await _mediator.Send(query));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetReservation(int id)
        {
            var reservation = await _mediator.Send(new GetReservationByIdQuery(id));
            return reservation is null
                ? NotFound(new { message = "Reservation was not found." })
                : Ok(reservation);
        }

        [HttpPatch("{id:int}/cancel")]
        public async Task<IActionResult> CancelReservation(int id)
        {
            try
            {
                await _mediator.Send(new CancelReservationCommand(id, GetCurrentUserId()));
                return NoContent();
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

        private int GetCurrentUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(claim, out var userId) && userId > 0
                ? userId
                : throw new UnauthorizedAccessException("A valid authenticated user is required.");
        }

    }
}
