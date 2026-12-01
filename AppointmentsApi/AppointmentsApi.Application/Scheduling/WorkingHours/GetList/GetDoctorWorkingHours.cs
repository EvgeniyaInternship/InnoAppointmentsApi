using AppointmentsApi.Application.Common.Mappings;
using AppointmentsApi.Application.Common.Models;
using AppointmentsApi.Application.Common.Queries.Scheduling;
using AppointmentsApi.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace AppointmentsApi.Application.Scheduling.WorkingHours.GetList;

public sealed class GetDoctorWorkingHoursValidator : AbstractValidator<GetDoctorWorkingHoursQuery>
{
    public GetDoctorWorkingHoursValidator()
    {
        RuleFor(query => query.DoctorId).NotEmpty();
        RuleFor(query => query.PageNumber).GreaterThanOrEqualTo(0);
        RuleFor(query => query.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetDoctorWorkingHoursHandler(IDoctorWorkingHoursRepository repository)
    : IRequestHandler<GetDoctorWorkingHoursQuery, PagedResult<WorkingHoursResponse>>
{
    public async Task<PagedResult<WorkingHoursResponse>> Handle(GetDoctorWorkingHoursQuery request, CancellationToken cancellationToken)
    {
        var totalCount = await repository.CountAsync(hours => hours.DoctorId == request.DoctorId, cancellationToken);
        var items = await repository.GetAllAsync(
            hours => hours.DoctorId == request.DoctorId,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
        return PagedResult<WorkingHoursResponse>.Create(
            request.PageNumber,
            request.PageSize,
            totalCount,
            items.Select(hours => hours.ToResponse()).ToList());
    }
}
