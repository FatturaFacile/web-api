// <copyright file="ListReorderRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Replenishment;

/// <summary>
/// Handles <see cref="ListReorderRulesQuery"/> (the legacy "ReplenishmentController::index").
/// </summary>
/// <param name="rules">The reorder rules.</param>
public sealed class ListReorderRulesQueryHandler(IRepository<StockReorderRule> rules)
    : IRequestHandler<ListReorderRulesQuery, IReadOnlyList<ReorderRuleDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ReorderRuleDto>> Handle(ListReorderRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ReorderRuleDto>> HandleCoreAsync(ListReorderRulesQuery request, CancellationToken cancellationToken)
    {
        var warehouseId = request.WarehouseId ?? Guid.Empty;
        var itemId = request.StockItemId ?? Guid.Empty;
        var found = await rules
            .ListAsync(r => (!request.WarehouseFilterRequested || r.WarehouseId == warehouseId) && (!request.ItemFilterRequested || r.StockItemId == itemId), cancellationToken)
            .ConfigureAwait(false);
        return [.. found.OrderBy(r => r.CreatedAt).ThenBy(r => r.Id).Select(ReorderRuleDto.From)];
    }
}
