// <copyright file="BomComparison.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.BomDiff;

/// <summary>Compares two flattened structures, keyed by level and item code.</summary>
public static class BomComparison
{
    /// <summary>Compares the structures.</summary>
    /// <param name="before">The older lines.</param>
    /// <param name="after">The newer lines.</param>
    /// <returns>The comparison, without identifiers and labels.</returns>
    public static BomDiffDto Compare(IReadOnlyList<BomDiffLineDto> before, IReadOnlyList<BomDiffLineDto> after)
    {
        ArgumentNullException.ThrowIfNull(before);
        ArgumentNullException.ThrowIfNull(after);
        var older = before.ToDictionary(l => l.Key, StringComparer.Ordinal);
        var newer = after.Select(l => l.Key).ToHashSet(StringComparer.Ordinal);
        List<BomDiffNodeDto> nodes =
        [
            .. after.Select(l => older.TryGetValue(l.Key, out var previous) ? Changed(previous, l) : Added(l)),
            .. before.Where(l => !newer.Contains(l.Key)).Select(Removed),
        ];
        var added = nodes.Where(n => string.Equals(n.Status, "added", StringComparison.Ordinal)).ToList();
        var removed = nodes.Where(n => string.Equals(n.Status, "removed", StringComparison.Ordinal)).ToList();
        var modified = nodes.Where(n => string.Equals(n.Status, "modified", StringComparison.Ordinal)).ToList();
        var totalBefore = before.Sum(l => l.ExtendedCost);
        var totalAfter = after.Sum(l => l.ExtendedCost);
        var delta = totalAfter - totalBefore;
        return new BomDiffDto
        {
            Nodes = nodes,
            Added = added,
            Removed = removed,
            Modified = modified,
            Summary = new BomDiffSummaryDto
            {
                Added = added.Count,
                Removed = removed.Count,
                Modified = modified.Count,
                Unchanged = nodes.Count - added.Count - removed.Count - modified.Count,
            },
            CostRollup = new BomCostComparisonDto
            {
                BeforeTotalCost = Round(totalBefore),
                AfterTotalCost = Round(totalAfter),
                CostDelta = Round(delta),
                CostDeltaPercentage = totalBefore > 0m ? Math.Round(delta / totalBefore * 100m, 2, MidpointRounding.AwayFromZero) : 0m,
            },
        };
    }

    private static decimal Round(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);

    private static BomDiffNodeDto Node(BomDiffLineDto line, string status, string color) => new()
    {
        Key = line.Key,
        Level = line.Level,
        ComponentItemId = line.ComponentItemId,
        ItemCode = line.ItemCode,
        ItemName = line.ItemName,
        Uom = line.Uom,
        Path = line.Path,
        Quantity = line.Quantity,
        UnitCost = line.UnitCost,
        ExtendedCost = line.ExtendedCost,
        Status = status,
        Color = color,
    };

    private static BomDiffNodeDto Added(BomDiffLineDto line) => Node(line, "added", "green") with
    {
        AfterQuantity = line.Quantity,
        AfterUnitCost = line.UnitCost,
        AfterExtendedCost = line.ExtendedCost,
        CostDelta = line.ExtendedCost,
    };

    private static BomDiffNodeDto Removed(BomDiffLineDto line) => Node(line, "removed", "red") with
    {
        BeforeQuantity = line.Quantity,
        BeforeUnitCost = line.UnitCost,
        BeforeExtendedCost = line.ExtendedCost,
        CostDelta = -line.ExtendedCost,
    };

    private static BomDiffNodeDto Changed(BomDiffLineDto previous, BomDiffLineDto line)
    {
        var same = previous.Quantity == line.Quantity && previous.UnitCost == line.UnitCost;
        return Node(line, same ? "unchanged" : "modified", same ? "default" : "yellow") with
        {
            BeforeQuantity = previous.Quantity,
            AfterQuantity = line.Quantity,
            BeforeUnitCost = previous.UnitCost,
            AfterUnitCost = line.UnitCost,
            BeforeExtendedCost = previous.ExtendedCost,
            AfterExtendedCost = line.ExtendedCost,
            CostDelta = Round(line.ExtendedCost - previous.ExtendedCost),
        };
    }
}
