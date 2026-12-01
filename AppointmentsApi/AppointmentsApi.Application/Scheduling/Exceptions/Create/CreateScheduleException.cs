using AppointmentsApi.Application.Common.Commands.Scheduling;
using AppointmentsApi.Application.Common.Mappings;
using AppointmentsApi.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace AppointmentsApi.Application.Scheduling.Exceptions.Create;

public sealed class CreateScheduleExceptionValidator : AbstractValidator<CreateScheduleExceptionCommand>
{
    public CreateScheduleExceptionValidator()
    {
        RuleFor(command => command.DoctorId).NotEmpty();
        RuleFor(command => command.Type).IsInEnum();
        RuleFor(command => command)
            .Must(command => ScheduleExceptionRules.HasValidInterval(command.Type, command.StartTime, command.EndTime))
            .WithMessage("Blocked and extra hours need a start time before the end time. A day off has no times.");
    }
}

public sealed class CreateScheduleExceptionHandler(IScheduleExceptionRepository repository)
    : IRequestHandler<CreateScheduleExceptionCommand, ScheduleExceptionResponse>
{
    public async Task<ScheduleExceptionResponse> Handle(CreateScheduleExceptionCommand request, CancellationToken cancellationToken)
    {
        var entity = request.ToEntity(Guid.NewGuid());
        await repository.AddAsync(entity, cancellationToken);
        return entity.ToResponse();
    }
}
