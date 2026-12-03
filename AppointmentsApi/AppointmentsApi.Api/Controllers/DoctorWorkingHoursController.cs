using AppointmentsApi.Api.Authorization;
using AppointmentsApi.Application.Common.Models;
using AppointmentsApi.Application.Scheduling.Requests;
using AppointmentsApi.Application.Scheduling.WorkingHours;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentsApi.Api.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class DoctorWorkingHoursController(ISender sender) : ControllerBase
{
    [Authorize]
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<WorkingHoursResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll([FromQuery] GetDoctorWorkingHoursQuery query, CancellationToken cancellationToken)
    {
        var hours = await sender.Send(query, cancellationToken);
        return Ok(hours);
    }

    [Authorize(Policy = Policies.ScheduleEditors)]
    [HttpPost]
    [ProducesResponseType(typeof(WorkingHoursResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] CreateDoctorWorkingHoursCommand command, CancellationToken cancellationToken)
    {
        var hours = await sender.Send(command, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, hours);
    }

    [Authorize(Policy = Policies.ScheduleEditors)]
    [HttpPut]
    [ProducesResponseType(typeof(WorkingHoursResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update([FromBody] UpdateDoctorWorkingHoursCommand command, CancellationToken cancellationToken)
    {
        var hours = await sender.Send(command, cancellationToken);
        return Ok(hours);
    }

    [Authorize(Policy = Policies.ScheduleEditors)]
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        await sender.Send(new DeleteDoctorWorkingHoursCommand(id), cancellationToken);
        return NoContent();
    }
}
