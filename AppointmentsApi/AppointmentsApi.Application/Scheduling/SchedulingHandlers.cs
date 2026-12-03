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
    : IRequestHandler<CreateDoctorWorkingHoursCommand, WorkingHoursResponse>,
        IRequestHandler<UpdateDoctorWorkingHoursCommand, WorkingHoursResponse>,
        IRequestHandler<DeleteDoctorWorkingHoursCommand, Unit>,
        IRequestHandler<CreateScheduleExceptionCommand, ScheduleExceptionResponse>,
        IRequestHandler<UpdateScheduleExceptionCommand, ScheduleExceptionResponse>,
        IRequestHandler<DeleteScheduleExceptionCommand, Unit>
{
    public async Task<WorkingHoursResponse> Handle(CreateDoctorWorkingHoursCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var entity = request.ToEntity(Guid.NewGuid());
            await workingHours.AddAsync(entity, cancellationToken);
            return entity.ToResponse();
        }
        catch (Exception exception) when (exception is not AppException)
        {
            logger.LogError(exception, "Creating working hours failed.");
            throw new ServerException("An error occurred while creating working hours.", exception);
        }
    }

    public async Task<WorkingHoursResponse> Handle(UpdateDoctorWorkingHoursCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _ = await workingHours.GetAsync(hours => hours.Id == request.Id, cancellationToken)
                ?? throw new NotFoundException($"Working hours {request.Id} were not found.");
            var entity = request.ToEntity();
            await workingHours.UpdateAsync(entity, cancellationToken);
            return entity.ToResponse();
        }
        catch (Exception exception) when (exception is not AppException)
        {
            logger.LogError(exception, "Updating working hours {WorkingHoursId} failed.", request.Id);
            throw new ServerException("An error occurred while updating working hours.", exception);
        }
    }

    public async Task<Unit> Handle(DeleteDoctorWorkingHoursCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var entity = await workingHours.GetAsync(hours => hours.Id == request.Id, cancellationToken)
                ?? throw new NotFoundException($"Working hours {request.Id} were not found.");
            await workingHours.RemoveAsync(entity, cancellationToken);
            return Unit.Value;
        }
        catch (Exception exception) when (exception is not AppException)
        {
            logger.LogError(exception, "Deleting working hours {WorkingHoursId} failed.", request.Id);
            throw new ServerException("An error occurred while deleting working hours.", exception);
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
    : IRequestHandler<GetDoctorWorkingHoursQuery, PagedResult<WorkingHoursResponse>>,
        IRequestHandler<GetScheduleExceptionsQuery, PagedResult<ScheduleExceptionResponse>>,
        IRequestHandler<GetAvailableTimeSlotsQuery, IReadOnlyList<TimeSlotResponse>>
{
    public async Task<PagedResult<WorkingHoursResponse>> Handle(GetDoctorWorkingHoursQuery request, CancellationToken cancellationToken)
    {
        try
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
        catch (Exception exception) when (exception is not AppException)
        {
            logger.LogError(exception, "Loading working hours failed.");
            throw new ServerException("An error occurred while loading working hours.", exception);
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

    private static Expression<Func<ScheduleExceptionEntity, bool>> BuildPredicate(GetScheduleExceptionsQuery request)
    {
        if (request.Date is DateOnly date)
            return exception => exception.DoctorId == request.DoctorId && exception.Date == date;

        return exception => exception.DoctorId == request.DoctorId;
    }
}
