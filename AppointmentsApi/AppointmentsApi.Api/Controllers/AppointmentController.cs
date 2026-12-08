using AppointmentsApi.Api.Authorization;
using AppointmentsApi.Application.Appointments;
using AppointmentsApi.Application.Appointments.Requests;
using AppointmentsApi.Application.Common.Models;
using AppointmentsApi.Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentsApi.Api.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class AppointmentController(ISender sender) : ControllerBase
{
    [Authorize]
    [HttpGet("{appointmentId:guid}")]
    [ProducesResponseType(typeof(AppointmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetById([FromRoute] Guid appointmentId, CancellationToken cancellationToken)
    {
        var appointment = await sender.Send(new GetAppointmentByIdQuery(appointmentId), cancellationToken);
        if (!AppointmentAccess.CanView(User, appointment.DoctorId, appointment.PatientId))
            throw new NotFoundException($"Appointment {appointmentId} was not found.");

        return Ok(appointment);
    }

    [Authorize]
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<AppointmentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll([FromQuery] AppointmentListRequest request, CancellationToken cancellationToken)
    {
        var owners = AppointmentAccess.ListOwners(User);
        if (owners is null)
            return Ok(PagedResult<AppointmentResponse>.Create(request.PageNumber, request.PageSize, 0, []));

        var appointments = await sender.Send(request.ToQuery(owners.Value.OwnerDoctorId, owners.Value.OwnerPatientId), cancellationToken);
        return Ok(appointments);
    }

    [Authorize]
    [HttpGet("{appointmentId:guid}/result")]
    [ProducesResponseType(typeof(AppointmentResultResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetResult([FromRoute] Guid appointmentId, CancellationToken cancellationToken)
    {
        var appointment = await sender.Send(new GetAppointmentByIdQuery(appointmentId), cancellationToken);
        if (!AppointmentAccess.CanView(User, appointment.DoctorId, appointment.PatientId))
            throw new NotFoundException($"Appointment {appointmentId} was not found.");

        var result = await sender.Send(new GetAppointmentResultQuery(appointmentId), cancellationToken);
        return Ok(result);
    }

    [Authorize]
    [HttpPost]
    [ProducesResponseType(typeof(AppointmentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] CreateAppointmentCommand command, CancellationToken cancellationToken)
    {
        command = AppointmentAccess.LimitCreate(User, command);
        var appointment = await sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { appointmentId = appointment.Id }, appointment);
    }

    [Authorize]
    [HttpPut]
    [ProducesResponseType(typeof(AppointmentUpdateResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update([FromBody] UpdateAppointmentCommand command, CancellationToken cancellationToken)
    {
        var current = await sender.Send(new GetAppointmentByIdQuery(command.Id), cancellationToken);
        if (!AppointmentAccess.CanView(User, current.DoctorId, current.PatientId))
            throw new NotFoundException($"Appointment {command.Id} was not found.");

        if (!AppointmentAccess.CanTreat(User, current.DoctorId))
            throw new ForbiddenException("You cannot change this appointment.");

        var updated = await sender.Send(command, cancellationToken);
        return Ok(updated);
    }

    [Authorize(Policy = Policies.ScheduleEditors)]
    [HttpDelete("{appointmentId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([FromRoute] Guid appointmentId, CancellationToken cancellationToken)
    {
        var current = await sender.Send(new GetAppointmentByIdQuery(appointmentId), cancellationToken);
        if (!AppointmentAccess.CanView(User, current.DoctorId, current.PatientId))
            throw new NotFoundException($"Appointment {appointmentId} was not found.");

        if (!AppointmentAccess.CanTreat(User, current.DoctorId))
            throw new ForbiddenException("You cannot change this appointment.");

        await sender.Send(new DeleteAppointmentCommand(appointmentId), cancellationToken);
        return NoContent();
    }
}
