// <copyright file="UnitOfWorkBehavior.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Behaviors;

/// <summary>
/// Innermost pipeline behavior: runs <see cref="ITransactionalRequest"/> handlers in a transaction, saves the tracked
/// changes and commits when the handler succeeds, and rolls back when it throws. A request nested in an open
/// transaction joins it.
/// </summary>
/// <typeparam name="TRequest">The request type.</typeparam>
/// <typeparam name="TResponse">The response type.</typeparam>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UnitOfWorkBehavior<TRequest, TResponse>(IUnitOfWork unitOfWork) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    /// <inheritdoc/>
    public Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(next);
        return request is ITransactionalRequest && !unitOfWork.HasActiveTransaction
            ? HandleInTransactionAsync(next, cancellationToken)
            : next(cancellationToken);
    }

    private async Task<TResponse> HandleInTransactionAsync(RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            var response = await next(cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return response;
        }
    }
}
