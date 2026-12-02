using MediatR;

namespace AppointmentsApi.Application.Common.Abstractions;

public interface ICommand<out TResponse> : IRequest<TResponse>;
