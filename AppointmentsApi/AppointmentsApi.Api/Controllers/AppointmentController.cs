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
        var (allowed, ownerDoctorId, ownerPatientId) = AppointmentAccess.ListOwners(User);
        if (!allowed)
            return Ok(PagedResult<AppointmentResponse>.Create(request.PageNumber, request.PageSize, 0, []));

        var appointments = await sender.Send(request.ToQuery(ownerDoctorId, ownerPatientId), cancellationToken);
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

    [Authorize(Policy = Policies.AppointmentEditors)]
    [HttpPost]
    [ProducesResponseType(typeof(AppointmentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Book([FromBody] BookAppointmentCommand command, CancellationToken cancellationToken)
    {
        command = AppointmentAccess.LimitBooking(User, command);
        var appointment = await sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { appointmentId = appointment.Id }, appointment);
    }

    [Authorize(Policy = Policies.AppointmentEditors)]
    [HttpPut("reschedule")]
    [ProducesResponseType(typeof(AppointmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Reschedule([FromBody] RescheduleAppointmentCommand command, CancellationToken cancellationToken)
    {
        var current = await sender.Send(new GetAppointmentByIdQuery(command.AppointmentId), cancellationToken);
        if (!AppointmentAccess.CanView(User, current.DoctorId, current.PatientId))
            throw new NotFoundException($"Appointment {command.AppointmentId} was not found.");

        var appointment = await sender.Send(command, cancellationToken);
        return Ok(appointment);
    }

    [Authorize(Policy = Policies.AppointmentEditors)]
    [HttpPost("cancel")]
    [ProducesResponseType(typeof(AppointmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Cancel([FromBody] CancelAppointmentCommand command, CancellationToken cancellationToken)
    {
        var current = await sender.Send(new GetAppointmentByIdQuery(command.AppointmentId), cancellationToken);
        if (!AppointmentAccess.CanView(User, current.DoctorId, current.PatientId))
            throw new NotFoundException($"Appointment {command.AppointmentId} was not found.");

        var appointment = await sender.Send(command, cancellationToken);
        return Ok(appointment);
    }

    [Authorize(Policy = Policies.AppointmentEditors)]
    [HttpPost("no-show")]
    [ProducesResponseType(typeof(AppointmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> MarkNoShow([FromBody] MarkNoShowCommand command, CancellationToken cancellationToken)
    {
        var current = await sender.Send(new GetAppointmentByIdQuery(command.AppointmentId), cancellationToken);
        if (!AppointmentAccess.CanView(User, current.DoctorId, current.PatientId))
            throw new NotFoundException($"Appointment {command.AppointmentId} was not found.");

        if (!AppointmentAccess.CanTreat(User, current.DoctorId))
            throw new ForbiddenException("You cannot change this appointment.");

        var appointment = await sender.Send(command, cancellationToken);
        return Ok(appointment);
    }

    [Authorize(Policy = Policies.AppointmentEditors)]
    [HttpPost("complete")]
    [ProducesResponseType(typeof(CompleteAppointmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Complete([FromBody] CompleteAppointmentCommand command, CancellationToken cancellationToken)
    {
        var current = await sender.Send(new GetAppointmentByIdQuery(command.AppointmentId), cancellationToken);
        if (!AppointmentAccess.CanView(User, current.DoctorId, current.PatientId))
            throw new NotFoundException($"Appointment {command.AppointmentId} was not found.");

        if (!AppointmentAccess.CanTreat(User, current.DoctorId))
            throw new ForbiddenException("You cannot change this appointment.");

        var result = await sender.Send(command, cancellationToken);
        return Ok(result);
    }
}
