using AppointmentsApi.Application.Common.Abstractions;
using MediatR;

namespace AppointmentsApi.Application.Scheduling.Commands;

public sealed record DeleteScheduleExceptionCommand(Guid Id) : ICommand<Unit>;
