// <copyright file="InventoryLandedCostAllocator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Valuation;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// The allocation engine of the landed costs (the legacy "LandedCostAllocationService"): the targets are the cost layers of the goods
/// receipts, one per receipt, item and lot. The bases are the value (quantity times unit cost), the weight, the volume or the quantity.
/// Each share is split between the stock on hand, the goods already sold and, for standard cost items, the purchase price variance.
/// </summary>
/// <param name="layers">The cost layers.</param>
/// <param name="items">The stock items.</param>
/// <param name="categories">The item categories.</param>
/// <param name="quants">The stock on hand.</param>
/// <param name="receipts">The purchase receipts.</param>
public sealed class InventoryLandedCostAllocator(
    InventoryCostLayerBuilder layers,
    IRepository<StockItem> items,
    IRepository<StockItemCategory> categories,
    IRepository<StockQuant> quants,
    IRepository<PurchaseReceipt> receipts)
{
    /// <summary>
    /// Gets the receipts of a request: the named receipts and the receipts of the named purchase orders that have cost layers.
    /// </summary>
    /// <param name="receiptIds">The receipts the request names.</param>
    /// <param name="orderIds">The purchase orders the request names.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The distinct receipts.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">A purchase order has nothing received with cost layers.</exception>
    public Task<IReadOnlyList<Guid>> ResolveReceiptsAsync(IReadOnlyList<string>? receiptIds, IReadOnlyList<string>? orderIds, CancellationToken cancellationToken) =>
        ResolveReceiptsCoreAsync(receiptIds, orderIds, cancellationToken);

    /// <summary>
    /// Computes the shares of an amount.
    /// </summary>
    /// <param name="key">The allocation key.</param>
    /// <param name="total">The amount in the company currency.</param>
    /// <param name="receiptIds">The receipts to spread it over.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The shares, one per cost layer.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">A receipt has no layers, an item lacks the weight or volume, or no basis is positive.</exception>
    public Task<IReadOnlyList<LandedCostLine>> AllocateAsync(string key, decimal total, IReadOnlyList<Guid> receiptIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(receiptIds);
        return AllocateCoreAsync(key, total, receiptIds, cancellationToken);
    }

    private static decimal BasisOf(string key, InventoryCostLayerDto layer, StockItem item) => key switch
    {
        InventoryLandedCostStatuses.KeyWeight => layer.OriginalQuantity * (item.WeightKg ?? 0m),
        InventoryLandedCostStatuses.KeyVolume => layer.OriginalQuantity * (item.VolumeM3 ?? 0m),
        InventoryLandedCostStatuses.KeyQuantity => layer.OriginalQuantity,
        _ => layer.OriginalQuantity * layer.UnitCost,
    };

    private static (decimal ToInventory, decimal ToCogs, decimal ToVariance) Split(string method, InventoryCostLayerDto layer, decimal onHand, decimal allocated)
    {
        var original = layer.OriginalQuantity;
        if (original <= 0m || (string.Equals(method, ValuationMethods.WeightedAverage, StringComparison.Ordinal) && onHand <= 0m))
        {
            return (0m, allocated, 0m);
        }

        var sold = Math.Min(Math.Max(0m, original - layer.RemainingQuantity), original);
        var toCogs = InventoryMath.Amount(allocated * sold / original);
        var remainder = InventoryMath.Amount(allocated - toCogs);
        return string.Equals(method, ValuationMethods.StandardCost, StringComparison.Ordinal) ? (0m, toCogs, remainder) : (remainder, toCogs, 0m);
    }

    private static void AssertPhysicalBasis(string key, List<InventoryCostLayerDto> targets, Dictionary<Guid, StockItem> stock)
    {
        Func<StockItem, decimal?>? value = key switch
        {
            InventoryLandedCostStatuses.KeyWeight => i => i.WeightKg,
            InventoryLandedCostStatuses.KeyVolume => i => i.VolumeM3,
            _ => null,
        };
        if (value is null)
        {
            return;
        }

        var offending = targets.Select(l => stock[l.ItemId]).Where(i => !(value(i) > 0m)).Select(i => i.Sku).Distinct(StringComparer.Ordinal).ToList();
        if (offending.Count > 0)
        {
            throw InventoryLandedCostErrors.MissingBasis(key, offending);
        }
    }

    private async Task<IReadOnlyList<Guid>> ResolveReceiptsCoreAsync(IReadOnlyList<string>? receiptIds, IReadOnlyList<string>? orderIds, CancellationToken cancellationToken)
    {
        var resolved = (receiptIds ?? []).Select(Guid.Parse).ToList();
        var orders = (orderIds ?? []).Select(Guid.Parse).Distinct().ToList();
        if (orders.Count > 0)
        {
            var ordersKeys = orders.ToArray();
            var found = await receipts.ListAsync(r => ordersKeys.Contains(r.PurchaseOrderId), cancellationToken).ConfigureAwait(false);
            var withLayers = (await layers.BuildAsync(itemId: null, warehouseId: null, lotId: null, openOnly: false, cancellationToken).ConfigureAwait(false))
                .Where(l => l.ReceiptId != null)
                .Select(l => l.ReceiptId!.Value)
                .ToHashSet();
            var usable = found.Where(r => withLayers.Contains(r.Id)).ToList();
            var missing = orders.Except(usable.Select(r => r.PurchaseOrderId)).ToList();
            if (missing.Count > 0)
            {
                throw InventoryLandedCostErrors.NoReceiptsForOrders(missing);
            }

            resolved.AddRange(usable.OrderBy(r => r.ReceiptNumber, StringComparer.Ordinal).Select(r => r.Id));
        }

        return [.. resolved.Distinct()];
    }

    private async Task<IReadOnlyList<LandedCostLine>> AllocateCoreAsync(string key, decimal total, IReadOnlyList<Guid> receiptIds, CancellationToken cancellationToken)
    {
        var wanted = receiptIds.Distinct().ToList();
        var targets = (await layers.BuildAsync(itemId: null, warehouseId: null, lotId: null, openOnly: false, cancellationToken).ConfigureAwait(false))
            .Where(l => l.ReceiptId != null && wanted.Contains(l.ReceiptId.Value))
            .ToList();
        var missing = wanted.Except(targets.Select(l => l.ReceiptId!.Value)).ToList();
        if (missing.Count > 0)
        {
            throw InventoryLandedCostErrors.NoLayers(missing);
        }

        var itemIds = targets.Select(l => l.ItemId).Distinct().ToArray();
        var stock = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var categoryIds = stock.Values.Select(i => i.CategoryId).Distinct().ToArray();
        var methods = (await categories.ListAsync(c => categoryIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.ValuationMethod);
        AssertPhysicalBasis(key, targets, stock);

        var weights = targets.ConvertAll(l => BasisOf(key, l, stock[l.ItemId]));
        if (weights.Sum() <= 0m)
        {
            throw InventoryLandedCostErrors.NoPositiveBasis(key);
        }

        var positive = Enumerable.Range(0, targets.Count).Where(i => weights[i] > 0m).ToList();
        var parts = LandedCostSplitter.Allocate(total, [.. positive.Select(i => weights[i])]);
        var onHand = (await quants.ListAsync(q => itemIds.Contains(q.StockItemId), cancellationToken).ConfigureAwait(false))
            .GroupBy(q => q.StockItemId)
            .ToDictionary(g => g.Key, g => g.Sum(q => q.QuantityOnHand));
        var lines = new List<LandedCostLine>();
        for (var position = 0; position < positive.Count; position++)
        {
            var layer = targets[positive[position]];
            var item = stock[layer.ItemId];
            var method = ValuationMethods.Effective(item.ValuationMethod, methods.GetValueOrDefault(item.CategoryId)).Method;
            var (toInventory, toCogs, toVariance) = Split(method, layer, onHand.GetValueOrDefault(item.Id), parts[position]);
            lines.Add(new LandedCostLine(layer.ReceiptId!.Value, layer.Id, item.Id, layer.LotId, method, Math.Round(weights[positive[position]], 6, MidpointRounding.AwayFromZero), parts[position], toInventory, toCogs, toVariance, layer.RemainingQuantity, onHand.GetValueOrDefault(item.Id)));
        }

        return lines;
    }
}
