// <copyright file="OptimizationCalculatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.InventoryOptimization;
using FatturaFacile.Domain.InventoryOptimization;

namespace FatturaFacile.UnitTests.InventoryOptimization;

/// <summary>
/// Tests of the pure calculations of the multi-echelon inventory optimization.
/// </summary>
public sealed class OptimizationCalculatorsTests
{
    /// <summary>The z score of the usual service levels matches the normal table.</summary>
    /// <param name="level">The service level.</param>
    /// <param name="expected">The z score.</param>
    [Theory]
    [InlineData(50d, 0d)]
    [InlineData(95d, 1.644854d)]
    [InlineData(99d, 2.326348d)]
    [InlineData(1d, -2.326348d)]
    public void ZScore_MatchesNormalTable(double level, double expected) =>
        Assert.Equal(expected, InverseNormal.ZScoreForServiceLevel(level), 4);

    /// <summary>The quantile is defined only between zero and one.</summary>
    [Fact]
    public void Quantile_OutOfRange_Throws() =>
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => InverseNormal.Quantile(1));

    /// <summary>Croston divides the smoothed size by the smoothed interval.</summary>
    [Fact]
    public void Croston_RegularIntermittentDemand_ReturnsSizeOverInterval()
    {
        Assert.Equal(2d, CrostonForecaster.Rate([0, 0, 0, 8, 0, 0, 0, 8], 0.1), 6);
        Assert.Equal(0d, CrostonForecaster.Rate([0, 0], 0.1));
    }

    /// <summary>The periods without demand count in the mean and in the zero ratio.</summary>
    [Fact]
    public void Profile_CountsEmptyPeriods()
    {
        var profile = DemandStatistics.Profile([10, 10], 4);

        Assert.Equal(5d, profile.Mean, 6);
        Assert.Equal(0.5d, profile.ZeroRatio, 6);
        Assert.Equal(2, profile.NonZeroPeriods);
        Assert.Equal("Z", AbcXyzClassifier.ClassifyXyz(profile, 0.5, 1, 0.5));
        Assert.Equal("Y", AbcXyzClassifier.ClassifyXyz(profile, 0.5, 2, 0.9));
    }

    /// <summary>The largest contributor is an A item and an item without value is a C item.</summary>
    [Fact]
    public void ClassifyAbc_RanksByCumulativeShare()
    {
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        var third = Guid.NewGuid();
        var fourth = Guid.NewGuid();
        var metrics = new Dictionary<Guid, double> { [first] = 90, [second] = 6, [third] = 4, [fourth] = 0 };

        var ranks = AbcXyzClassifier.ClassifyAbc(metrics, 80, 15);

        Assert.Equal("A", ranks[first].AbcClass);
        Assert.Equal("C", ranks[fourth].AbcClass);
        Assert.Equal("C", ranks[third].AbcClass);
    }

    /// <summary>The order quantity respects the minimum quantity and the packaging.</summary>
    [Fact]
    public void EconomicOrderQuantity_RoundsUpToPacks()
    {
        Assert.Equal(100d, SafetyStockFormulas.EconomicOrderQuantity(1000, 10, 2, 0, 0));
        Assert.Equal(120d, SafetyStockFormulas.EconomicOrderQuantity(1000, 10, 2, 0, 60));
        Assert.Equal(500d, SafetyStockFormulas.EconomicOrderQuantity(1000, 10, 2, 500, 0));
        Assert.Equal(0d, SafetyStockFormulas.EconomicOrderQuantity(0, 10, 2, 0, 0));
        Assert.Equal(25d, SafetyStockFormulas.ReorderPoint(2, 10, 5));
    }

    /// <summary>The excess of another warehouse covers a shortage before a purchase is suggested.</summary>
    [Fact]
    public void Balance_UsesExcessStockOfAnotherWarehouse()
    {
        var item = Guid.NewGuid();
        var hub = Guid.NewGuid();
        var branch = Guid.NewGuid();
        var positions = new[]
        {
            new EchelonPosition(item, hub, IsHub: true, 1000, 10, 5, 20, 1, 30, 50, 100, 20),
            new EchelonPosition(item, branch, IsHub: false, 0, 40, 10, 30, 1, 30, 50, 100, 20),
        };

        var need = EchelonBalancer.Balance(positions, 30)[(item, branch)];

        Assert.Equal(50d, need.NeededQuantity);
        Assert.Equal(50d, need.TransferredQuantity);
        Assert.Equal(0d, need.PurchaseQuantity);
        Assert.Equal(hub, Assert.Single(need.Transfers).SourceWarehouseId);
    }

    /// <summary>The price break of the item wins over the general one of the consortium.</summary>
    [Fact]
    public void Resolve_PrefersTheBreakOfTheItem()
    {
        var breaks = new[]
        {
            new ConsortiumPriceBreak { MinQuantity = 10, UnitPrice = 9 },
            new ConsortiumPriceBreak { ItemSku = "A", MinQuantity = 5, UnitPrice = 8 },
        };

        Assert.Equal(8m, ConsortiumPricing.Resolve("A", 20, breaks)!.UnitPrice);
        Assert.Equal(9m, ConsortiumPricing.Resolve("B", 20, breaks)!.UnitPrice);
        Assert.Null(ConsortiumPricing.Resolve("B", 1, breaks));
    }

    /// <summary>Stock idle for 90 days or more is slow moving.</summary>
    [Fact]
    public void Summarize_BucketsTheSlowStock()
    {
        var slob = SlowStock.Summarize([(100m, 10, false), (60m, 100, true), (40m, 400, false)]);

        Assert.Equal(100m, slob.TotalValue);
        Assert.Equal(50m, slob.SharePct);
        Assert.Equal(60m, slob.DeadStockZValue);
        int[] counts = [1, 0, 1];
        Assert.Equal(counts, slob.Buckets.Select(b => b.ItemCount));
    }

    /// <summary>Service levels are accepted only for known quadrants and a sensible percentage.</summary>
    [Fact]
    public void ServiceLevels_AreValidatedPerQuadrant()
    {
        Assert.True(ServiceLevelRules.Valid(null));
        Assert.True(ServiceLevelRules.Valid(new Dictionary<string, double> { ["AX"] = 99 }));
        Assert.False(ServiceLevelRules.Valid(new Dictionary<string, double> { ["AW"] = 99 }));
        Assert.False(ServiceLevelRules.Valid(new Dictionary<string, double> { ["AX"] = 100 }));
    }
}
