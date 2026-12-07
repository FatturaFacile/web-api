// <copyright file="PresentationScaleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class PresentationScaleTests
{
    [Fact]
    public void None_LeavesTheAmountsInTheAccountingCurrency()
    {
        var scale = PresentationScale.None("EUR");

        Assert.Equal(("EUR", "EUR", 1m, false), (scale.Accounting, scale.Currency, scale.Rate, scale.Converted));
        Assert.Equal(10m, scale.Apply(10m));
        Assert.Equal("10.5000", scale.Text(10.5m));
        Assert.Null(scale.RateText);
    }

    [Fact]
    public void Converted_DividesTheAmountByTheRate()
    {
        var scale = new PresentationScale("EUR", "USD", 2m, Converted: true);

        Assert.Equal(5m, scale.Apply(10m));
        Assert.Equal("5.0000", scale.Text(10m));
        Assert.Equal("2.000000", scale.RateText);
    }

    [Fact]
    public void CurrencyLength_IsThree() => Assert.Equal(3, PresentationScale.CurrencyLength);
}
