// <copyright file="OutboxBehavior.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Outbox;

/// <summary>
/// Innermost pipeline behavior, inside the unit of work transaction: saves the events a handler raised and did not save,
/// and forgets them when the handler fails.
/// </summary>
/// <typeparam name="TRequest">The request type.</typeparam>
/// <typeparam name="TResponse">The response type.</typeparam>
/// <param name="events">The collected events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class OutboxBehavior<TRequest, TResponse>(IDomainEventCollector events, IUnitOfWork unitOfWork) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    /// <inheritdoc/>
    public Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(next);
        return HandleCoreAsync(next, cancellationToken);
    }

    private async Task<TResponse> HandleCoreAsync(RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var before = events.Pending.Count;
        try
        {
            var response = await next(cancellationToken).ConfigureAwait(false);
            if (events.Pending.Count > before)
            {
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            }

            return response;
        }
        catch
        {
            events.DiscardSince(before);
            throw;
        }
    }
}
