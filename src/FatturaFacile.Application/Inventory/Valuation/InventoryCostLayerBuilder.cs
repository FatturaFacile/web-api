// <copyright file="InventoryCostLayerBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Derives the FIFO cost layers from the stock ledger (the legacy "InventoryCostLayer" table is not persisted here): every receipt
/// (a movement into a bin from outside the warehouses) is a layer, and the outflows of an item from a warehouse consume the layers
/// of that warehouse oldest first.
/// </summary>
/// <param name="movements">The stock movements.</param>
/// <param name="locator">The bin locator.</param>
/// <param name="landedCosts">The shares of the applied landed costs, which raise the unit cost of the layers.</param>
public sealed class InventoryCostLayerBuilder(IRepository<StockMovement> movements, BinLocator locator, IRepository<InventoryLandedCostAllocation> landedCosts)
{
    /// <summary>
    /// Builds the layers, the oldest first within each item and warehouse.
    /// </summary>
    /// <param name="itemId">The item to keep, or <see langword="null"/> for all.</param>
    /// <param name="warehouseId">The warehouse to keep, or <see langword="null"/> for all.</param>
    /// <param name="lotId">The lot to keep, or <see langword="null"/> for all.</param>
    /// <param name="openOnly">Whether to keep only the layers that still hold stock.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The layers ordered by receipt date, then sequence.</returns>
    public Task<IReadOnlyList<InventoryCostLayerDto>> BuildAsync(Guid? itemId, Guid? warehouseId, Guid? lotId, bool openOnly, CancellationToken cancellationToken) =>
        BuildCoreAsync(itemId, warehouseId, lotId, openOnly, cancellationToken);

    private static DateTime MomentOf(StockMovement movement) => movement.ExecutedAt ?? movement.CreatedAt ?? DateTime.MinValue;

    private static bool Matches(InventoryCostLayerDto layer, Guid? warehouseId, Guid? lotId, bool openOnly)
    {
        var inWarehouse = warehouseId is null || layer.WarehouseId == warehouseId;
        var inLot = lotId is null || layer.LotId == lotId;
        return inWarehouse && inLot && (!openOnly || layer.RemainingQuantity > 0m);
    }

    private static string SourceOf(StockMovement movement) =>
        movement.OriginDocumentType ?? movement.ReferenceType ?? movement.MovementType ?? movement.Type;

    private async Task<IReadOnlyList<InventoryCostLayerDto>> BuildCoreAsync(Guid? itemId, Guid? warehouseId, Guid? lotId, bool openOnly, CancellationToken cancellationToken)
    {
        var rows = await movements.ListAsync(m => m.StockItemId != null && (itemId == null || m.StockItemId == itemId), cancellationToken).ConfigureAwait(false);
        var oneSided = rows.Where(m => (m.SourceLocationId is null) != (m.DestinationLocationId is null)).ToList();
        var binIds = oneSided.Select(m => m.SourceLocationId ?? m.DestinationLocationId!.Value).Distinct().ToList();
        var located = await locator.LocateAsync(binIds, cancellationToken).ConfigureAwait(false);

        Guid? WarehouseOf(StockMovement movement) =>
            located.TryGetValue(movement.SourceLocationId ?? movement.DestinationLocationId!.Value, out var place) ? place.WarehouseId : movement.WarehouseId;

        var layers = new List<InventoryCostLayerDto>();
        foreach (var group in oneSided
            .Select(m => (Movement: m, Warehouse: WarehouseOf(m)))
            .Where(x => x.Warehouse is not null)
            .GroupBy(x => (Item: x.Movement.StockItemId!.Value, Warehouse: x.Warehouse!.Value)))
        {
            var outflow = group.Where(x => x.Movement.DestinationLocationId is null).Sum(x => x.Movement.Quantity);
            var sequence = 0;
            foreach (var (receipt, _) in group
                .Where(x => x.Movement.DestinationLocationId is not null)
                .OrderBy(x => MomentOf(x.Movement))
                .ThenBy(x => x.Movement.Id))
            {
                sequence++;
                var consumed = Math.Min(receipt.Quantity, outflow);
                outflow -= consumed;
                var remaining = receipt.Quantity - consumed;
                layers.Add(new InventoryCostLayerDto(
                    receipt.Id,
                    group.Key.Item,
                    group.Key.Warehouse,
                    receipt.LotId,
                    sequence,
                    SourceOf(receipt),
                    MomentOf(receipt),
                    InventoryMath.Quantity(receipt.Quantity),
                    InventoryMath.Quantity(remaining),
                    InventoryMath.Quantity(receipt.UnitCost),
                    0m,
                    InventoryMath.Quantity(receipt.UnitCost),
                    receipt.OriginDocumentId));
            }
        }

        var uplifts = (await landedCosts.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false))
            .GroupBy(a => a.CostLayerId)
            .ToDictionary(g => g.Key, g => g.Sum(a => a.LayerUnitUplift));
        layers = [.. layers.Select(l => uplifts.TryGetValue(l.Id, out var uplift) ? l with { LandedCostUnit = InventoryMath.Quantity(uplift), EffectiveUnitCost = InventoryMath.Quantity(l.UnitCost + uplift) } : l)];

        return
        [
            .. layers
                .Where(l => Matches(l, warehouseId, lotId, openOnly))
                .OrderBy(l => l.ReceivedAt)
                .ThenBy(l => l.LayerSequence)
                .ThenBy(l => l.Id),
        ];
    }
}
