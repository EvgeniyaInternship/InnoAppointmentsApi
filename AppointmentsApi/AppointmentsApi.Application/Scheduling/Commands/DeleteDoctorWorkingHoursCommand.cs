using AppointmentsApi.Application.Common.Abstractions;
using MediatR;

namespace AppointmentsApi.Application.Scheduling.Commands;

public sealed record DeleteDoctorWorkingHoursCommand(Guid Id) : ICommand<Unit>;
