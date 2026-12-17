// <copyright file="FinishedGoodsRevaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Valuation;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionOrders.Costing;

/// <summary>Moves the finished goods received at standard cost to the actual cost of their order.</summary>
/// <param name="movements">The stock movements.</param>
/// <param name="layers">The cost layers.</param>
/// <param name="quants">The stock quantities.</param>
/// <param name="categories">The stock categories.</param>
/// <param name="keeper">The layer keeper.</param>
public sealed class FinishedGoodsRevaluator(
    IRepository<StockMovement> movements,
    IRepository<InventoryCostLayer> layers,
    IRepository<StockQuant> quants,
    IRepository<StockItemCategory> categories,
    InventoryCostLayerKeeper keeper)
{
    /// <summary>Adds the share still on hand to the layers and to the average cost.</summary>
    /// <param name="order">The order.</param>
    /// <param name="item">The produced stock item.</param>
    /// <param name="residual">The work in progress left.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The capitalised part and the part of the units already issued.</returns>
    public Task<(decimal Capitalized, decimal Remainder)> RevalueAsync(ManufacturingProductionOrder order, StockItem item, decimal residual, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(item);
        return RevalueCoreAsync(order, item, residual, cancellationToken);
    }

    private async Task<(decimal Capitalized, decimal Remainder)> RevalueCoreAsync(ManufacturingProductionOrder order, StockItem item, decimal residual, CancellationToken cancellationToken)
    {
        var orderId = order.Id;
        var itemId = item.Id;
        var received = await movements.ListAsync(m => m.OriginDocumentId == orderId && m.StockItemId == itemId && m.Quantity > 0m, cancellationToken).ConfigureAwait(false);
        var quantity = received.Sum(m => m.Quantity);
        if (quantity <= 0m || residual == 0m)
        {
            return (0m, residual);
        }

        var ids = received.Select(m => (Guid?)m.Id).ToList();
        var created = await layers.ListAsync(l => ids.Contains(l.SourceMovementId), cancellationToken).ConfigureAwait(false);
        var onHand = (await quants.ListAsync(q => q.StockItemId == itemId, cancellationToken).ConfigureAwait(false)).Sum(q => q.QuantityOnHand);
        var remaining = created.Sum(l => l.RemainingQuantity);
        var held = created.Count > 0 ? remaining : Math.Min(onHand, quantity);
        var capitalized = ProductionAmounts.Money(residual * Math.Clamp(held / quantity, 0m, 1m));
        if (capitalized == 0m)
        {
            return (0m, residual);
        }

        if (remaining > 0m)
        {
            var uplift = ProductionAmounts.UnitCost(capitalized / remaining);
            foreach (var layer in created.Where(l => l.RemainingQuantity > 0m))
            {
                await keeper.UpliftAsync(layer.Id, uplift, cancellationToken).ConfigureAwait(false);
            }
        }

        var category = await categories.GetByIdAsync(item.CategoryId, cancellationToken).ConfigureAwait(false);
        if (onHand > 0m && string.Equals(ValuationMethods.Effective(item.ValuationMethod, category?.ValuationMethod).Method, ValuationMethods.WeightedAverage, StringComparison.Ordinal))
        {
            var average = ProductionAmounts.UnitCost(((onHand * item.CurrentMovingAverageCost) + capitalized) / onHand);
            item.SetCostAndSize(item.StandardCost, Math.Max(0m, average), item.WeightKg, item.VolumeM3);
        }

        return (capitalized, ProductionAmounts.Money(residual - capitalized));
    }
}
