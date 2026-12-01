using AppointmentsApi.Application.Common.Commands.Scheduling;
using AppointmentsApi.Application.Common.Mappings;
using AppointmentsApi.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace AppointmentsApi.Application.Scheduling.Exceptions.Update;

public sealed class UpdateScheduleExceptionValidator : AbstractValidator<UpdateScheduleExceptionCommand>
{
    public UpdateScheduleExceptionValidator()
    {
        RuleFor(command => command.Id).NotEmpty();
        RuleFor(command => command.DoctorId).NotEmpty();
        RuleFor(command => command.Type).IsInEnum();
        RuleFor(command => command)
            .Must(command => ScheduleExceptionRules.HasValidInterval(command.Type, command.StartTime, command.EndTime))
            .WithMessage("Blocked and extra hours need a start time before the end time. A day off has no times.");
    }
}

public sealed class UpdateScheduleExceptionHandler(IScheduleExceptionRepository repository)
    : IRequestHandler<UpdateScheduleExceptionCommand, ScheduleExceptionResponse>
{
    public async Task<ScheduleExceptionResponse> Handle(UpdateScheduleExceptionCommand request, CancellationToken cancellationToken)
    {
        _ = await repository.GetAsync(exception => exception.Id == request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Schedule exception {request.Id} was not found.");
        var entity = request.ToEntity();
        await repository.UpdateAsync(entity, cancellationToken);
        return entity.ToResponse();
    }
}
