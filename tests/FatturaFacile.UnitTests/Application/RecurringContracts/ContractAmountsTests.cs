// <copyright file="ContractAmountsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.RecurringContracts;

namespace FatturaFacile.UnitTests.Application.RecurringContracts;

/// <summary>
/// The truncating amount arithmetic that matches the PHP "bcmath" figures of the legacy API.
/// </summary>
public sealed class ContractAmountsTests
{
    [Theory]
    [InlineData("1.23456", 4, "1.2345")]
    [InlineData("0.333333333", 6, "0.333333")]
    [InlineData("2.9", 0, "2")]
    public void Truncate_CutsTheDecimalsWithoutRounding(string value, int scale, string expected) =>
        Assert.Equal(
            decimal.Parse(expected, CultureInfo.InvariantCulture),
            ContractAmounts.Truncate(decimal.Parse(value, CultureInfo.InvariantCulture), scale));

    [Fact]
    public void LineSubtotal_WithoutDiscount_IsQuantityTimesPrice()
    {
        var line = Line(3m, 10.5m, 0m, 0m);

        Assert.Equal(31.5m, ContractAmounts.LineSubtotal(line));
    }

    [Fact]
    public void LineSubtotal_WithDiscount_AppliesTheTruncatedFactor()
    {
        var line = Line(2m, 100m, 12.5m, 0m);

        Assert.Equal(175m, ContractAmounts.LineSubtotal(line));
    }

    [Fact]
    public void LineTax_AndTotal_FollowTheVatRate()
    {
        var line = Line(1m, 200m, 0m, 7.7m);

        Assert.Equal(15.4m, ContractAmounts.LineTax(line));
        Assert.Equal(215.4m, ContractAmounts.LineTotal(line));
    }

    [Fact]
    public void SubtotalAndTotal_SumTheLines()
    {
        var lines = new[] { Line(1m, 100m, 0m, 10m), Line(2m, 50m, 0m, 0m) };

        Assert.Equal(200m, ContractAmounts.Subtotal(lines));
        Assert.Equal(210m, ContractAmounts.Total(lines));
        Assert.Equal(0m, ContractAmounts.Subtotal([]));
    }

    [Theory]
    [InlineData("monthly", null, "1.0")]
    [InlineData("quarterly", null, "0.333333")]
    [InlineData("semi_annual", null, "0.166666")]
    [InlineData("annual", null, "0.083333")]
    [InlineData("custom_days", 15, "2.0")]
    [InlineData("custom_days", null, "1.0")]
    [InlineData("custom_days", 0, "30.0")]
    [InlineData("unknown", null, "1.0")]
    public void MonthlyFactor_ConvertsTheCycleToAMonth(string frequency, int? days, string expected) =>
        Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), ContractAmounts.MonthlyFactor(frequency, days));

    [Fact]
    public void Format_WritesFixedDecimalsWithAPoint()
    {
        Assert.Equal("12.5000", ContractAmounts.Format4(12.5m));
        Assert.Equal("7.70", ContractAmounts.Format2(7.7m));
    }

    [Fact]
    public void NullArguments_AreRefused()
    {
        Assert.Throws<ArgumentNullException>(() => ContractAmounts.LineSubtotal(null!));
        Assert.Throws<ArgumentNullException>(() => ContractAmounts.LineTax(null!));
        Assert.Throws<ArgumentNullException>(() => ContractAmounts.Subtotal(null!));
        Assert.Throws<ArgumentNullException>(() => ContractAmounts.Total(null!));
    }

    private static RecurringContractLine Line(decimal quantity, decimal price, decimal discount, decimal tax)
    {
        var line = new RecurringContractLine(Guid.NewGuid(), "Service", quantity, price);
        line.Configure(productId: null, sortOrder: 0, discount, vatRateId: null, tax, ProrationModes.None);
        return line;
    }
}
