// <copyright file="KpiAmountsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics;

namespace FatturaFacile.UnitTests.Analytics;

public sealed class KpiAmountsTests
{
    [Theory]
    [InlineData("EUR", null, 1.0)]
    [InlineData("CHF", 0.5, 0.5)]
    public void Factor_UsesTheStoredRate(string currency, double? rate, double expected) =>
        Assert.Equal(Math.Round((decimal)expected, 8, MidpointRounding.ToEven), KpiAmounts.Factor(currency, (decimal?)rate, "EUR"));

    [Fact]
    public void Factor_WithoutARate_CannotConvert() => Assert.Null(KpiAmounts.Factor("CHF", 0m, "EUR"));

    [Fact]
    public void Percent_AgainstZero_IsUndefined()
    {
        Assert.Null(KpiAmounts.Percent(10m, 0m));
        Assert.Equal("-50.00", KpiAmounts.Percent(-5m, -10m));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(30, 1)]
    [InlineData(31, 2)]
    [InlineData(61, 3)]
    [InlineData(91, 4)]
    public void Bucket_FollowsTheDaysPastDue(int days, int bucket)
    {
        var today = new DateOnly(2026, 6, 30);

        Assert.Equal(bucket, AgingKpiCalculator.Bucket(today.AddDays(-days), today));
    }
}
