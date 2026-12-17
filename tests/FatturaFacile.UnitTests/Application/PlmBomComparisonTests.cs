// <copyright file="PlmBomComparisonTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Plm.BomDiff;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The redline comparison of two structures.</summary>
public sealed class PlmBomComparisonTests
{
    [Fact]
    public void Compare_ClassifiesEveryLine_AndRollsTheCostUp()
    {
        var result = BomComparison.Compare(
            [Line("A", 1m, 2m), Line("B", 1m, 3m), Line("C", 2m, 1m)],
            [Line("A", 1m, 2m), Line("B", 4m, 3m), Line("D", 1m, 10m)]);

        Assert.Equal((1, 1, 1, 1), (result.Summary.Added, result.Summary.Removed, result.Summary.Modified, result.Summary.Unchanged));
        Assert.Equal(["unchanged", "modified", "added", "removed"], result.Nodes.Select(n => n.Status));
        Assert.Equal(["default", "yellow", "green", "red"], result.Nodes.Select(n => n.Color));
        Assert.Equal(9m, result.Modified[0].CostDelta);
        Assert.Equal(-2m, result.Removed[0].CostDelta);
        Assert.Equal((7m, 24m, 17m), (result.CostRollup.BeforeTotalCost, result.CostRollup.AfterTotalCost, result.CostRollup.CostDelta));
        Assert.Equal(242.86m, result.CostRollup.CostDeltaPercentage);
    }

    [Fact]
    public void Compare_WithoutOlderCost_GivesNoPercentage_AndSeesACostChange()
    {
        var empty = BomComparison.Compare([], [Line("A", 1m, 2m)]);
        var repriced = BomComparison.Compare([Line("A", 1m, 2m)], [Line("A", 1m, 3m)]);

        Assert.Equal(0m, empty.CostRollup.CostDeltaPercentage);
        Assert.Equal("modified", repriced.Nodes[0].Status);
    }

    private static BomDiffLineDto Line(string code, decimal quantity, decimal cost) => new()
    {
        Key = "1:" + code,
        Level = 1,
        ItemCode = code,
        Quantity = quantity,
        UnitCost = cost,
        ExtendedCost = quantity * cost,
    };
}
