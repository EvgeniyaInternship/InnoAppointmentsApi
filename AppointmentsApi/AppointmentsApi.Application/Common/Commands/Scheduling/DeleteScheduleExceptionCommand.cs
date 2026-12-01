using AppointmentsApi.Application.Common.Abstractions;
using MediatR;

namespace AppointmentsApi.Application.Common.Commands.Scheduling;

public sealed record DeleteScheduleExceptionCommand(Guid Id) : ICommand<Unit>;
