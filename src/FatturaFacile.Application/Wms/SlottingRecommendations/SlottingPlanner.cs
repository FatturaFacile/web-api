// <copyright file="SlottingPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.SlottingRecommendations;

/// <summary>
/// The slotting analysis of a warehouse (Laravel "SlottingService::generate"): the stocked items are ranked by picks, the busiest ones
/// that make 80 percent of the picks are class A, the next ones up to 95 percent class B and the rest class C. Each class has a bin type
/// it belongs in (picking, storage, bulk) unless an active slotting rule says otherwise; an item that sits in the wrong bin type gets the
/// first free bin of the right type, the nearest to the dock for class A and B and the farthest for class C.
/// </summary>
public static class SlottingPlanner
{
    private const string ClassA = "A";
    private const string ClassB = "B";
    private const string ClassC = "C";
    private const int ClassAShare = 80;
    private const int ClassBShare = 95;

    /// <summary>Plans the moves of a warehouse.</summary>
    /// <param name="bins">The bins of the warehouse.</param>
    /// <param name="stock">The stock per item and bin.</param>
    /// <param name="picks">The picks per item.</param>
    /// <param name="rules">The active slotting rules, in order of priority.</param>
    /// <param name="periodDays">The days of picks analysed.</param>
    /// <returns>The plan.</returns>
    public static SlottingPlan Plan(
        IReadOnlyList<WmsBinPlacement> bins,
        IReadOnlyList<SlottingStockRow> stock,
        IReadOnlyDictionary<Guid, int> picks,
        IReadOnlyList<SlottingRule> rules,
        int periodDays)
    {
        ArgumentNullException.ThrowIfNull(bins);
        ArgumentNullException.ThrowIfNull(stock);
        ArgumentNullException.ThrowIfNull(picks);
        ArgumentNullException.ThrowIfNull(rules);
        var binById = bins.ToDictionary(b => b.BinId);
        var stocked = stock
            .GroupBy(s => s.StockItemId)
            .ToDictionary(g => g.Key, g => g.GroupBy(s => s.BinId).ToDictionary(b => b.Key, b => b.Sum(s => s.Quantity)));
        var occupied = stocked.Values.SelectMany(b => b.Keys).ToHashSet();
        var taken = new HashSet<Guid>();
        var moves = new List<SlottingMove>();
        var withoutBin = 0;
        foreach (var (itemId, abcClass) in Classify(picks, [.. stocked.Keys]))
        {
            var velocity = Velocity(picks.GetValueOrDefault(itemId), periodDays);
            var rule = rules.FirstOrDefault(r => Matches(r, abcClass, velocity));
            var wantedType = rule?.TargetBinType ?? DefaultBinType(abcClass);
            var fromId = HoldingMost(stocked[itemId]);
            if (!binById.TryGetValue(fromId, out var from) || IsPlaced(from, wantedType, rule?.TargetZoneId))
            {
                continue;
            }

            var target = Candidates(bins, wantedType, rule?.TargetZoneId, abcClass).FirstOrDefault(b => !occupied.Contains(b.BinId) && !taken.Contains(b.BinId));
            if (target is null)
            {
                withoutBin++;
                continue;
            }

            _ = taken.Add(target.BinId);
            moves.Add(new SlottingMove(itemId, rule?.Id, abcClass, velocity, fromId, from.BinType, target.BinId, wantedType));
        }

        return new SlottingPlan(moves, stocked.Count, withoutBin);
    }

    /// <summary>Classifies the stocked items by their share of the picks.</summary>
    /// <param name="picks">The picks per item.</param>
    /// <param name="itemIds">The stocked items.</param>
    /// <returns>The class of each item, busiest first (ties by identifier).</returns>
    public static IReadOnlyList<(Guid ItemId, string AbcClass)> Classify(IReadOnlyDictionary<Guid, int> picks, IReadOnlyList<Guid> itemIds)
    {
        ArgumentNullException.ThrowIfNull(picks);
        ArgumentNullException.ThrowIfNull(itemIds);
        var total = itemIds.Sum(id => (long)picks.GetValueOrDefault(id));
        var ranked = itemIds
            .OrderByDescending(id => picks.GetValueOrDefault(id))
            .ThenBy(id => id.ToString(), StringComparer.Ordinal)
            .ToList();
        var classes = new List<(Guid, string)>(ranked.Count);
        long before = 0;
        foreach (var itemId in ranked)
        {
            var count = picks.GetValueOrDefault(itemId);
            classes.Add((itemId, count == 0 ? ClassC : ClassOf(before, total)));
            before += count;
        }

        return classes;
    }

    /// <summary>Gets the picks per day, cut to four decimals.</summary>
    /// <param name="picks">The picks.</param>
    /// <param name="periodDays">The days.</param>
    /// <returns>The velocity.</returns>
    public static decimal Velocity(int picks, int periodDays) =>
        Math.Truncate((decimal)picks / periodDays * 10_000m) / 10_000m;

    private static string ClassOf(long picksBefore, long total)
    {
        var share = picksBefore * 100;
        return share < ClassAShare * total ? ClassA : LowerClass(share, total);
    }

    private static string LowerClass(long shareTimes100, long total) => shareTimes100 < ClassBShare * total ? ClassB : ClassC;

    private static string DefaultBinType(string abcClass) => abcClass switch
    {
        ClassA => "picking",
        ClassB => "storage",
        _ => "bulk",
    };

    private static Guid HoldingMost(Dictionary<Guid, decimal> quantities) =>
        quantities.OrderByDescending(b => b.Value).ThenBy(b => b.Key.ToString(), StringComparer.Ordinal).First().Key;

    private static bool Matches(SlottingRule rule, string abcClass, decimal velocity) =>
        (rule.AbcClass is null || string.Equals(rule.AbcClass, abcClass, StringComparison.Ordinal)) && InVelocityRange(rule, velocity);

    private static bool InVelocityRange(SlottingRule rule, decimal velocity) =>
        (rule.MinVelocity is null || velocity >= rule.MinVelocity) && (rule.MaxVelocity is null || velocity < rule.MaxVelocity);

    private static bool IsPlaced(WmsBinPlacement bin, string wantedType, Guid? wantedZone) =>
        string.Equals(bin.BinType, wantedType, StringComparison.Ordinal) && (wantedZone is null || bin.ZoneId == wantedZone);

    private static IEnumerable<WmsBinPlacement> Candidates(IReadOnlyList<WmsBinPlacement> bins, string wantedType, Guid? wantedZone, string abcClass)
    {
        var direction = string.Equals(abcClass, ClassC, StringComparison.Ordinal) ? -1 : 1;
        return bins
            .Where(b => string.Equals(b.BinType, wantedType, StringComparison.Ordinal) && !b.IsLocked && (wantedZone is null || b.ZoneId == wantedZone))
            .Order(Comparer<WmsBinPlacement>.Create((left, right) =>
            {
                var bySequence = direction * (left.PickSequence ?? int.MaxValue).CompareTo(right.PickSequence ?? int.MaxValue);
                return bySequence != 0 ? bySequence : string.CompareOrdinal(left.Code, right.Code);
            }));
    }
}
