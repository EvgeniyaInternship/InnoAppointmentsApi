using AppointmentsApi.Application.Scheduling.Exceptions;
using AppointmentsApi.Application.Scheduling.Requests;
using FluentValidation;

namespace AppointmentsApi.Application.Scheduling;

public static class SchedulingValidators
{
    public sealed class UpdateSchedule : AbstractValidator<UpdateDoctorScheduleCommand>
    {
        public UpdateSchedule()
        {
            RuleFor(command => command.DoctorId).NotEmpty();
            RuleFor(command => command.Windows).NotNull();
            RuleForEach(command => command.Windows).ChildRules(window =>
            {
                window.RuleFor(item => item.DayOfWeek).IsInEnum();
                window.RuleFor(item => item).Must(item => item.StartTime < item.EndTime)
                    .WithMessage("StartTime must be before EndTime.");
            });
        }
    }

    public sealed class DeleteSchedule : AbstractValidator<DeleteDoctorScheduleCommand>
    {
        public DeleteSchedule()
        {
            RuleFor(command => command.DoctorId).NotEmpty();
        }
    }

    public sealed class GetSchedule : AbstractValidator<GetDoctorScheduleQuery>
    {
        public GetSchedule()
        {
            RuleFor(query => query.DoctorId).NotEmpty().When(query => query.DoctorId is not null);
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

    public sealed class GetException : AbstractValidator<GetScheduleExceptionQuery>
    {
        public GetException()
        {
            RuleFor(query => query.Id).NotEmpty();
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
