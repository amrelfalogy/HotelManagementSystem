using HotelManagementSystem.Application.Features.Reports.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagementSystem.Api.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IMediator mediator;

    public ReportsController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    [HttpGet("top-rooms")]
    public async Task<IActionResult> GetTopRooms([FromQuery] int take = 5)
    {
        return Ok(await mediator.Send(new GetTopRoomsQuery(take)));
    }

    [HttpGet("revenue")]
    public async Task<IActionResult> GetRevenue([FromQuery] DateTime from, [FromQuery] DateTime to)
    {
        try
        {
            return Ok(await mediator.Send(new GetRevenueReportQuery(from, to)));
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpGet("occupancy")]
    public async Task<IActionResult> GetOccupancy([FromQuery] DateTime from, [FromQuery] DateTime to)
    {
        try
        {
            return Ok(await mediator.Send(new GetOccupancyReportQuery(from, to)));
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }
}