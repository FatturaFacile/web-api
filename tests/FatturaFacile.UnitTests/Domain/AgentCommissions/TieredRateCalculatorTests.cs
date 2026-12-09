// <copyright file="TieredRateCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;

namespace FatturaFacile.UnitTests.Domain.AgentCommissions;

public sealed class TieredRateCalculatorTests
{
    private static readonly CommissionTierBand[] Table =
    [
        new(0m, 1000m, 3m),
        new(1000m, 5000m, 5m),
        new(5000m, null, 8m),
    ];

    [Fact]
    public void Calculate_WithoutBaseOrTiers_IsZero()
    {
        Assert.Equal(new TieredCommission(0m, null), TieredRateCalculator.Calculate(0m, 0m, Table));
        Assert.Equal(new TieredCommission(0m, null), TieredRateCalculator.Calculate(100m, 0m, []));
        Assert.Throws<ArgumentNullException>(() => TieredRateCalculator.Calculate(1m, 0m, null!));
    }

    [Fact]
    public void Calculate_InsideTheFirstTier_UsesItsRate()
    {
        var result = TieredRateCalculator.Calculate(500m, 0m, Table);

        Assert.Equal(15m, result.Commission);
        Assert.Equal(3m, result.EffectiveRate);
    }

    [Fact]
    public void Calculate_AcrossAThreshold_SplitsTheBase()
    {
        var result = TieredRateCalculator.Calculate(1000m, 500m, Table);

        Assert.Equal(40m, result.Commission);
        Assert.Equal(4m, result.EffectiveRate);
    }

    [Fact]
    public void Calculate_AcrossEveryTier_AddsTheBands()
    {
        var result = TieredRateCalculator.Calculate(7000m, 0m, Table);

        Assert.Equal(30m + 200m + 160m, result.Commission);
        Assert.Equal(5.5714m, result.EffectiveRate);
    }

    [Fact]
    public void Calculate_BeyondTheLastBand_UsesTheOpenTier()
    {
        var result = TieredRateCalculator.Calculate(100m, 9000m, Table);

        Assert.Equal(8m, result.Commission);
    }

    [Fact]
    public void Calculate_IgnoresANegativeTurnoverBefore_AndAZeroWidthBand()
    {
        var result = TieredRateCalculator.Calculate(100m, -50m, [new CommissionTierBand(0m, 0m, 10m), new CommissionTierBand(0m, null, 2m)]);

        Assert.Equal(2m, result.Commission);
    }

    [Fact]
    public void Calculate_WithANegativeBase_EarnsNothing()
    {
        var result = TieredRateCalculator.Calculate(-100m, 0m, Table);

        Assert.Equal(0m, result.Commission);
        Assert.Null(result.EffectiveRate);
    }

    [Fact]
    public void Calculate_RoundsToCents()
    {
        var result = TieredRateCalculator.Calculate(33.33m, 0m, [new CommissionTierBand(0m, null, 3m)]);

        Assert.Equal(1m, result.Commission);
    }

    [Fact]
    public void IsContiguous_AcceptsATableFromZeroWithoutGaps()
    {
        Assert.True(TieredRateCalculator.IsContiguous(Table));
        Assert.True(TieredRateCalculator.IsContiguous([new CommissionTierBand(0m, null, 1m)]));
        Assert.True(TieredRateCalculator.IsContiguous([new CommissionTierBand(0m, 10m, 1m)]));
    }

    [Fact]
    public void IsContiguous_RefusesEveryBrokenTable()
    {
        Assert.False(TieredRateCalculator.IsContiguous([]));
        Assert.False(TieredRateCalculator.IsContiguous([new CommissionTierBand(5m, null, 1m)]));
        Assert.False(TieredRateCalculator.IsContiguous([new CommissionTierBand(0m, null, 1m), new CommissionTierBand(10m, null, 2m)]));
        Assert.False(TieredRateCalculator.IsContiguous([new CommissionTierBand(0m, 10m, 1m), new CommissionTierBand(10m, 10m, 2m)]));
        Assert.False(TieredRateCalculator.IsContiguous([new CommissionTierBand(0m, 0m, 1m)]));
        Assert.False(TieredRateCalculator.IsContiguous([new CommissionTierBand(0m, 10m, 1m), new CommissionTierBand(20m, null, 2m)]));
        Assert.Throws<ArgumentNullException>(() => TieredRateCalculator.IsContiguous(null!));
    }
}
