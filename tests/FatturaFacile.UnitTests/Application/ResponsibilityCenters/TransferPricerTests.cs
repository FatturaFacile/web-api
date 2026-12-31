// <copyright file="TransferPricerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ResponsibilityCenters;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application.ResponsibilityCenters;

public sealed class TransferPricerTests
{
    [Theory]
    [InlineData("STANDARD_COST", "33.33", "33.33")]
    [InlineData("COST_PLUS", "33.33", "36.66")]
    [InlineData("TRANSFER_PRICE", "33.33", "45.00")]
    public void Price_AppliesTheRule(string rule, string standard, string amount)
    {
        var (standardCost, charged) = TransferPricer.Price(rule, 3m, 11.11m, 10m, 15m);

        Assert.Equal(decimal.Parse(standard, System.Globalization.CultureInfo.InvariantCulture), standardCost);
        Assert.Equal(decimal.Parse(amount, System.Globalization.CultureInfo.InvariantCulture), charged);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    public void Price_WithoutTransferPrice_IsRefused(int? price)
    {
        var error = Assert.Throws<BusinessRuleViolationException>(() => TransferPricer.Price("TRANSFER_PRICE", 1m, 1m, 0m, price));

        Assert.Equal("transfer_price_required", error.Code);
    }
}
