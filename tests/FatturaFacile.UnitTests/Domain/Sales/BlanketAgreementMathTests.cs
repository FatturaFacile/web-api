// <copyright file="BlanketAgreementMathTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class BlanketAgreementMathTests
{
    [Fact]
    public void Truncate_CutsAtFourDecimalsTowardZero()
    {
        Assert.Equal(1.2345m, BlanketAgreementMath.Truncate(1.23459999m));
        Assert.Equal(-1.2345m, BlanketAgreementMath.Truncate(-1.23459999m));
        Assert.Equal(5m, BlanketAgreementMath.Truncate(5m));
    }

    [Fact]
    public void NetUnitPrice_AppliesTheDiscountAndTruncates()
    {
        Assert.Equal(90m, BlanketAgreementMath.NetUnitPrice(100m, 10m));
        Assert.Equal(100m, BlanketAgreementMath.NetUnitPrice(100m, 0m));
        Assert.Equal(0m, BlanketAgreementMath.NetUnitPrice(100m, 100m));
        Assert.Equal(66.66m, BlanketAgreementMath.NetUnitPrice(99.99m, 33.3333m));
    }

    [Theory]
    [InlineData("0", "1.0")]
    [InlineData("10", "1.1")]
    [InlineData("12.5", "1.125")]
    [InlineData("100", "2.0")]
    public void ToleranceFactor_AddsThePercentageToOne(string percent, string expected) =>
        Assert.Equal(
            decimal.Parse(expected, CultureInfo.InvariantCulture),
            BlanketAgreementMath.ToleranceFactor(decimal.Parse(percent, CultureInfo.InvariantCulture)));

    [Fact]
    public void Percentage_IsTheTruncatedRatioOfTheTotal()
    {
        Assert.Equal(25m, BlanketAgreementMath.Percentage(25m, 100m));
        Assert.Equal(33.33m, BlanketAgreementMath.Percentage(1m, 3m));
        Assert.Equal(66.66m, BlanketAgreementMath.Percentage(2m, 3m));
        Assert.Equal(200m, BlanketAgreementMath.Percentage(200m, 100m));
        Assert.Equal(0m, BlanketAgreementMath.Percentage(0m, 100m));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Percentage_WithoutAPositiveTotal_IsZero(int total) =>
        Assert.Equal(0m, BlanketAgreementMath.Percentage(5m, total));

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, 0)]
    [InlineData(5, 5)]
    public void FloorZero_RaisesNegativeValuesToZero(int value, int expected) =>
        Assert.Equal(expected, BlanketAgreementMath.FloorZero(value));
}
