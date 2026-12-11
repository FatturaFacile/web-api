// <copyright file="ReplenishmentCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Replenishment;

/// <summary>
/// Replenishment by reorder rules (the legacy "InventoryReplenishmentService"): the stock a warehouse can still give of an item is what
/// is on hand minus what is reserved, in bins outside quarantine and transit zones and leaving out the stock of quarantined lots. At or
/// below the reorder point the rule needs replenishment: the suggested quantity is the economic order quantity, or what brings the stock
/// back up to the maximum level when more is missing.
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="quants">The stock records.</param>
/// <param name="lots">The stock lots.</param>
/// <param name="locator">The bin locator.</param>
public sealed class ReplenishmentCalculator(IRepository<StockItem> items, IRepository<StockQuant> quants, IRepository<StockLot> lots, BinLocator locator)
{
    private static readonly string[] BlockedZoneTypes = ["quarantine", "transit"];

    /// <summary>
    /// Computes the replenishment situation of a rule.
    /// </summary>
    /// <param name="rule">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The situation, or <see langword="null"/> when the item of the rule no longer exists.</returns>
    public Task<ReplenishmentSuggestionDto?> SuggestionForAsync(StockReorderRule rule, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rule);
        return SuggestionCoreAsync(rule, cancellationToken);
    }

    /// <summary>
    /// Gets what a warehouse can still give of an item for replenishment purposes.
    /// </summary>
    /// <param name="itemId">The item.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The available quantity.</returns>
    public Task<decimal> AvailableInWarehouseAsync(Guid itemId, Guid warehouseId, CancellationToken cancellationToken) =>
        AvailableCoreAsync(itemId, warehouseId, cancellationToken);

    private static bool Counts(BinLocation place, Guid warehouseId) =>
        place.WarehouseId == warehouseId && !BlockedZoneTypes.Contains(place.ZoneType, StringComparer.Ordinal);

    private async Task<ReplenishmentSuggestionDto?> SuggestionCoreAsync(StockReorderRule rule, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(rule.StockItemId, cancellationToken).ConfigureAwait(false);
        if (item is null)
        {
            return null;
        }

        var available = await AvailableCoreAsync(item.Id, rule.WarehouseId, cancellationToken).ConfigureAwait(false);
        var needs = available <= rule.ReorderPoint;
        var quantity = needs ? Math.Max(rule.EconomicOrderQuantity, InventoryMath.Quantity(rule.MaxStockLevel - available)) : 0m;
        return new ReplenishmentSuggestionDto(
            rule.Id,
            item.Id,
            item.Sku,
            rule.WarehouseId,
            available,
            rule.MinStockLevel,
            rule.ReorderPoint,
            rule.MaxStockLevel,
            rule.EconomicOrderQuantity,
            needs,
            quantity,
            rule.PreferredSupplierId,
            rule.LeadTimeDays);
    }

    private async Task<decimal> AvailableCoreAsync(Guid itemId, Guid warehouseId, CancellationToken cancellationToken)
    {
        var rows = await quants.ListAsync(q => q.StockItemId == itemId, cancellationToken).ConfigureAwait(false);
        if (rows.Count == 0)
        {
            return 0m;
        }

        var located = await locator.LocateAsync([.. rows.Select(q => q.WarehouseBinId).Distinct()], cancellationToken).ConfigureAwait(false);
        var lotIds = rows.Where(q => q.LotId is not null).Select(q => q.LotId!.Value).Distinct().ToArray();
        var usableLots = (await lots.ListAsync(l => lotIds.Contains(l.Id) && !l.IsQuarantined, cancellationToken).ConfigureAwait(false)).Select(l => l.Id).ToHashSet();
        var total = rows
            .Where(q => located.TryGetValue(q.WarehouseBinId, out var place) && Counts(place, warehouseId) && (q.LotId is null || usableLots.Contains(q.LotId.Value)))
            .Sum(q => q.QuantityOnHand - q.QuantityReserved);
        return InventoryMath.Quantity(total);
    }
}
