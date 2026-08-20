using HotelManagementSystem.Application.Features.Rooms.Commands;
using HotelManagementSystem.Application.Features.Rooms.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagementSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // Path: api/rooms
    public class RoomsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RoomsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // 1. Endpoint: add a new room (requires auth)
        // POST api/rooms
        [Authorize] 
        [HttpPost]
        public async Task<IActionResult> CreateRoom([FromBody] CreateRoomCommand command)
        {
            try
            {
                var roomId = await _mediator.Send(command);
                return Ok(new { message = "تم إضافة الغرفة بنجاح!", roomId = roomId });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // 2. Endpoin: get all available rooms (no auth required)
        // GET api/rooms/available
        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableRooms()
        {
            try
            {
                var rooms = await _mediator.Send(new GetAvailableRoomsQuery());
                return Ok(rooms);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
