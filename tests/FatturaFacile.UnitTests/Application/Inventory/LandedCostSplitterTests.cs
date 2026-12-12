// <copyright file="LandedCostSplitterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.LandedCosts;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class LandedCostSplitterTests
{
    [Fact]
    public void Allocate_SplitsProportionally_AndSumsExactly()
    {
        var shares = LandedCostSplitter.Allocate(100m, [1m, 1m, 1m]);

        Assert.Equal(100m, shares.Sum());
        Assert.Equal([33.34m, 33.33m, 33.33m], shares);
    }

    [Fact]
    public void Allocate_FollowsTheWeights()
    {
        Assert.Equal([75m, 25m], LandedCostSplitter.Allocate(100m, [30m, 10m]));
        Assert.Equal([0.02m, 0.01m], LandedCostSplitter.Allocate(0.03m, [2m, 1m]));
    }

    [Fact]
    public void Allocate_RejectsMissingWeights() => Assert.Throws<ArgumentNullException>(() => LandedCostSplitter.Allocate(1m, null!));
}
