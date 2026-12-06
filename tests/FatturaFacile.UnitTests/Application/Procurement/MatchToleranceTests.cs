// <copyright file="MatchToleranceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.InvoiceMatching;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class MatchToleranceTests
{
    [Fact]
    public void AllowedAmount_IsTheLargerOfThePercentageAndTheAmount()
    {
        var tolerance = new MatchTolerance(5m, 10m, 0m, 0m);

        Assert.Equal(10m, tolerance.AllowedAmount(100m));
        Assert.Equal(50m, tolerance.AllowedAmount(1000m));
        Assert.Equal(50m, tolerance.AllowedAmount(-1000m));
    }

    [Fact]
    public void AllowedQuantity_IsTheLargerOfThePercentageAndTheAmount()
    {
        var tolerance = new MatchTolerance(0m, 0m, 10m, 0.5m);

        Assert.Equal(0.5m, tolerance.AllowedQuantity(1m));
        Assert.Equal(2m, tolerance.AllowedQuantity(20m));
    }

    [Fact]
    public void Key_IdentifiesTheSourceAndTheRule()
    {
        var rule = Guid.NewGuid();

        Assert.Equal("settings:settings", new MatchTolerance(0m, 0m, 0m, 0m).Key);
        Assert.Equal("supplier:" + rule, new MatchTolerance(0m, 0m, 0m, 0m, rule, "supplier").Key);
    }

    [Fact]
    public void ToSnapshot_ListsTheLimitsAsText()
    {
        var snapshot = new MatchTolerance(5m, 10m, 1m, 0.5m).ToSnapshot();

        Assert.Equal("settings", snapshot["source"]);
        Assert.Null(snapshot["rule_id"]);
        Assert.Equal("5.00", snapshot["price_tolerance_percent"]);
        Assert.Equal("0.5000", snapshot["quantity_tolerance_amount"]);
    }
}
