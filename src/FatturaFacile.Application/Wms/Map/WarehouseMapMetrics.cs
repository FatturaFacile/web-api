// <copyright file="WarehouseMapMetrics.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Wms.Map;

/// <summary>
/// The metrics of the warehouse map and the rules that put a bin in a bucket (Laravel "WarehouseMapService").
/// </summary>
public static class WarehouseMapMetrics
{
    /// <summary>The fill level metric.</summary>
    public const string Occupancy = "occupancy";

    /// <summary>The ABC velocity class metric.</summary>
    public const string Abc = "abc";

    /// <summary>The temperature class metric.</summary>
    public const string Temperature = "temperature";

    /// <summary>The blocked or free metric.</summary>
    public const string Blocked = "blocked";

    /// <summary>Gets every accepted metric.</summary>
    public static IReadOnlyList<string> All { get; } = [Occupancy, Abc, Temperature, Blocked];

    /// <summary>Computes the fill level of a bin: the highest of the weight, volume and handling unit ratios, capped at 100.</summary>
    /// <param name="bin">The bin.</param>
    /// <param name="weightKg">The weight held.</param>
    /// <param name="volumeM3">The volume held.</param>
    /// <param name="items">The number of distinct stock items held.</param>
    /// <param name="loadUnits">The number of load units held.</param>
    /// <returns>The percentage with one decimal; null when the bin holds something but has no limit to compare with.</returns>
    public static double? OccupancyPercent(WarehouseBin bin, decimal weightKg, decimal volumeM3, int items, int loadUnits)
    {
        ArgumentNullException.ThrowIfNull(bin);
        var ratios = new List<double>(3);
        if (bin.MaxWeightKg is > 0m)
        {
            ratios.Add((double)(weightKg / bin.MaxWeightKg.Value * 100m));
        }

        if (bin.MaxVolumeCbm is > 0m)
        {
            ratios.Add((double)(volumeM3 / bin.MaxVolumeCbm.Value * 100m));
        }

        if (bin.MaxHandlingUnits is > 0)
        {
            ratios.Add((double)loadUnits / bin.MaxHandlingUnits.Value * 100d);
        }

        double? untouched = items > 0 || loadUnits > 0 ? null : 0d;
        return ratios.Count > 0 ? Math.Round(Math.Min(100d, Math.Max(0d, ratios.Max())), 1, MidpointRounding.AwayFromZero) : untouched;
    }

    /// <summary>Puts a bin in a bucket for a metric.</summary>
    /// <param name="metric">The metric.</param>
    /// <param name="bin">The bin.</param>
    /// <param name="percent">The fill level of the bin.</param>
    /// <returns>The bucket.</returns>
    public static string Bucket(string metric, WarehouseBin bin, double? percent)
    {
        ArgumentNullException.ThrowIfNull(bin);
        return metric switch
        {
            Abc => bin.AbcVelocityClass is { } velocity ? velocity.ToUpperInvariant() : "none",
            Blocked => bin.IsLocked ? "blocked" : "free",
            Temperature => TemperatureBucket(bin),
            _ => OccupancyBucket(bin, percent),
        };
    }

    private static string TemperatureBucket(WarehouseBin bin) => (bin.MinTempC, bin.MaxTempC) switch
    {
        (null, null) => "none",
        (_, <= -10m) => "frozen",
        (_, <= 10m) => "chilled",
        (decimal min, _) when min >= 25m => "warm",
        _ => "ambient",
    };

    private static string OccupancyBucket(WarehouseBin bin, double? percent) => (bin.IsLocked, percent) switch
    {
        (true, _) => "blocked",
        (_, null) => "unknown",
        (_, <= 0d) => "empty",
        (_, < 50d) => "low",
        (_, < 80d) => "medium",
        (_, < 100d) => "high",
        _ => "full",
    };
}
