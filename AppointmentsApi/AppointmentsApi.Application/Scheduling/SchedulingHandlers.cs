using AppointmentsApi.Application.Scheduling.Mappings;
using AppointmentsApi.Application.Scheduling.Requests;
using AppointmentsApi.Application.Common.Models;
using AppointmentsApi.Application.Scheduling.Exceptions;
using AppointmentsApi.Application.Scheduling.TimeSlots;
using AppointmentsApi.Application.Scheduling.WorkingHours;
using AppointmentsApi.Domain.Entities;
using AppointmentsApi.Domain.Interfaces;
using MediatR;
using System.Linq.Expressions;

namespace AppointmentsApi.Application.Scheduling;

public sealed class SchedulingCommandHandlers(
    IDoctorWorkingHoursRepository workingHours,
    IScheduleExceptionRepository scheduleExceptions)
    : IRequestHandler<CreateDoctorWorkingHoursCommand, WorkingHoursResponse>,
        IRequestHandler<UpdateDoctorWorkingHoursCommand, WorkingHoursResponse>,
        IRequestHandler<DeleteDoctorWorkingHoursCommand, Unit>,
        IRequestHandler<CreateScheduleExceptionCommand, ScheduleExceptionResponse>,
        IRequestHandler<UpdateScheduleExceptionCommand, ScheduleExceptionResponse>,
        IRequestHandler<DeleteScheduleExceptionCommand, Unit>
{
    public async Task<WorkingHoursResponse> Handle(CreateDoctorWorkingHoursCommand request, CancellationToken cancellationToken)
    {
        var entity = request.ToEntity(Guid.NewGuid());
        await workingHours.AddAsync(entity, cancellationToken);
        return entity.ToResponse();
    }

    public async Task<WorkingHoursResponse> Handle(UpdateDoctorWorkingHoursCommand request, CancellationToken cancellationToken)
    {
        _ = await workingHours.GetAsync(hours => hours.Id == request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Working hours {request.Id} were not found.");
        var entity = request.ToEntity();
        await workingHours.UpdateAsync(entity, cancellationToken);
        return entity.ToResponse();
    }

    public async Task<Unit> Handle(DeleteDoctorWorkingHoursCommand request, CancellationToken cancellationToken)
    {
        var entity = await workingHours.GetAsync(hours => hours.Id == request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Working hours {request.Id} were not found.");
        await workingHours.RemoveAsync(entity, cancellationToken);
        return Unit.Value;
    }

    public async Task<ScheduleExceptionResponse> Handle(CreateScheduleExceptionCommand request, CancellationToken cancellationToken)
    {
        var entity = request.ToEntity(Guid.NewGuid());
        await scheduleExceptions.AddAsync(entity, cancellationToken);
        return entity.ToResponse();
    }

    public async Task<ScheduleExceptionResponse> Handle(UpdateScheduleExceptionCommand request, CancellationToken cancellationToken)
    {
        _ = await scheduleExceptions.GetAsync(exception => exception.Id == request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Schedule exception {request.Id} was not found.");
        var entity = request.ToEntity();
        await scheduleExceptions.UpdateAsync(entity, cancellationToken);
        return entity.ToResponse();
    }

    public async Task<Unit> Handle(DeleteScheduleExceptionCommand request, CancellationToken cancellationToken)
    {
        var entity = await scheduleExceptions.GetAsync(exception => exception.Id == request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Schedule exception {request.Id} was not found.");
        await scheduleExceptions.RemoveAsync(entity, cancellationToken);
        return Unit.Value;
    }
}

public sealed class SchedulingQueryHandlers(
    ScheduleReader scheduleReader,
    IDoctorWorkingHoursRepository workingHours,
    IScheduleExceptionRepository scheduleExceptions)
    : IRequestHandler<GetDoctorWorkingHoursQuery, PagedResult<WorkingHoursResponse>>,
        IRequestHandler<GetScheduleExceptionsQuery, PagedResult<ScheduleExceptionResponse>>,
        IRequestHandler<GetAvailableTimeSlotsQuery, IReadOnlyList<TimeSlotResponse>>
{
    public async Task<PagedResult<WorkingHoursResponse>> Handle(GetDoctorWorkingHoursQuery request, CancellationToken cancellationToken)
    {
        var totalCount = await workingHours.CountAsync(hours => hours.DoctorId == request.DoctorId, cancellationToken);
        var items = await workingHours.GetAllAsync(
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

    public async Task<PagedResult<ScheduleExceptionResponse>> Handle(
        GetScheduleExceptionsQuery request,
        CancellationToken cancellationToken)
    {
        var predicate = BuildPredicate(request);
        var totalCount = await scheduleExceptions.CountAsync(predicate, cancellationToken);
        var items = await scheduleExceptions.GetAllAsync(predicate, request.PageNumber, request.PageSize, cancellationToken);
        return PagedResult<ScheduleExceptionResponse>.Create(
            request.PageNumber,
            request.PageSize,
            totalCount,
            items.Select(exception => exception.ToResponse()).ToList());
    }

    public Task<IReadOnlyList<TimeSlotResponse>> Handle(GetAvailableTimeSlotsQuery request, CancellationToken cancellationToken)
    {
        return scheduleReader.GetAvailableSlotsAsync(
            request.DoctorId,
            request.ServiceId,
            request.Date,
            ignoreAppointmentId: null,
            cancellationToken);
    }

    private static Expression<Func<ScheduleExceptionEntity, bool>> BuildPredicate(GetScheduleExceptionsQuery request)
    {
        if (request.Date is DateOnly date)
            return exception => exception.DoctorId == request.DoctorId && exception.Date == date;

        return exception => exception.DoctorId == request.DoctorId;
    }
}
