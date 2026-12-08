using AppointmentsApi.Api.Authorization;
using AppointmentsApi.Application.Scheduling.Requests;
using AppointmentsApi.Application.Scheduling.WorkingHours;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentsApi.Api.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class DoctorScheduleController(ISender sender) : ControllerBase
{
    [Authorize]
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<WorkingHoursResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Get([FromQuery] GetDoctorScheduleQuery query, CancellationToken cancellationToken)
    {
        var schedule = await sender.Send(query, cancellationToken);
        return Ok(schedule);
    }

    [Authorize(Policy = Policies.ScheduleEditors)]
    [HttpPut]
    [ProducesResponseType(typeof(IReadOnlyList<WorkingHoursResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update([FromBody] UpdateDoctorScheduleCommand command, CancellationToken cancellationToken)
    {
        var schedule = await sender.Send(command, cancellationToken);
        return Ok(schedule);
    }

    [Authorize(Policy = Policies.ScheduleEditors)]
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([FromQuery] Guid doctorId, CancellationToken cancellationToken)
    {
        await sender.Send(new DeleteDoctorScheduleCommand(doctorId), cancellationToken);
        return NoContent();
    }
}
