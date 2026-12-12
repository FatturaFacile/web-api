// <copyright file="ShipmentLinePlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// Spreads the picked quantity of each product over the open lines of the order that sell it, in line order (the legacy
/// "ShipmentConfirmationService::orderLines").
/// </summary>
public static class ShipmentLinePlanner
{
    /// <summary>
    /// Plans the quantities to ship.
    /// </summary>
    /// <param name="orderLines">The lines of the order, in line order.</param>
    /// <param name="pickedByProduct">The quantity picked of each product.</param>
    /// <returns>The quantity to ship of each order line.</returns>
    /// <exception cref="BusinessRuleViolationException">More was picked than the order still has open.</exception>
    public static IReadOnlyList<(SalesOrderItem Item, decimal Quantity)> Plan(IReadOnlyList<SalesOrderItem> orderLines, IReadOnlyDictionary<Guid, decimal> pickedByProduct)
    {
        ArgumentNullException.ThrowIfNull(orderLines);
        ArgumentNullException.ThrowIfNull(pickedByProduct);
        var left = new Dictionary<Guid, decimal>(pickedByProduct);
        var plan = new List<(SalesOrderItem, decimal)>();
        foreach (var item in orderLines)
        {
            if (item.ProductId is not { } productId || !left.TryGetValue(productId, out var remaining) || remaining <= 0m)
            {
                continue;
            }

            var take = Math.Min(Math.Max(0m, item.OpenQuantity), remaining);
            if (take > 0m)
            {
                plan.Add((item, take));
                left[productId] = InventoryMath.Quantity(remaining - take);
            }
        }

        return left.Values.Any(q => q > 0m) ? throw InventoryShipmentErrors.MoreThanOpen() : plan;
    }
}
