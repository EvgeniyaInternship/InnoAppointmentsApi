using AppointmentsApi.Application.Common.Abstractions;
using AppointmentsApi.Domain.Interfaces;
using MediatR;

namespace AppointmentsApi.Application.Common.Behaviors;

public sealed class TransactionBehavior<TRequest, TResponse>(IDbTransactionScope transactionScope)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (request is not ICommand<TResponse>)
            return await next(cancellationToken);

        await using var transaction = await transactionScope.BeginAsync(cancellationToken);
        try
        {
            var response = await next(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return response;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw new Exception("An error occurred while processing the transaction.");
        }
    }
}
