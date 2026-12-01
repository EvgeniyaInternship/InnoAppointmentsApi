using AppointmentsApi.Application.Common.Mappings;
using AppointmentsApi.Application.Common.Queries.Appointments;
using AppointmentsApi.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace AppointmentsApi.Application.Appointments.Results.GetByAppointmentId;

public sealed class GetAppointmentResultValidator : AbstractValidator<GetAppointmentResultQuery>
{
    public GetAppointmentResultValidator()
    {
        RuleFor(query => query.AppointmentId).NotEmpty();
    }
}

public sealed class GetAppointmentResultHandler(IAppointmentResultRepository results)
    : IRequestHandler<GetAppointmentResultQuery, AppointmentResultResponse>
{
    public async Task<AppointmentResultResponse> Handle(GetAppointmentResultQuery request, CancellationToken cancellationToken)
    {
        var result = await results.GetAsync(item => item.AppointmentId == request.AppointmentId, cancellationToken)
            ?? throw new KeyNotFoundException($"Appointment {request.AppointmentId} has no result.");
        return result.ToResponse();
    }
}
