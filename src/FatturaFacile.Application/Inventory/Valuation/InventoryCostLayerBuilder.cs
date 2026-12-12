// <copyright file="InventoryCostLayerBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Reads the persistent cost layers (the legacy "InventoryCostLayerController::index" source): the ledger rows that were posted before the
/// layers existed are caught up first, so the read always answers with every receipt.
/// </summary>
/// <param name="layers">The cost layers.</param>
/// <param name="keeper">The keeper of the layers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class InventoryCostLayerBuilder(IRepository<InventoryCostLayer> layers, InventoryCostLayerKeeper keeper, IUnitOfWork unitOfWork)
{
    /// <summary>
    /// Lists the cost layers, oldest first.
    /// </summary>
    /// <param name="itemId">Only the layers of this item, if given.</param>
    /// <param name="warehouseId">Only the layers of this warehouse, if given.</param>
    /// <param name="lotId">Only the layers of this lot, if given.</param>
    /// <param name="openOnly">Whether to keep only the layers with something left.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The layers.</returns>
    public Task<IReadOnlyList<InventoryCostLayerDto>> BuildAsync(Guid? itemId, Guid? warehouseId, Guid? lotId, bool openOnly, CancellationToken cancellationToken) =>
        BuildCoreAsync(itemId, warehouseId, lotId, openOnly, cancellationToken);

    private static bool Matches(InventoryCostLayer layer, (Guid? Item, Guid? Warehouse, Guid? Lot, bool OpenOnly) filter) =>
        InScope(layer, filter.Item, filter.Warehouse, filter.Lot) && (!filter.OpenOnly || layer.RemainingQuantity > 0m);

    private static bool InScope(InventoryCostLayer layer, Guid? itemId, Guid? warehouseId, Guid? lotId) =>
        Same(itemId, layer.StockItemId) && Same(warehouseId, layer.WarehouseId) && Same(lotId, layer.LotId);

    private static bool Same(Guid? wanted, Guid? actual) => wanted is null || wanted == actual;

    private static InventoryCostLayerDto ToDto(InventoryCostLayer layer) => new(
        layer.Id,
        layer.StockItemId,
        layer.WarehouseId,
        layer.LotId,
        layer.LayerSequence,
        layer.SourceType,
        layer.ReceivedAt,
        InventoryMath.Quantity(layer.OriginalQuantity),
        InventoryMath.Quantity(layer.RemainingQuantity),
        InventoryMath.Quantity(layer.UnitCost),
        InventoryMath.Quantity(layer.LandedCostUnit),
        InventoryMath.Quantity(layer.EffectiveUnitCost),
        layer.ReceiptId);

    private async Task<IReadOnlyList<InventoryCostLayerDto>> BuildCoreAsync(Guid? itemId, Guid? warehouseId, Guid? lotId, bool openOnly, CancellationToken cancellationToken)
    {
        if (await keeper.SyncAsync(itemId, cancellationToken).ConfigureAwait(false) > 0)
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        var rows = await layers.ListAsync(l => itemId == null || l.StockItemId == itemId, cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows
                .Where(l => Matches(l, (itemId, warehouseId, lotId, openOnly)))
                .OrderBy(l => l.ReceivedAt)
                .ThenBy(l => l.LayerSequence)
                .ThenBy(l => l.Id)
                .Select(ToDto),
        ];
    }
}
