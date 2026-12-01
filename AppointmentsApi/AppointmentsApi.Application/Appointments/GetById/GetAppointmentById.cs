using AppointmentsApi.Application.Common.Mappings;
using AppointmentsApi.Application.Common.Queries.Appointments;
using AppointmentsApi.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace AppointmentsApi.Application.Appointments.GetById;

public sealed class GetAppointmentByIdValidator : AbstractValidator<GetAppointmentByIdQuery>
{
    public GetAppointmentByIdValidator()
    {
        RuleFor(query => query.AppointmentId).NotEmpty();
    }
}

public sealed class GetAppointmentByIdHandler(IAppointmentRepository appointments)
    : IRequestHandler<GetAppointmentByIdQuery, AppointmentResponse>
{
    public async Task<AppointmentResponse> Handle(GetAppointmentByIdQuery request, CancellationToken cancellationToken)
    {
        var appointment = await appointments.GetAsync(item => item.Id == request.AppointmentId, cancellationToken)
            ?? throw new KeyNotFoundException($"Appointment {request.AppointmentId} was not found.");
        return appointment.ToResponse();
    }
}
