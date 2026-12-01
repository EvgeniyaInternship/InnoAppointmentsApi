using AppointmentsApi.Application.Common.Commands.Scheduling;
using AppointmentsApi.Application.Common.Mappings;
using AppointmentsApi.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace AppointmentsApi.Application.Scheduling.WorkingHours.Update;

public sealed class UpdateDoctorWorkingHoursValidator : AbstractValidator<UpdateDoctorWorkingHoursCommand>
{
    public UpdateDoctorWorkingHoursValidator()
    {
        RuleFor(command => command.Id).NotEmpty();
        RuleFor(command => command.DoctorId).NotEmpty();
        RuleFor(command => command.DayOfWeek).IsInEnum();
        RuleFor(command => command).Must(command => command.StartTime < command.EndTime)
            .WithMessage("StartTime must be before EndTime.");
    }
}

public sealed class UpdateDoctorWorkingHoursHandler(IDoctorWorkingHoursRepository repository)
    : IRequestHandler<UpdateDoctorWorkingHoursCommand, WorkingHoursResponse>
{
    public async Task<WorkingHoursResponse> Handle(UpdateDoctorWorkingHoursCommand request, CancellationToken cancellationToken)
    {
        _ = await repository.GetAsync(hours => hours.Id == request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Working hours {request.Id} were not found.");
        var entity = request.ToEntity();
        await repository.UpdateAsync(entity, cancellationToken);
        return entity.ToResponse();
    }
}
