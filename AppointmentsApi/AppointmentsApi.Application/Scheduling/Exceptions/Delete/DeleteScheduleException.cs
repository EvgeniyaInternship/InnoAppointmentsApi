using AppointmentsApi.Application.Common.Commands.Scheduling;
using AppointmentsApi.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace AppointmentsApi.Application.Scheduling.Exceptions.Delete;

public sealed class DeleteScheduleExceptionValidator : AbstractValidator<DeleteScheduleExceptionCommand>
{
    public DeleteScheduleExceptionValidator()
    {
        RuleFor(command => command.Id).NotEmpty();
    }
}

public sealed class DeleteScheduleExceptionHandler(IScheduleExceptionRepository repository)
    : IRequestHandler<DeleteScheduleExceptionCommand, Unit>
{
    public async Task<Unit> Handle(DeleteScheduleExceptionCommand request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetAsync(exception => exception.Id == request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Schedule exception {request.Id} was not found.");
        await repository.RemoveAsync(entity, cancellationToken);
        return Unit.Value;
    }
}
