using AppointmentsApi.Application.Appointments.Commands;
using AppointmentsApi.Application.Appointments.Queries;
using FluentValidation;

namespace AppointmentsApi.Application.Appointments;

public static class AppointmentValidators
{
    public sealed class Book : AbstractValidator<BookAppointmentCommand>
    {
        public Book()
        {
            RuleFor(command => command.DoctorId).NotEmpty();
            RuleFor(command => command.PatientId).NotEmpty();
            RuleFor(command => command.ServiceId).NotEmpty();
            RuleFor(command => command.StartsAt).Must(startsAt => startsAt != default);
        }
    }

    public sealed class Reschedule : AbstractValidator<RescheduleAppointmentCommand>
    {
        public Reschedule()
        {
            RuleFor(command => command.AppointmentId).NotEmpty();
            RuleFor(command => command.StartsAt).Must(startsAt => startsAt != default);
        }
    }

    public sealed class Cancel : AbstractValidator<CancelAppointmentCommand>
    {
        public Cancel()
        {
            RuleFor(command => command.AppointmentId).NotEmpty();
        }
    }

    public sealed class MarkNoShow : AbstractValidator<MarkNoShowCommand>
    {
        public MarkNoShow()
        {
            RuleFor(command => command.AppointmentId).NotEmpty();
        }
    }

    public sealed class Complete : AbstractValidator<CompleteAppointmentCommand>
    {
        public Complete()
        {
            RuleFor(command => command.AppointmentId).NotEmpty();
            RuleFor(command => command.Title).NotEmpty();
            RuleFor(command => command.Description).NotEmpty();
            RuleFor(command => command.Recommendations).NotEmpty();
        }
    }

    public sealed class GetById : AbstractValidator<GetAppointmentByIdQuery>
    {
        public GetById()
        {
            RuleFor(query => query.AppointmentId).NotEmpty();
        }
    }

    public sealed class GetList : AbstractValidator<GetAppointmentsQuery>
    {
        public GetList()
        {
            RuleFor(query => query.Status).IsInEnum().When(query => query.Status is not null);
            RuleFor(query => query.PageNumber).GreaterThanOrEqualTo(0);
            RuleFor(query => query.PageSize).InclusiveBetween(1, 100);
        }
    }

    public sealed class GetResult : AbstractValidator<GetAppointmentResultQuery>
    {
        public GetResult()
        {
            RuleFor(query => query.AppointmentId).NotEmpty();
        }
    }
}
