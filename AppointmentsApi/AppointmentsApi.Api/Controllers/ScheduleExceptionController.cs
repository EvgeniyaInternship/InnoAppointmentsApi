using AppointmentsApi.Api.Authorization;
using AppointmentsApi.Application.Common.Models;
using AppointmentsApi.Application.Scheduling.Exceptions;
using AppointmentsApi.Application.Scheduling.Requests;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentsApi.Api.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class ScheduleExceptionController(ISender sender) : ControllerBase
{
    [Authorize]
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ScheduleExceptionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll([FromQuery] GetScheduleExceptionsQuery query, CancellationToken cancellationToken)
    {
        var exceptions = await sender.Send(query, cancellationToken);
        return Ok(exceptions);
    }

    [Authorize(Roles = Policies.Admin + "," + Policies.Receptionist + "," + Policies.Doctor)]
    [HttpPost]
    [ProducesResponseType(typeof(ScheduleExceptionResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] CreateScheduleExceptionCommand command, CancellationToken cancellationToken)
    {
        var exception = await sender.Send(command, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, exception);
    }

    [Authorize(Roles = Policies.Admin + "," + Policies.Receptionist + "," + Policies.Doctor)]
    [HttpPut]
    [ProducesResponseType(typeof(ScheduleExceptionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update([FromBody] UpdateScheduleExceptionCommand command, CancellationToken cancellationToken)
    {
        var exception = await sender.Send(command, cancellationToken);
        return Ok(exception);
    }

    [Authorize(Roles = Policies.Admin + "," + Policies.Receptionist + "," + Policies.Doctor)]
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        await sender.Send(new DeleteScheduleExceptionCommand(id), cancellationToken);
        return NoContent();
    }
}
