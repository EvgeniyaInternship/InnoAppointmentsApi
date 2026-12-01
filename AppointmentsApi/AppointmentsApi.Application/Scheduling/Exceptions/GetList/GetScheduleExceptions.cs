using AppointmentsApi.Application.Common.Mappings;
using AppointmentsApi.Application.Common.Models;
using AppointmentsApi.Application.Common.Queries.Scheduling;
using AppointmentsApi.Domain.Entities;
using AppointmentsApi.Domain.Interfaces;
using FluentValidation;
using MediatR;
using System.Linq.Expressions;

namespace AppointmentsApi.Application.Scheduling.Exceptions.GetList;

public sealed class GetScheduleExceptionsValidator : AbstractValidator<GetScheduleExceptionsQuery>
{
    public GetScheduleExceptionsValidator()
    {
        RuleFor(query => query.DoctorId).NotEmpty();
        RuleFor(query => query.PageNumber).GreaterThanOrEqualTo(0);
        RuleFor(query => query.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetScheduleExceptionsHandler(IScheduleExceptionRepository repository)
    : IRequestHandler<GetScheduleExceptionsQuery, PagedResult<ScheduleExceptionResponse>>
{
    public async Task<PagedResult<ScheduleExceptionResponse>> Handle(
        GetScheduleExceptionsQuery request,
        CancellationToken cancellationToken)
    {
        var predicate = BuildPredicate(request);
        var totalCount = await repository.CountAsync(predicate, cancellationToken);
        var items = await repository.GetAllAsync(predicate, request.PageNumber, request.PageSize, cancellationToken);
        return PagedResult<ScheduleExceptionResponse>.Create(
            request.PageNumber,
            request.PageSize,
            totalCount,
            items.Select(exception => exception.ToResponse()).ToList());
    }

    private static Expression<Func<ScheduleExceptionEntity, bool>> BuildPredicate(GetScheduleExceptionsQuery request)
    {
        if (request.Date is DateOnly date)
            return exception => exception.DoctorId == request.DoctorId && exception.Date == date;

        return exception => exception.DoctorId == request.DoctorId;
    }
}
