// <copyright file="AbcParetoClassifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Shared;

namespace FatturaFacile.Application.Inventory.Abc;

/// <summary>
/// The Pareto ranking of the ABC classification (the legacy "AbcParetoClassifier"): items are ranked by consumption value, items
/// with the same value share the cumulative share of their group (so ties are never split between classes), and the items
/// that consume nothing are class C. The first consuming group is always class A.
/// </summary>
public static class AbcParetoClassifier
{
    /// <summary>
    /// The class of the items that carry most of the consumption.
    /// </summary>
    public const string ClassA = "A";

    /// <summary>
    /// The middle class.
    /// </summary>
    public const string ClassB = "B";

    /// <summary>
    /// The class of the items that carry little or no consumption.
    /// </summary>
    public const string ClassC = "C";

    /// <summary>
    /// Ranks and classifies items.
    /// </summary>
    /// <param name="entries">The items with their consumption value.</param>
    /// <param name="aShare">The cumulative share, in percent, that class A covers.</param>
    /// <param name="bShare">The cumulative share, in percent, that classes A and B cover.</param>
    /// <returns>The items by rank.</returns>
    public static IReadOnlyList<AbcRanked> Classify(IReadOnlyCollection<AbcEntry> entries, decimal aShare, decimal bShare)
    {
        ArgumentNullException.ThrowIfNull(entries);
        var sorted = entries
            .Select(e => new AbcEntry(e.Id, InventoryMath.Amount(e.Value)))
            .OrderByDescending(e => e.Value)
            .ThenBy(e => e.Id.ToString("D", CultureInfo.InvariantCulture), StringComparer.Ordinal)
            .ToList();
        var total = sorted.Sum(e => e.Value);
        var rows = new List<AbcRanked>(sorted.Count);
        var running = 0m;
        var hasA = false;
        var index = 0;
        while (index < sorted.Count)
        {
            var end = index;
            while (end + 1 < sorted.Count && sorted[end + 1].Value == sorted[index].Value)
            {
                end++;
            }

            var groupValue = sorted[index].Value;
            var groupSize = end - index + 1;
            running = InventoryMath.Amount(running + InventoryMath.Amount(groupValue * groupSize));
            var share = total > 0m ? InventoryMath.Amount(running * 100m / total) : 100m;
            var abcClass = ClassOf(groupValue, share, aShare, bShare, hasA);
            hasA = hasA || string.Equals(abcClass, ClassA, StringComparison.Ordinal);
            for (var position = index; position <= end; position++)
            {
                rows.Add(new AbcRanked(sorted[position].Id, sorted[position].Value, position + 1, share, abcClass));
            }

            index = end + 1;
        }

        return rows;
    }

    private static string ClassOf(decimal groupValue, decimal share, decimal aShare, decimal bShare, bool hasA)
    {
        var inA = share <= aShare || !hasA;
        var inB = share <= bShare;
        return groupValue switch
        {
            <= 0m => ClassC,
            _ when inA => ClassA,
            _ when inB => ClassB,
            _ => ClassC,
        };
    }
}
