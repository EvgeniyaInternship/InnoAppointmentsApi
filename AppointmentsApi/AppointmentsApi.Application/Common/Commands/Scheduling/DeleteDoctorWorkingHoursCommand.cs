using AppointmentsApi.Application.Common.Abstractions;
using MediatR;

namespace AppointmentsApi.Application.Common.Commands.Scheduling;

public sealed record DeleteDoctorWorkingHoursCommand(Guid Id) : ICommand<Unit>;
