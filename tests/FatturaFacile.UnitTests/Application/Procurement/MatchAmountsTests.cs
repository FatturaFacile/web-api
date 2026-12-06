// <copyright file="MatchAmountsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.InvoiceMatching;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class MatchAmountsTests
{
    [Theory]
    [InlineData("1.005", 2, "1.01")]
    [InlineData("-1.005", 2, "-1.01")]
    [InlineData("2.00004", 4, "2.0000")]
    public void Round_RoundsHalfAwayFromZero(string value, int scale, string expected) =>
        Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), MatchAmounts.Round(decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture), scale));

    [Fact]
    public void Compare_ComparesAtTheGivenScale()
    {
        Assert.Equal(0, MatchAmounts.Compare(1.001m, 1.004m, 2));
        Assert.True(MatchAmounts.Compare(1.01m, 1.00m, 2) > 0);
        Assert.True(MatchAmounts.Compare(1.00m, 1.01m, 2) < 0);
    }

    [Fact]
    public void Divide_ReturnsZeroForAZeroDivisor()
    {
        Assert.Equal(0m, MatchAmounts.Divide(5m, 0m, 2));
        Assert.Equal(2.5m, MatchAmounts.Divide(5m, 2m, 2));
    }

    [Fact]
    public void Percent_IsClampedToTheColumnRange()
    {
        Assert.Equal(50m, MatchAmounts.Percent(5m, 10m));
        Assert.Equal(MatchAmounts.MaxPercent, MatchAmounts.Percent(100_000m, 1m));
        Assert.Equal(-MatchAmounts.MaxPercent, MatchAmounts.Percent(-100_000m, 1m));
        Assert.Equal(0m, MatchAmounts.Percent(5m, 0m));
    }
}
