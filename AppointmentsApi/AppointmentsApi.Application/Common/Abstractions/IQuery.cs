using MediatR;

namespace AppointmentsApi.Application.Common.Abstractions;

public interface IQuery<out TResponse> : IRequest<TResponse>;
