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
        command.CurrentUserId = GetCurrentUserId();
        var roomId = await _mediator.Send(command);
        return Ok(new { message = "تم إضافة الغرفة بنجاح!", roomId = roomId });
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetRooms()
        {
            return Ok(await _mediator.Send(new GetRoomsQuery()));
        }

        [Authorize]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetRoom(int id)
        {
            var room = await _mediator.Send(new GetRoomByIdQuery(id));
            return room is null ? NotFound(new { message = "Room was not found." }) : Ok(room);
        }

        [Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateRoom(int id, [FromBody] UpdateRoomCommand command)
    {
        command.Id = id;
        command.CurrentUserId = GetCurrentUserId();
        await _mediator.Send(command);
        return NoContent();
        }

        [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteRoom(int id)
    {
        await _mediator.Send(new DeleteRoomCommand(id, GetCurrentUserId()));
        return NoContent();
        }

        private int GetCurrentUserId()
        {
            var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(claim, out var userId) && userId > 0
                ? userId
                : throw new UnauthorizedAccessException("A valid authenticated user is required.");
        }

        // 2. Endpoint: get rooms available for an optional date range
        // GET api/rooms/available
        [Authorize]
    [HttpGet("available")]
    public async Task<IActionResult> GetAvailableRooms([FromQuery] GetAvailableRoomsQuery query)
    {
        var rooms = await _mediator.Send(query);
        return Ok(rooms);
        }
    }
}
