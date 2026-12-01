using AppointmentsApi.Application.Common.Commands.Scheduling;
using AppointmentsApi.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace AppointmentsApi.Application.Scheduling.WorkingHours.Delete;

public sealed class DeleteDoctorWorkingHoursValidator : AbstractValidator<DeleteDoctorWorkingHoursCommand>
{
    public DeleteDoctorWorkingHoursValidator()
    {
        RuleFor(command => command.Id).NotEmpty();
    }
}

public sealed class DeleteDoctorWorkingHoursHandler(IDoctorWorkingHoursRepository repository)
    : IRequestHandler<DeleteDoctorWorkingHoursCommand, Unit>
{
    public async Task<Unit> Handle(DeleteDoctorWorkingHoursCommand request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetAsync(hours => hours.Id == request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Working hours {request.Id} were not found.");
        await repository.RemoveAsync(entity, cancellationToken);
        return Unit.Value;
    }
}
