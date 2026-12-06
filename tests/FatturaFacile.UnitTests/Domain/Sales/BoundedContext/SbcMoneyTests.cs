// <copyright file="SbcMoneyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.UnitTests.Domain.Sales.BoundedContext;

public sealed class SbcMoneyTests
{
    [Fact]
    public void Rounding_FollowsTheAwayFromZeroRule()
    {
        Assert.Equal(1.01m, SbcMoney.ToCents(1.005m));
        Assert.Equal(-1.01m, SbcMoney.ToCents(-1.005m));
        Assert.Equal(2.5m, SbcMoney.Round(2.45m, 1));
        Assert.Equal(1.2346m, SbcMoney.Normalize(1.23455m));
    }

    [Fact]
    public void Percentage_AndWeighted_ClampTheProbability()
    {
        Assert.Equal(20m, SbcMoney.Percentage(200m, 10m));
        Assert.Equal(40m, SbcMoney.Weighted(100m, 40m));
        Assert.Equal(100m, SbcMoney.Weighted(100m, 250m));
        Assert.Equal(0m, SbcMoney.Weighted(100m, -5m));
    }

    [Fact]
    public void CascadingDiscounts_ApplyOneAfterTheOther_AndClampEachDiscount()
    {
        Assert.Equal(855m, SbcMoney.ApplyCascadingDiscounts(1000m, [10m, 5m]));
        Assert.Equal(1000m, SbcMoney.ApplyCascadingDiscounts(1000m, []));
        Assert.Equal(0m, SbcMoney.ApplyCascadingDiscounts(1000m, [150m]));
        Assert.Equal(1000m, SbcMoney.ApplyCascadingDiscounts(1000m, [-20m]));
        Assert.Throws<ArgumentNullException>(() => SbcMoney.ApplyCascadingDiscounts(1m, null!));
    }

    [Fact]
    public void ProRata_AllocatesTheActiveDays()
    {
        Assert.Equal(100m, SbcMoney.AllocateProRata(300m, 10, 30));
        Assert.Equal(300m, SbcMoney.AllocateProRata(300m, 99, 30));
        Assert.Equal(0m, SbcMoney.AllocateProRata(300m, -4, 30));
        Assert.Throws<ArgumentOutOfRangeException>(() => SbcMoney.AllocateProRata(300m, 1, 0));
    }

    [Fact]
    public void Margin_IsZeroWithoutRevenue()
    {
        Assert.Equal(40m, SbcMoney.MarginPercentage(100m, 60m));
        Assert.Equal(0m, SbcMoney.MarginPercentage(0m, 60m));
    }
}
