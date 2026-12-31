// <copyright file="PostingDateGuardBehavior.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Periods;
using FatturaFacile.Domain.Ledger;
using MediatR;

namespace FatturaFacile.Application.Behaviors;

/// <summary>
/// Asks the <see cref="IPostingDateGuard"/> before a request that posts to the ledger is handled.
/// </summary>
/// <typeparam name="TRequest">The request.</typeparam>
/// <typeparam name="TResponse">The response.</typeparam>
/// <param name="guard">The posting date guard.</param>
public sealed class PostingDateGuardBehavior<TRequest, TResponse>(IPostingDateGuard guard) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IPostsToLedger
{
    /// <inheritdoc/>
    public Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(next);
        return HandleCoreAsync(request, next, cancellationToken);
    }

    private async Task<TResponse> HandleCoreAsync(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (request.PostingDate is { } date)
        {
            var ledger = string.IsNullOrWhiteSpace(request.LedgerType) ? JournalTypes.StatutoryLedger : request.LedgerType;
            await guard.EnsureCanPostAsync(date, ledger, cancellationToken).ConfigureAwait(false);
        }

        return await next(cancellationToken).ConfigureAwait(false);
    }
}
