// <copyright file="InventoryCostLayerKeeper.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Keeps the persistent cost layers of the stock (the legacy "InventoryCostingService"): every receipt opens a layer, every issue consumes
/// the layers first in, first out (the layers of the issued warehouse and lot first) and leaves a consumption row that traces its cost of
/// goods sold. The ledger rows posted before the layers existed are caught up by <see cref="SyncAsync"/>, which is the "backfill" of
/// the legacy console command.
/// </summary>
/// <param name="layers">The cost layers.</param>
/// <param name="consumptions">The consumptions of the layers.</param>
/// <param name="items">The stock items.</param>
/// <param name="categories">The stock item categories.</param>
/// <param name="quants">The stock on hand.</param>
/// <param name="movements">The stock movements.</param>
/// <param name="locator">The locator of the bins.</param>
public sealed class InventoryCostLayerKeeper(
    IRepository<InventoryCostLayer> layers,
    IRepository<InventoryCostLayerConsumption> consumptions,
    IRepository<StockItem> items,
    IRepository<StockItemCategory> categories,
    IRepository<StockQuant> quants,
    IRepository<StockMovement> movements,
    BinLocator locator)
{
    /// <summary>
    /// The currency the layers are costed in.
    /// </summary>
    public const string DefaultCurrency = "EUR";

    private readonly Dictionary<Guid, List<InventoryCostLayer>> _open = [];
    private readonly Dictionary<Guid, long> _sequences = [];
    private readonly HashSet<Guid> _handled = [];

    /// <summary>
    /// Tells whether a one-sided movement is half of a move between bins (a release from quarantine), which leaves the cost layers
    /// untouched as an internal transfer does in Laravel.
    /// </summary>
    /// <param name="movement">The movement.</param>
    /// <returns><see langword="true"/> for a release from quarantine.</returns>
    public static bool MovesBetweenBins(StockMovement movement)
    {
        ArgumentNullException.ThrowIfNull(movement);
        return string.Equals(movement.MovementType, StockMovement.QualityReleaseOut, StringComparison.Ordinal)
            || string.Equals(movement.MovementType, StockMovement.QualityReleaseIn, StringComparison.Ordinal);
    }

    /// <summary>
    /// Opens the layer of a receipt (or of any other movement that brings stock in).
    /// </summary>
    /// <param name="item">The stock item.</param>
    /// <param name="movement">The inbound stock movement.</param>
    /// <param name="warehouseId">The warehouse the stock came into, if known.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The layer, added to the unit of work.</returns>
    public Task<InventoryCostLayer> RecordInboundAsync(StockItem item, StockMovement movement, Guid? warehouseId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(movement);
        return RecordInboundCoreAsync(item, movement, warehouseId, cancellationToken);
    }

    /// <summary>
    /// Costs an issue of stock: the cost layers are caught up with the ledger, stock that has no layer is covered by an opening balance and
    /// the quantity is taken from the layers first in, first out.
    /// </summary>
    /// <param name="item">The stock item.</param>
    /// <param name="movement">The outbound stock movement.</param>
    /// <param name="warehouseId">The warehouse the stock left, if known.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What the issue cost.</returns>
    public Task<OutboundCosting> ConsumeOutboundAsync(StockItem item, StockMovement movement, Guid? warehouseId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(movement);
        return ConsumeOutboundCoreAsync(item, movement, warehouseId, cancellationToken);
    }

    /// <summary>
    /// Catches the cost layers up with the stock ledger: a layer is opened for every inbound movement that has none and every outbound
    /// movement that was not costed consumes the layers. The call is idempotent.
    /// </summary>
    /// <param name="itemId">The stock item to catch up, or <see langword="null"/> for all.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of movements that were caught up.</returns>
    public Task<int> SyncAsync(Guid? itemId, CancellationToken cancellationToken) => SyncCoreAsync(itemId, cancellationToken);

    /// <summary>
    /// Adds (or, when negative, takes back) a landed cost per unit to a layer.
    /// </summary>
    /// <param name="layerId">The layer.</param>
    /// <param name="uplift">The change of the landed cost of a unit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the layer is changed.</returns>
    public Task UpliftAsync(Guid layerId, decimal uplift, CancellationToken cancellationToken) => UpliftCoreAsync(layerId, uplift, cancellationToken);

    private static DateTime MomentOf(StockMovement movement) => movement.ExecutedAt ?? movement.CreatedAt ?? DateTime.MinValue;

    private static string SourceOf(StockMovement movement) =>
        movement.OriginDocumentType?.Contains("receipt", StringComparison.OrdinalIgnoreCase) == true ? InventoryCostLayer.ReceiptSource : InventoryCostLayer.AdjustmentSource;

    private static decimal UnitCostOf(string method, InventoryCostLayer layer, StockItem item) => method switch
    {
        ValuationMethods.WeightedAverage when item.CurrentMovingAverageCost > 0m => InventoryMath.Quantity(item.CurrentMovingAverageCost),
        ValuationMethods.StandardCost when item.StandardCost > 0m => InventoryMath.Quantity(item.StandardCost),
        _ => InventoryMath.Quantity(layer.EffectiveUnitCost),
    };

    private static decimal FallbackUnitCost(StockItem item) => InventoryMath.Quantity(item.CurrentMovingAverageCost > 0m ? item.CurrentMovingAverageCost : item.StandardCost);

    private static List<(InventoryCostLayer Layer, decimal Quantity)> Plan(List<InventoryCostLayer> open, Guid? warehouseId, Guid? lotId, decimal quantity)
    {
        var plan = new List<(InventoryCostLayer, decimal)>();
        var remaining = quantity;
        foreach (var layer in open
            .OrderBy(l => warehouseId is not null && l.WarehouseId is not null && l.WarehouseId != warehouseId ? 1 : 0)
            .ThenBy(l => lotId is not null && l.LotId == lotId ? 0 : 1)
            .ThenBy(l => l.ReceivedAt)
            .ThenBy(l => l.LayerSequence))
        {
            var take = Math.Min(remaining, layer.RemainingQuantity);
            if (take <= 0m)
            {
                continue;
            }

            plan.Add((layer, take));
            remaining -= take;
            if (remaining <= 0m)
            {
                break;
            }
        }

        return plan;
    }

    private async Task<InventoryCostLayer> RecordInboundCoreAsync(StockItem item, StockMovement movement, Guid? warehouseId, CancellationToken cancellationToken)
    {
        var set = await WorkingSetAsync(item.Id, cancellationToken).ConfigureAwait(false);
        var sequence = await NextSequenceAsync(item.Id, cancellationToken).ConfigureAwait(false);
        var layer = new InventoryCostLayer(item.Id, SourceOf(movement), MomentOf(movement), sequence, InventoryMath.Quantity(movement.Quantity), InventoryMath.Quantity(movement.UnitCost));
        layer.AssignCompany(item.CompanyId);
        layer.Origin(warehouseId ?? movement.WarehouseId, movement.LotId, movement.Id, movement.OriginDocumentId, DefaultCurrency);
        await layers.AddAsync(layer, cancellationToken).ConfigureAwait(false);
        set.Add(layer);
        _ = _handled.Add(movement.Id);
        return layer;
    }

    private async Task<OutboundCosting> ConsumeOutboundCoreAsync(StockItem item, StockMovement movement, Guid? warehouseId, CancellationToken cancellationToken)
    {
        _ = await SyncCoreAsync(item.Id, cancellationToken).ConfigureAwait(false);
        await CoverUnlayeredStockAsync(item, MomentOf(movement), cancellationToken).ConfigureAwait(false);
        var costing = await ConsumeCoreAsync(item, movement.Id, (warehouseId ?? movement.WarehouseId, movement.LotId), InventoryMath.Quantity(movement.Quantity), (MomentOf(movement), false), cancellationToken).ConfigureAwait(false);
        _ = _handled.Add(movement.Id);
        return costing;
    }

    private async Task CoverUnlayeredStockAsync(StockItem item, DateTime at, CancellationToken cancellationToken)
    {
        var itemId = item.Id;
        var onHand = (await quants.ListAsync(q => q.StockItemId == itemId, cancellationToken).ConfigureAwait(false)).Sum(q => q.QuantityOnHand);
        var set = await WorkingSetAsync(itemId, cancellationToken).ConfigureAwait(false);
        var uncovered = InventoryMath.Quantity(onHand - set.Sum(l => l.RemainingQuantity));
        if (uncovered > 0m)
        {
            _ = await OpenOpeningLayerAsync(item, uncovered, at, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<InventoryCostLayer> OpenOpeningLayerAsync(StockItem item, decimal quantity, DateTime at, CancellationToken cancellationToken)
    {
        var set = await WorkingSetAsync(item.Id, cancellationToken).ConfigureAwait(false);
        var oldest = set.Count == 0 ? at : set.Min(l => l.ReceivedAt);
        var layer = new InventoryCostLayer(item.Id, InventoryCostLayer.OpeningBalanceSource, (oldest < at ? oldest : at).AddSeconds(-1), layerSequence: 0L, quantity, FallbackUnitCost(item));
        layer.AssignCompany(item.CompanyId);
        layer.Origin(warehouseId: null, lotId: null, sourceMovementId: null, receiptId: null, DefaultCurrency);
        await layers.AddAsync(layer, cancellationToken).ConfigureAwait(false);
        set.Add(layer);
        return layer;
    }

    private async Task<OutboundCosting> ConsumeCoreAsync(StockItem item, Guid movementId, (Guid? Warehouse, Guid? Lot) place, decimal quantity, (DateTime At, bool CoverShortfall) mode, CancellationToken cancellationToken)
    {
        var method = await MethodOfAsync(item, cancellationToken).ConfigureAwait(false);
        if (quantity <= 0m)
        {
            return new OutboundCosting(method, 0m, 0m, 0m);
        }

        var set = await WorkingSetAsync(item.Id, cancellationToken).ConfigureAwait(false);
        var plan = Plan(set, place.Warehouse, place.Lot, quantity);
        var shortfall = InventoryMath.Quantity(quantity - plan.Sum(p => p.Quantity));
        if (mode.CoverShortfall && shortfall > 0m)
        {
            var opening = await OpenOpeningLayerAsync(item, shortfall, mode.At, cancellationToken).ConfigureAwait(false);
            plan.Add((opening, shortfall));
        }

        var cogs = 0m;
        var taken = 0m;
        foreach (var (layer, take) in plan)
        {
            var unitCost = UnitCostOf(method, layer, item);
            var amount = InventoryMath.ValueOf(take, unitCost);
            layer.Consume(take);
            var row = new InventoryCostLayerConsumption(layer.Id, item.Id, movementId, take, unitCost, amount, mode.At);
            row.AssignCompany(item.CompanyId);
            await consumptions.AddAsync(row, cancellationToken).ConfigureAwait(false);
            cogs += amount;
            taken += take;
        }

        _ = set.RemoveAll(l => l.RemainingQuantity <= 0m);
        var unit = taken > 0m ? InventoryMath.Quantity(cogs / taken) : 0m;
        return new OutboundCosting(method, taken, unit, InventoryMath.Amount(cogs));
    }

    private async Task<int> SyncCoreAsync(Guid? itemId, CancellationToken cancellationToken)
    {
        var rows = await movements.ListAsync(m => m.StockItemId != null && (itemId == null || m.StockItemId == itemId), cancellationToken).ConfigureAwait(false);
        var oneSided = rows.Where(m => (m.SourceLocationId is null) != (m.DestinationLocationId is null) && !MovesBetweenBins(m) && !_handled.Contains(m.Id)).ToList();
        if (oneSided.Count == 0)
        {
            return 0;
        }

        var knownLayers = (await layers.ListAsync(l => l.SourceMovementId != null && (itemId == null || l.StockItemId == itemId), cancellationToken).ConfigureAwait(false))
            .Select(l => l.SourceMovementId!.Value)
            .ToHashSet();
        var knownIssues = (await consumptions.ListAsync(c => itemId == null || c.StockItemId == itemId, cancellationToken).ConfigureAwait(false))
            .Select(c => c.IssueMovementId)
            .ToHashSet();
        var pending = oneSided
            .Where(m => m.DestinationLocationId is not null ? !knownLayers.Contains(m.Id) : !knownIssues.Contains(m.Id))
            .OrderBy(MomentOf)
            .ThenBy(m => m.Id)
            .ToList();
        if (pending.Count == 0)
        {
            return 0;
        }

        var located = await locator.LocateAsync([.. pending.Select(m => m.SourceLocationId ?? m.DestinationLocationId!.Value).Distinct()], cancellationToken).ConfigureAwait(false);
        var itemIds = pending.Select(m => m.StockItemId!.Value).Distinct().ToArray();
        var stock = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var caughtUp = 0;
        foreach (var movement in pending.Where(m => stock.ContainsKey(m.StockItemId!.Value)))
        {
            var item = stock[movement.StockItemId!.Value];
            var warehouse = located.TryGetValue(movement.SourceLocationId ?? movement.DestinationLocationId!.Value, out var place) ? place.WarehouseId : movement.WarehouseId;
            if (movement.DestinationLocationId is not null)
            {
                _ = await RecordInboundCoreAsync(item, movement, warehouse, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                _ = await ConsumeCoreAsync(item, movement.Id, (warehouse, movement.LotId), InventoryMath.Quantity(movement.Quantity), (MomentOf(movement), true), cancellationToken).ConfigureAwait(false);
                _ = _handled.Add(movement.Id);
            }

            caughtUp++;
        }

        return caughtUp;
    }

    private async Task UpliftCoreAsync(Guid layerId, decimal uplift, CancellationToken cancellationToken)
    {
        var known = _open.Values.SelectMany(set => set).FirstOrDefault(l => l.Id == layerId);
        var layer = known ?? await layers.GetByIdAsync(layerId, cancellationToken).ConfigureAwait(false);
        layer?.Uplift(InventoryMath.Quantity(uplift));
    }

    private async Task<string> MethodOfAsync(StockItem item, CancellationToken cancellationToken)
    {
        var category = await categories.GetByIdAsync(item.CategoryId, cancellationToken).ConfigureAwait(false);
        return ValuationMethods.Effective(item.ValuationMethod, category?.ValuationMethod).Method;
    }

    private async Task<List<InventoryCostLayer>> WorkingSetAsync(Guid itemId, CancellationToken cancellationToken)
    {
        if (_open.TryGetValue(itemId, out var cached))
        {
            return cached;
        }

        var set = new List<InventoryCostLayer>();
        foreach (var row in await layers.ListAsync(l => l.StockItemId == itemId && l.RemainingQuantity > 0m, cancellationToken).ConfigureAwait(false))
        {
            set.Add(await layers.GetByIdAsync(row.Id, cancellationToken).ConfigureAwait(false) ?? row);
        }

        _open[itemId] = set;
        return set;
    }

    private async Task<long> NextSequenceAsync(Guid itemId, CancellationToken cancellationToken)
    {
        if (!_sequences.TryGetValue(itemId, out var last))
        {
            var existing = await layers.ListAsync(l => l.StockItemId == itemId, cancellationToken).ConfigureAwait(false);
            last = existing.Count == 0 ? 0L : existing.Max(l => l.LayerSequence);
        }

        _sequences[itemId] = last + 1;
        return last + 1;
    }
}
