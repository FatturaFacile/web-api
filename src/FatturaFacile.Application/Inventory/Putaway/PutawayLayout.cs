// <copyright file="PutawayLayout.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Bins;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Putaway;

/// <summary>
/// The bins of a warehouse with what they hold: the data a putaway suggestion ranks.
/// </summary>
/// <param name="allBins">Every bin of the warehouse.</param>
/// <param name="located">The location of the bins, by bin.</param>
/// <param name="occupancy">What the storable bins hold, by bin.</param>
/// <param name="stock">The stock records of the storable bins that hold something.</param>
public sealed class PutawayLayout(
    IReadOnlyList<WarehouseBin> allBins,
    IReadOnlyDictionary<Guid, BinLocation> located,
    IReadOnlyDictionary<Guid, BinOccupancyDto> occupancy,
    IReadOnlyList<StockQuant> stock)
{
    /// <summary>
    /// Gets the bins that take putaway: not locked, of a storage, picking or bulk type, outside quarantine and transit zones.
    /// </summary>
    public IReadOnlyList<WarehouseBin> Storable { get; } =
    [
        .. allBins.Where(b => !b.IsLocked
            && PutawayRule.BinTypes.Contains(b.BinType, StringComparer.Ordinal)
            && located.TryGetValue(b.Id, out var location)
            && !WarehouseZone.BlockedTypes.Contains(location.ZoneType, StringComparer.Ordinal)),
    ];

    /// <summary>
    /// Measures the distance of a bin to the nearest dock.
    /// </summary>
    /// <param name="bin">The bin.</param>
    /// <param name="docks">The docks.</param>
    /// <returns>The distance, or <see langword="null"/> when there is no dock or the bin has no coordinates.</returns>
    public static double? DistanceToDock(WarehouseBin bin, IReadOnlyList<WarehouseBin> docks)
    {
        ArgumentNullException.ThrowIfNull(bin);
        ArgumentNullException.ThrowIfNull(docks);
        if (docks.Count == 0 || bin.CoordX is not { } x || bin.CoordY is not { } y)
        {
            return null;
        }

        var z = (double)(bin.CoordZ ?? 0m);
        return docks.Min(dock => Math.Sqrt(
            Math.Pow((double)x - (double)dock.CoordX!.Value, 2)
            + Math.Pow((double)y - (double)dock.CoordY!.Value, 2)
            + Math.Pow(z - (double)(dock.CoordZ ?? 0m), 2)));
    }

    /// <summary>
    /// Gets the occupancy of a bin.
    /// </summary>
    /// <param name="bin">The bin.</param>
    /// <returns>What the bin holds.</returns>
    public BinOccupancyDto OccupancyOf(WarehouseBin bin)
    {
        ArgumentNullException.ThrowIfNull(bin);
        return occupancy[bin.Id];
    }

    /// <summary>
    /// Gets the stock records that hold something in a bin.
    /// </summary>
    /// <param name="bin">The bin.</param>
    /// <returns>The stock records.</returns>
    public IReadOnlyList<StockQuant> HeldIn(WarehouseBin bin)
    {
        ArgumentNullException.ThrowIfNull(bin);
        return [.. stock.Where(q => q.WarehouseBinId == bin.Id)];
    }

    /// <summary>
    /// Gets the location of a bin.
    /// </summary>
    /// <param name="bin">The bin.</param>
    /// <returns>The location.</returns>
    public BinLocation LocationOf(WarehouseBin bin)
    {
        ArgumentNullException.ThrowIfNull(bin);
        return located[bin.Id];
    }

    /// <summary>
    /// Gets the storable bins a rule points at.
    /// </summary>
    /// <param name="rule">The rule.</param>
    /// <returns>The candidate bins.</returns>
    public IReadOnlyList<WarehouseBin> Candidates(PutawayRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        IEnumerable<WarehouseBin> found = Storable;
        if (rule.TargetBinId is { } binId)
        {
            found = found.Where(b => b.Id == binId);
        }
        else if (rule.TargetZoneId is { } zoneId)
        {
            found = found.Where(b => located[b.Id].ZoneId == zoneId);
        }

        if (rule.BinType is { } binType)
        {
            found = found.Where(b => string.Equals(b.BinType, binType, StringComparison.Ordinal));
        }

        return [.. found];
    }

    /// <summary>
    /// Gets the docks the distance is measured to: shipping docks for fast movers (class A), receiving docks for slow ones (class C).
    /// </summary>
    /// <param name="abcClass">The ABC class.</param>
    /// <returns>The docks that have coordinates.</returns>
    public IReadOnlyList<WarehouseBin> Docks(string? abcClass)
    {
        var type = abcClass switch
        {
            "A" => "shipping",
            "C" => "receiving",
            _ => null,
        };
        return type is null
            ? []
            : [.. allBins.Where(b => string.Equals(b.BinType, type, StringComparison.Ordinal) && b.CoordX is not null && b.CoordY is not null)];
    }

    /// <summary>
    /// Ranks bins for a strategy: for "consolidate" the bins that hold the item first, then the empty ones, then the bins of other items;
    /// for "empty_bin" the empty bins first. Ties go by the distance to the dock, the pick sequence and the code.
    /// </summary>
    /// <param name="candidates">The bins.</param>
    /// <param name="itemId">The item.</param>
    /// <param name="strategy">The strategy.</param>
    /// <param name="docks">The docks.</param>
    /// <returns>The bins, best first.</returns>
    public IReadOnlyList<WarehouseBin> Rank(IReadOnlyList<WarehouseBin> candidates, Guid itemId, string strategy, IReadOnlyList<WarehouseBin> docks)
    {
        ArgumentNullException.ThrowIfNull(candidates);
        var holding = stock.Where(q => q.StockItemId == itemId).Select(q => q.WarehouseBinId).ToHashSet();
        var occupied = stock.Select(q => q.WarehouseBinId).ToHashSet();
        return
        [
            .. candidates
                .OrderBy(b => StrategyRank(strategy, holding.Contains(b.Id), occupied.Contains(b.Id)))
                .ThenBy(b => DistanceToDock(b, docks) ?? double.MaxValue)
                .ThenBy(b => b.PickSequence ?? int.MaxValue)
                .ThenBy(b => b.Code, StringComparer.Ordinal),
        ];
    }

    /// <summary>
    /// Writes the path of a bin in the warehouse.
    /// </summary>
    /// <param name="bin">The bin.</param>
    /// <returns>The codes of the zone, aisle, rack and bin, joined by "-".</returns>
    public string PathOf(WarehouseBin bin)
    {
        var location = LocationOf(bin);
        return string.Join('-', location.ZoneCode, location.AisleCode, location.RackCode, bin.Code);
    }

    private static int StrategyRank(string strategy, bool holdsItem, bool isOccupied) => (strategy, holdsItem, isOccupied) switch
    {
        (PutawayRule.Consolidate, true, _) => 0,
        (PutawayRule.Consolidate, false, true) => 2,
        (PutawayRule.Consolidate, false, false) => 1,
        (PutawayRule.EmptyBin, _, true) => 1,
        _ => 0,
    };
}
