// <copyright file="GetConsolidationRunQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="GetConsolidationRunQuery"/>.
/// </summary>
/// <param name="store">The run store.</param>
public sealed class GetConsolidationRunQueryHandler(ConsolidationRunStore store) : IRequestHandler<GetConsolidationRunQuery, ConsolidationRunDto>
{
    /// <inheritdoc/>
    public Task<ConsolidationRunDto> Handle(GetConsolidationRunQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsolidationRunDto> HandleCoreAsync(GetConsolidationRunQuery query, CancellationToken cancellationToken)
    {
        var run = await store.GetAsync(query.RunId, cancellationToken).ConfigureAwait(false);
        return await store.PresentAsync(run, withAdjustments: true, cancellationToken).ConfigureAwait(false);
    }
}
