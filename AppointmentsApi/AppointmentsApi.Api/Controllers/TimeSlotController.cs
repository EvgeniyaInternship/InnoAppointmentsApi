using AppointmentsApi.Application.Scheduling.Requests;
using AppointmentsApi.Application.Scheduling.TimeSlots;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentsApi.Api.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class TimeSlotController(ISender sender) : ControllerBase
{
    [Authorize]
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TimeSlotResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAvailable([FromQuery] GetAvailableTimeSlotsQuery query, CancellationToken cancellationToken)
    {
        var slots = await sender.Send(query, cancellationToken);
        return Ok(slots);
    }
}
