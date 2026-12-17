// <copyright file="MrpLotSizing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionOrders.Common;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>The lot size rules of planned orders.</summary>
public static class MrpLotSizing
{
    private const int MaxLots = 1000;

    /// <summary>Covers a shortfall: at least the minimum lot, rounded up to the multiple, split at the maximum.</summary>
    /// <param name="shortfall">The missing quantity.</param>
    /// <param name="minimum">The minimum lot.</param>
    /// <param name="multiple">The lot multiple.</param>
    /// <param name="maximum">The maximum lot.</param>
    /// <returns>The quantities of the orders.</returns>
    public static IReadOnlyList<decimal> Lots(decimal shortfall, decimal minimum, decimal? multiple, decimal? maximum)
    {
        var quantity = Math.Max(shortfall, Math.Max(minimum, 0m));
        if (multiple is > 0m)
        {
            quantity = Math.Ceiling(quantity / multiple.Value) * multiple.Value;
        }

        quantity = ProductionAmounts.Quantity(quantity);
        if (maximum is not > 0m || quantity <= maximum.Value)
        {
            return [quantity];
        }

        var lots = new List<decimal>();
        while (quantity > 0m && lots.Count < MaxLots)
        {
            var lot = Math.Min(quantity, maximum.Value);
            lots.Add(lot);
            quantity -= lot;
        }

        return lots;
    }
}
