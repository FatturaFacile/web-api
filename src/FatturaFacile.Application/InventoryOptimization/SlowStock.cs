// <copyright file="SlowStock.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The slow stock.</summary>
public static class SlowStock
{
    private static readonly int[] Thresholds = [90, 180, 365];

    /// <summary>Runs the summarize operation.</summary>
    /// <param name="stock">The stock.</param>
    /// <returns>The result.</returns>
    public static SlobDto Summarize(IReadOnlyList<(decimal Value, int IdleDays, bool IsClassZ)> stock)
    {
        ArgumentNullException.ThrowIfNull(stock);
        var inventory = stock.Sum(s => s.Value);
        var slow = stock.Where(s => s.IdleDays >= Thresholds[0]).ToList();
        var buckets = Thresholds.Select((minimum, i) =>
        {
            var upper = i + 1 < Thresholds.Length ? Thresholds[i + 1] : int.MaxValue;
            var own = slow.Where(s => s.IdleDays >= minimum && s.IdleDays < upper).ToList();
            return new SlobBucketDto(minimum.ToString(System.Globalization.CultureInfo.InvariantCulture), minimum, Math.Round(own.Sum(s => s.Value), 2, MidpointRounding.AwayFromZero), own.Count);
        }).ToList();
        var total = slow.Sum(s => s.Value);
        return new SlobDto(
            Math.Round(total, 2, MidpointRounding.AwayFromZero),
            inventory > 0m ? Math.Round(total / inventory * 100m, 2, MidpointRounding.AwayFromZero) : 0m,
            Math.Round(slow.Where(s => s.IsClassZ).Sum(s => s.Value), 2, MidpointRounding.AwayFromZero),
            buckets);
    }
}
