// <copyright file="ListPutawayRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Putaway;

/// <summary>
/// Handles <see cref="ListPutawayRulesQuery"/> (the legacy "PutawayController::index"): item rules first, then category rules, then
/// generic rules, each by priority.
/// </summary>
/// <param name="rules">The putaway rules.</param>
public sealed class ListPutawayRulesQueryHandler(IRepository<PutawayRule> rules)
    : IRequestHandler<ListPutawayRulesQuery, IReadOnlyList<PutawayRuleDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PutawayRuleDto>> Handle(ListPutawayRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<PutawayRuleDto>> HandleCoreAsync(ListPutawayRulesQuery request, CancellationToken cancellationToken)
    {
        var warehouseId = request.WarehouseId ?? Guid.Empty;
        var found = request.WarehouseFilterRequested
            ? await rules.ListAsync(r => r.WarehouseId == warehouseId, cancellationToken).ConfigureAwait(false)
            : await rules.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(r => r.Specificity).ThenBy(r => r.Priority).ThenBy(r => r.Id).Select(PutawayRuleDto.From)];
    }
}
