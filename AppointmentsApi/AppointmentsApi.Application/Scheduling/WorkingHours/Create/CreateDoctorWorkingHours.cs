using AppointmentsApi.Application.Common.Commands.Scheduling;
using AppointmentsApi.Application.Common.Mappings;
using AppointmentsApi.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace AppointmentsApi.Application.Scheduling.WorkingHours.Create;

public sealed class CreateDoctorWorkingHoursValidator : AbstractValidator<CreateDoctorWorkingHoursCommand>
{
    public CreateDoctorWorkingHoursValidator()
    {
        RuleFor(command => command.DoctorId).NotEmpty();
        RuleFor(command => command.DayOfWeek).IsInEnum();
        RuleFor(command => command).Must(command => command.StartTime < command.EndTime)
            .WithMessage("StartTime must be before EndTime.");
    }
}

public sealed class CreateDoctorWorkingHoursHandler(IDoctorWorkingHoursRepository repository)
    : IRequestHandler<CreateDoctorWorkingHoursCommand, WorkingHoursResponse>
{
    public async Task<WorkingHoursResponse> Handle(CreateDoctorWorkingHoursCommand request, CancellationToken cancellationToken)
    {
        var entity = request.ToEntity(Guid.NewGuid());
        await repository.AddAsync(entity, cancellationToken);
        return entity.ToResponse();
    }
}
