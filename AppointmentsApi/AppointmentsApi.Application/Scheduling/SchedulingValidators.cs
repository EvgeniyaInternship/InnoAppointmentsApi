using AppointmentsApi.Application.Scheduling.Commands;
using AppointmentsApi.Application.Scheduling.Exceptions;
using AppointmentsApi.Application.Scheduling.Queries;
using FluentValidation;

namespace AppointmentsApi.Application.Scheduling;

public static class SchedulingValidators
{
    public sealed class CreateWorkingHours : AbstractValidator<CreateDoctorWorkingHoursCommand>
    {
        public CreateWorkingHours()
        {
            RuleFor(command => command.DoctorId).NotEmpty();
            RuleFor(command => command.DayOfWeek).IsInEnum();
            RuleFor(command => command).Must(command => command.StartTime < command.EndTime)
                .WithMessage("StartTime must be before EndTime.");
        }
    }

    public sealed class UpdateWorkingHours : AbstractValidator<UpdateDoctorWorkingHoursCommand>
    {
        public UpdateWorkingHours()
        {
            RuleFor(command => command.Id).NotEmpty();
            RuleFor(command => command.DoctorId).NotEmpty();
            RuleFor(command => command.DayOfWeek).IsInEnum();
            RuleFor(command => command).Must(command => command.StartTime < command.EndTime)
                .WithMessage("StartTime must be before EndTime.");
        }
    }

    public sealed class DeleteWorkingHours : AbstractValidator<DeleteDoctorWorkingHoursCommand>
    {
        public DeleteWorkingHours()
        {
            RuleFor(command => command.Id).NotEmpty();
        }
    }

    public sealed class GetWorkingHours : AbstractValidator<GetDoctorWorkingHoursQuery>
    {
        public GetWorkingHours()
        {
            RuleFor(query => query.DoctorId).NotEmpty();
            RuleFor(query => query.PageNumber).GreaterThanOrEqualTo(0);
            RuleFor(query => query.PageSize).InclusiveBetween(1, 100);
        }
    }

    public sealed class CreateException : AbstractValidator<CreateScheduleExceptionCommand>
    {
        public CreateException()
        {
            RuleFor(command => command.DoctorId).NotEmpty();
            RuleFor(command => command.Type).IsInEnum();
            RuleFor(command => command)
                .Must(command => ScheduleExceptionRules.HasValidInterval(command.Type, command.StartTime, command.EndTime))
                .WithMessage("Blocked and extra hours need a start time before the end time. A day off has no times.");
        }
    }

    public sealed class UpdateException : AbstractValidator<UpdateScheduleExceptionCommand>
    {
        public UpdateException()
        {
            RuleFor(command => command.Id).NotEmpty();
            RuleFor(command => command.DoctorId).NotEmpty();
            RuleFor(command => command.Type).IsInEnum();
            RuleFor(command => command)
                .Must(command => ScheduleExceptionRules.HasValidInterval(command.Type, command.StartTime, command.EndTime))
                .WithMessage("Blocked and extra hours need a start time before the end time. A day off has no times.");
        }
    }

    public sealed class DeleteException : AbstractValidator<DeleteScheduleExceptionCommand>
    {
        public DeleteException()
        {
            RuleFor(command => command.Id).NotEmpty();
        }
    }

    public sealed class GetExceptions : AbstractValidator<GetScheduleExceptionsQuery>
    {
        public GetExceptions()
        {
            RuleFor(query => query.DoctorId).NotEmpty();
            RuleFor(query => query.PageNumber).GreaterThanOrEqualTo(0);
            RuleFor(query => query.PageSize).InclusiveBetween(1, 100);
        }
    }

    public sealed class GetAvailableTimeSlots : AbstractValidator<GetAvailableTimeSlotsQuery>
    {
        public GetAvailableTimeSlots()
        {
            RuleFor(query => query.DoctorId).NotEmpty();
            RuleFor(query => query.ServiceId).NotEmpty();
        }
    }
}
