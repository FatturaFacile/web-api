// <copyright file="PackagingCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Packing;

/// <summary>
/// Works out cartons, pallets and weights from the packaging data of the item master (the legacy "PackagingCalculator"). A
/// carton or pallet that is not full still counts as one, and an item without packaging data stays loose, weighing its goods
/// only. Like the legacy decimal arithmetic, the results are truncated, not rounded.
/// </summary>
public static class PackagingCalculator
{
    /// <summary>
    /// Plans one item.
    /// </summary>
    /// <param name="item">The stock item.</param>
    /// <param name="quantity">The quantity to pack.</param>
    /// <returns>The plan.</returns>
    public static PackingLinePlanDto ForItem(StockItem item, decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(item);
        var amount = Truncate(quantity, 4);
        var cartons = item.UnitsPerCarton is { } perCarton and > 0 ? CeilDivide(amount, perCarton) : 0;
        var pallets = cartons > 0 && item.CartonsPerPallet is { } perPallet and > 0 ? CeilDivide(cartons, perPallet) : 0;
        var net = Truncate(amount * (item.NetWeightKg ?? item.WeightKg ?? 0m), 3);
        var tare = Truncate(cartons * (item.CartonTareKg ?? 0m), 3) + Truncate(pallets * (item.PalletTareKg ?? 0m), 3);
        return new PackingLinePlanDto(
            item.Id,
            amount,
            item.UnitsPerCarton,
            cartons,
            pallets,
            net,
            tare,
            net + tare,
            Truncate(amount * (item.VolumeM3 ?? 0m), 5));
    }

    /// <summary>
    /// Plans a set of items.
    /// </summary>
    /// <param name="lines">The items with their quantities.</param>
    /// <returns>The plan of each item and the totals.</returns>
    public static PackingPlanDto ForLines(IReadOnlyList<(StockItem Item, decimal Quantity)> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        var plans = lines.Select(l => ForItem(l.Item, l.Quantity)).ToList();
        return new PackingPlanDto(
            plans,
            plans.Sum(p => p.Cartons),
            plans.Sum(p => p.Pallets),
            plans.Sum(p => p.NetWeightKg),
            plans.Sum(p => p.GrossWeightKg),
            plans.Sum(p => p.VolumeM3));
    }

    private static int CeilDivide(decimal dividend, decimal divisor) => (int)Math.Ceiling(Truncate(dividend / divisor, 8));

    private static decimal Truncate(decimal value, int decimals) => Math.Round(value, decimals, MidpointRounding.ToZero);
}
