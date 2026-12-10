using AppointmentsApi.Application.Scheduling.Mappings;
using AppointmentsApi.Application.Scheduling.Requests;
using AppointmentsApi.Application.Common.Models;
using AppointmentsApi.Application.Scheduling.Exceptions;
using AppointmentsApi.Application.Scheduling.TimeSlots;
using AppointmentsApi.Application.Scheduling.WorkingHours;
using AppointmentsApi.Domain.Entities;
using AppointmentsApi.Domain.Exceptions;
using AppointmentsApi.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace AppointmentsApi.Application.Scheduling;

public sealed class SchedulingCommandHandlers(
    IDoctorWorkingHoursRepository workingHours,
    IScheduleExceptionRepository scheduleExceptions,
    ILogger<SchedulingCommandHandlers> logger)
    : IRequestHandler<UpdateDoctorScheduleCommand, IReadOnlyList<WorkingHoursResponse>>,
        IRequestHandler<DeleteDoctorScheduleCommand, Unit>,
        IRequestHandler<CreateScheduleExceptionCommand, ScheduleExceptionResponse>,
        IRequestHandler<UpdateScheduleExceptionCommand, ScheduleExceptionResponse>,
        IRequestHandler<DeleteScheduleExceptionCommand, Unit>
{
    public async Task<IReadOnlyList<WorkingHoursResponse>> Handle(
        UpdateDoctorScheduleCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var existing = await workingHours.GetAllAsync(
                hours => hours.DoctorId == request.DoctorId,
                0,
                0,
                cancellationToken);
            await workingHours.RemoveRangeAsync(existing, cancellationToken);
            var created = request.Windows
                .Select(window => window.ToEntity(Guid.NewGuid(), request.DoctorId))
                .ToList();
            await workingHours.AddRangeAsync(created, cancellationToken);
            return created.Select(hours => hours.ToResponse()).ToList();
        }
        catch (Exception exception) when (exception is not AppException)
        {
            logger.LogError(exception, "Updating the schedule for doctor {DoctorId} failed.", request.DoctorId);
            throw new ServerException("An error occurred while updating the doctor schedule.", exception);
        }
    }

    public async Task<Unit> Handle(DeleteDoctorScheduleCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var existing = (await workingHours.GetAllAsync(
                hours => hours.DoctorId == request.DoctorId,
                0,
                0,
                cancellationToken)).ToList();
            if (existing.Count == 0)
                throw new NotFoundException($"Doctor {request.DoctorId} has no schedule.");

            await workingHours.RemoveRangeAsync(existing, cancellationToken);
            return Unit.Value;
        }
        catch (Exception exception) when (exception is not AppException)
        {
            logger.LogError(exception, "Deleting the schedule for doctor {DoctorId} failed.", request.DoctorId);
            throw new ServerException("An error occurred while deleting the doctor schedule.", exception);
        }
    }

    public async Task<ScheduleExceptionResponse> Handle(CreateScheduleExceptionCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var entity = request.ToEntity(Guid.NewGuid());
            await scheduleExceptions.AddAsync(entity, cancellationToken);
            return entity.ToResponse();
        }
        catch (Exception exception) when (exception is not AppException)
        {
            logger.LogError(exception, "Creating a schedule exception failed.");
            throw new ServerException("An error occurred while creating the schedule exception.", exception);
        }
    }

    public async Task<ScheduleExceptionResponse> Handle(UpdateScheduleExceptionCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _ = await scheduleExceptions.GetAsync(exception => exception.Id == request.Id, cancellationToken)
                ?? throw new NotFoundException($"Schedule exception {request.Id} was not found.");
            var entity = request.ToEntity();
            await scheduleExceptions.UpdateAsync(entity, cancellationToken);
            return entity.ToResponse();
        }
        catch (Exception exception) when (exception is not AppException)
        {
            logger.LogError(exception, "Updating schedule exception {ScheduleExceptionId} failed.", request.Id);
            throw new ServerException("An error occurred while updating the schedule exception.", exception);
        }
    }

    public async Task<Unit> Handle(DeleteScheduleExceptionCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var entity = await scheduleExceptions.GetAsync(exception => exception.Id == request.Id, cancellationToken)
                ?? throw new NotFoundException($"Schedule exception {request.Id} was not found.");
            await scheduleExceptions.RemoveAsync(entity, cancellationToken);
            return Unit.Value;
        }
        catch (Exception exception) when (exception is not AppException)
        {
            logger.LogError(exception, "Deleting schedule exception {ScheduleExceptionId} failed.", request.Id);
            throw new ServerException("An error occurred while deleting the schedule exception.", exception);
        }
    }
}

public sealed class SchedulingQueryHandlers(
    ScheduleReader scheduleReader,
    IDoctorWorkingHoursRepository workingHours,
    IScheduleExceptionRepository scheduleExceptions,
    ILogger<SchedulingQueryHandlers> logger)
    : IRequestHandler<GetDoctorScheduleQuery, IReadOnlyList<WorkingHoursResponse>>,
        IRequestHandler<GetScheduleExceptionsQuery, PagedResult<ScheduleExceptionResponse>>,
        IRequestHandler<GetScheduleExceptionQuery, ScheduleExceptionResponse>,
        IRequestHandler<GetAvailableTimeSlotsQuery, IReadOnlyList<TimeSlotResponse>>
{
    public async Task<IReadOnlyList<WorkingHoursResponse>> Handle(GetDoctorScheduleQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var items = await workingHours.GetAllAsync(SchedulePredicate(request.DoctorId), 0, 0, cancellationToken);
            return items.Select(hours => hours.ToResponse()).ToList();
        }
        catch (Exception exception) when (exception is not AppException)
        {
            logger.LogError(exception, "Loading doctor schedules failed.");
            throw new ServerException("An error occurred while loading doctor schedules.", exception);
        }
    }

    public async Task<PagedResult<ScheduleExceptionResponse>> Handle(
        GetScheduleExceptionsQuery request,
        CancellationToken cancellationToken)
    {
        try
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
        catch (Exception exception) when (exception is not AppException)
        {
            logger.LogError(exception, "Loading schedule exceptions failed.");
            throw new ServerException("An error occurred while loading schedule exceptions.", exception);
        }
    }

    public async Task<ScheduleExceptionResponse> Handle(GetScheduleExceptionQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var exception = await scheduleExceptions.GetAsync(item => item.Id == request.Id, cancellationToken)
                ?? throw new NotFoundException($"Schedule exception {request.Id} was not found.");
            return exception.ToResponse();
        }
        catch (Exception exception) when (exception is not AppException)
        {
            logger.LogError(exception, "Loading schedule exception {ScheduleExceptionId} failed.", request.Id);
            throw new ServerException("An error occurred while loading the schedule exception.", exception);
        }
    }

    public async Task<IReadOnlyList<TimeSlotResponse>> Handle(GetAvailableTimeSlotsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            return await scheduleReader.GetAvailableSlotsAsync(
                request.DoctorId,
                request.ServiceId,
                request.Date,
                ignoreAppointmentId: null,
                cancellationToken);
        }
        catch (Exception exception) when (exception is not AppException)
        {
            logger.LogError(exception, "Loading time slots failed.");
            throw new ServerException("An error occurred while loading time slots.", exception);
        }
    }

    private static Expression<Func<DoctorWorkingHoursEntity, bool>> SchedulePredicate(Guid? doctorId)
    {
        if (doctorId is Guid id)
            return hours => hours.DoctorId == id;

        return hours => hours.DoctorId == hours.DoctorId;
    }

    private static Expression<Func<ScheduleExceptionEntity, bool>> BuildPredicate(GetScheduleExceptionsQuery request)
    {
        if (request.Date is DateOnly date)
            return exception => exception.DoctorId == request.DoctorId && exception.Date == date;

        return exception => exception.DoctorId == request.DoctorId;
    }
}
