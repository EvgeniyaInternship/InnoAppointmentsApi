using AppointmentsApi.Application.Common.Mappings;
using AppointmentsApi.Application.Common.Models;
using AppointmentsApi.Application.Common.Queries.Appointments;
using AppointmentsApi.Domain.Entities;
using AppointmentsApi.Domain.Enum;
using AppointmentsApi.Domain.Interfaces;
using FluentValidation;
using MediatR;
using System.Linq.Expressions;

namespace AppointmentsApi.Application.Appointments.GetList;

public sealed class GetAppointmentsValidator : AbstractValidator<GetAppointmentsQuery>
{
    public GetAppointmentsValidator()
    {
        RuleFor(query => query.Status).IsInEnum().When(query => query.Status is not null);
        RuleFor(query => query.PageNumber).GreaterThanOrEqualTo(0);
        RuleFor(query => query.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetAppointmentsHandler(IAppointmentRepository appointments)
    : IRequestHandler<GetAppointmentsQuery, PagedResult<AppointmentResponse>>
{
    public async Task<PagedResult<AppointmentResponse>> Handle(GetAppointmentsQuery request, CancellationToken cancellationToken)
    {
        var predicate = BuildPredicate(request);
        var totalCount = await appointments.CountAsync(predicate, cancellationToken);
        var items = await appointments.GetAllAsync(predicate, request.PageNumber, request.PageSize, cancellationToken);
        return PagedResult<AppointmentResponse>.Create(
            request.PageNumber,
            request.PageSize,
            totalCount,
            items.Select(appointment => appointment.ToResponse()).ToList());
    }

    private static Expression<Func<AppointmentEntity, bool>> BuildPredicate(GetAppointmentsQuery request)
    {
        var status = request.Status is AppointmentStatus value ? (int?)value : null;
        return appointment =>
            (request.DoctorId == null || appointment.DoctorId == request.DoctorId)
            && (request.PatientId == null || appointment.PatientId == request.PatientId)
            && (status == null || (int)appointment.Status == status);
    }
}
