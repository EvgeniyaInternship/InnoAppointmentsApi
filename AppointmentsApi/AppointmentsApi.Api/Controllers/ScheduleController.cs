using AppointmentsApi.Api.Authorization;
using AppointmentsApi.Application.Common.Models;
using AppointmentsApi.Application.Scheduling.Exceptions;
using AppointmentsApi.Application.Scheduling.Requests;
using AppointmentsApi.Application.Scheduling.WorkingHours;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentsApi.Api.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class ScheduleController(ISender sender) : ControllerBase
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

    [Authorize]
    [HttpGet("exceptions/{id:guid}")]
    [ProducesResponseType(typeof(ScheduleExceptionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetException([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var exception = await sender.Send(new GetScheduleExceptionQuery(id), cancellationToken);
        return Ok(exception);
    }

    [Authorize]
    [HttpGet("exceptions")]
    [ProducesResponseType(typeof(PagedResult<ScheduleExceptionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetExceptions([FromQuery] GetScheduleExceptionsQuery query, CancellationToken cancellationToken)
    {
        var exceptions = await sender.Send(query, cancellationToken);
        return Ok(exceptions);
    }

    [Authorize(Policy = Policies.ScheduleEditors)]
    [HttpPost("exceptions")]
    [ProducesResponseType(typeof(ScheduleExceptionResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateException([FromBody] CreateScheduleExceptionCommand command, CancellationToken cancellationToken)
    {
        var exception = await sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetException), new { id = exception.Id }, exception);
    }

    [Authorize(Policy = Policies.ScheduleEditors)]
    [HttpPut("exceptions")]
    [ProducesResponseType(typeof(ScheduleExceptionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateException([FromBody] UpdateScheduleExceptionCommand command, CancellationToken cancellationToken)
    {
        var exception = await sender.Send(command, cancellationToken);
        return Ok(exception);
    }

    [Authorize(Policy = Policies.ScheduleEditors)]
    [HttpDelete("exceptions/{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteException([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        await sender.Send(new DeleteScheduleExceptionCommand(id), cancellationToken);
        return NoContent();
    }
}
