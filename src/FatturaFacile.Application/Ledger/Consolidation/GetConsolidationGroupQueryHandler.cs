// <copyright file="GetConsolidationGroupQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="GetConsolidationGroupQuery"/>.
/// </summary>
/// <param name="store">The group store.</param>
public sealed class GetConsolidationGroupQueryHandler(ConsolidationGroupStore store) : IRequestHandler<GetConsolidationGroupQuery, ConsolidationGroupDto>
{
    /// <inheritdoc/>
    public Task<ConsolidationGroupDto> Handle(GetConsolidationGroupQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsolidationGroupDto> HandleCoreAsync(GetConsolidationGroupQuery request, CancellationToken cancellationToken)
    {
        var group = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await store.PresentAsync(group, withRelations: true, cancellationToken).ConfigureAwait(false);
    }
}
