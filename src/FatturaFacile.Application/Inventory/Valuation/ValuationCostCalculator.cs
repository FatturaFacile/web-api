// <copyright file="ValuationCostCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Works out the unit cost of an item at a moment from its movements (the legacy "StockValuationReportService::unitCostAt"). There are no
/// persistent cost layers yet, so the FIFO cost is that of the latest receipts and the average is the one of the ledger.
/// </summary>
public static class ValuationCostCalculator
{
    /// <summary>
    /// Gets the unit cost of the item.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <param name="method">The canonical method.</param>
    /// <param name="quantity">The quantity to value.</param>
    /// <param name="history">The movements of the item up to the moment.</param>
    /// <returns>The unit cost and its source.</returns>
    public static ValuationCost Calculate(StockItem item, string method, decimal quantity, IReadOnlyList<StockMovement> history)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(history);
        return method switch
        {
            ValuationMethods.StandardCost => new ValuationCost(InventoryMath.Quantity(item.StandardCost), "standard_cost"),
            ValuationMethods.Fifo => FifoCost(item, InventoryMath.Quantity(quantity), history),
            _ => MovingAverage(item, history),
        };
    }

    private static ValuationCost MovingAverage(StockItem item, IReadOnlyList<StockMovement> history)
    {
        var quantity = 0m;
        var value = 0m;
        foreach (var movement in history.Where(IsOneSided))
        {
            var sign = movement.DestinationLocationId is null ? -1m : 1m;
            quantity += sign * movement.Quantity;
            value += sign * movement.TotalValuation;
        }

        return quantity > 0m && value >= 0m
            ? new ValuationCost(InventoryMath.Quantity(value / quantity), "movements")
            : new ValuationCost(InventoryMath.Quantity(item.CurrentMovingAverageCost), "current_moving_average");
    }

    private static ValuationCost FifoCost(StockItem item, decimal quantity, IReadOnlyList<StockMovement> history)
    {
        if (quantity <= 0m)
        {
            return MovingAverage(item, history);
        }

        var remaining = quantity;
        var value = 0m;
        foreach (var receipt in history
            .Where(m => m.SourceLocationId is null && m.DestinationLocationId is not null)
            .OrderByDescending(m => m.ExecutedAt)
            .ThenByDescending(m => m.Id))
        {
            if (remaining <= 0m)
            {
                break;
            }

            var take = Math.Min(receipt.Quantity, remaining);
            value += take * receipt.UnitCost;
            remaining -= take;
        }

        if (remaining <= 0m)
        {
            return new ValuationCost(InventoryMath.Quantity(value / quantity), "fifo_layers");
        }

        value += remaining * MovingAverage(item, history).UnitCost;
        return new ValuationCost(InventoryMath.Quantity(value / quantity), "fifo_layers_and_moving_average");
    }

    private static bool IsOneSided(StockMovement movement) =>
        (movement.SourceLocationId is null && movement.DestinationLocationId is not null) || (movement.SourceLocationId is not null && movement.DestinationLocationId is null);
}
