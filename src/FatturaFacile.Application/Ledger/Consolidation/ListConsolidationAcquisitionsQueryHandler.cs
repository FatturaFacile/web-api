// <copyright file="ListConsolidationAcquisitionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="ListConsolidationAcquisitionsQuery"/>.
/// </summary>
/// <param name="groups">The group store.</param>
/// <param name="acquisitions">The acquisition store.</param>
public sealed class ListConsolidationAcquisitionsQueryHandler(ConsolidationGroupStore groups, ConsolidationAcquisitionStore acquisitions)
    : IRequestHandler<ListConsolidationAcquisitionsQuery, IReadOnlyList<ConsolidationAcquisitionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ConsolidationAcquisitionDto>> Handle(ListConsolidationAcquisitionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ConsolidationAcquisitionDto>> HandleCoreAsync(ListConsolidationAcquisitionsQuery request, CancellationToken cancellationToken)
    {
        var group = await groups.GetAsync(request.GroupId, cancellationToken).ConfigureAwait(false);
        return await acquisitions.ListAsync(group.Id, cancellationToken).ConfigureAwait(false);
    }
}
