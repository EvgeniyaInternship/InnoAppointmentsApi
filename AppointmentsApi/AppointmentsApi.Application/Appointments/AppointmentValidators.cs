using AppointmentsApi.Application.Appointments.Requests;
using FluentValidation;

namespace AppointmentsApi.Application.Appointments;

public static class AppointmentValidators
{
    public sealed class Create : AbstractValidator<CreateAppointmentCommand>
    {
        public Create()
        {
            RuleFor(command => command.DoctorId).NotEmpty();
            RuleFor(command => command.PatientId).NotEmpty();
            RuleFor(command => command.ServiceId).NotEmpty();
            RuleFor(command => command.StartsAt).Must(startsAt => startsAt != default);
        }
    }

    public sealed class Update : AbstractValidator<UpdateAppointmentCommand>
    {
        public Update()
        {
            RuleFor(command => command.Id).NotEmpty();
            RuleFor(command => command.Status).IsInEnum().When(command => command.Status is not null);
            RuleFor(command => command.StartsAt).Must(startsAt => startsAt != default).When(command => command.StartsAt is not null);
            RuleFor(command => command.Title).NotEmpty().When(HasResult);
            RuleFor(command => command.Description).NotEmpty().When(HasResult);
            RuleFor(command => command.Recommendations).NotEmpty().When(HasResult);
            RuleFor(command => command)
                .Must(command => command.StartsAt is not null || command.Status is not null || HasResult(command))
                .WithMessage("Provide a start time, a status, or a result.");
        }

        private static bool HasResult(UpdateAppointmentCommand command)
        {
            return command.Title is not null || command.Description is not null || command.Recommendations is not null;
        }
    }

    public sealed class Delete : AbstractValidator<DeleteAppointmentCommand>
    {
        public Delete()
        {
            RuleFor(command => command.Id).NotEmpty();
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
