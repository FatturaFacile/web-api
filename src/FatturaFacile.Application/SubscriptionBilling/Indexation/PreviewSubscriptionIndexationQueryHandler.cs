// <copyright file="PreviewSubscriptionIndexationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SubscriptionBilling.Common;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Indexation;

/// <summary>
/// Handles <see cref="PreviewSubscriptionIndexationQuery"/> (Laravel "IndexationController::preview").
/// </summary>
/// <param name="loader">The subscription loader.</param>
/// <param name="indexer">The indexation.</param>
public sealed class PreviewSubscriptionIndexationQueryHandler(SubscriptionLoader loader, SubscriptionIndexer indexer)
    : IRequestHandler<PreviewSubscriptionIndexationQuery, IndexationSheetDto>
{
    /// <inheritdoc/>
    public Task<IndexationSheetDto> Handle(PreviewSubscriptionIndexationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IndexationSheetDto> HandleCoreAsync(PreviewSubscriptionIndexationQuery query, CancellationToken cancellationToken)
    {
        var context = await loader.LoadAsync(query.SubscriptionId, cancellationToken).ConfigureAwait(false);
        return await indexer.PreviewAsync(context, query.EffectiveDate, cancellationToken).ConfigureAwait(false);
    }
}
