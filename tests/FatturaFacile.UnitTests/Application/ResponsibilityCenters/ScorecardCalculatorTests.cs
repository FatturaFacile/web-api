// <copyright file="ScorecardCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ResponsibilityCenters;
using FatturaFacile.Domain.ResponsibilityCenters;

namespace FatturaFacile.UnitTests.Application.ResponsibilityCenters;

public sealed class ScorecardCalculatorTests
{
    [Fact]
    public void Compute_AddsLedgerAndTransfersOfTheScope()
    {
        var costCenter = Guid.NewGuid();
        var center = new ResponsibilityCenter { AnalyticalCostCenterId = costCenter, InvestedCapital = 1000m };
        LedgerAmount[] postings =
        [
            new(costCenter, "revenue", 500m),
            new(costCenter, "direct_material", 100m),
            new(costCenter, "direct_labor", 50m),
            new(costCenter, "opex", 30m),
            new(costCenter, "fixed_overhead", 20m),
            new(Guid.NewGuid(), "revenue", 999m),
            new(null, "revenue", 999m),
        ];
        InternalTransfer[] transfers =
        [
            new() { FromCenterId = center.Id, ToCenterId = Guid.NewGuid(), Amount = 40m },
            new() { FromCenterId = Guid.NewGuid(), ToCenterId = center.Id, Amount = 10m },
        ];

        var card = ScorecardCalculator.Compute("PROFIT", [center], postings, transfers);

        Assert.Equal("500.00", card.ExternalRevenue);
        Assert.Equal("40.00", card.InternalTransfersIn);
        Assert.Equal("150.00", card.DirectCosts);
        Assert.Equal("50.00", card.IndirectCosts);
        Assert.Equal("10.00", card.InternalTransfersOut);
        Assert.Equal("380.00", card.ContributionMargin);
        Assert.Equal("330.00", card.Ebit);
        Assert.Equal("1000.00", card.CapitalEmployed);
        Assert.Equal(33m, card.RocePct);
        Assert.Equal(33m, card.RoiPct);
    }

    [Theory]
    [InlineData("COST", 1000)]
    [InlineData("REVENUE", 1000)]
    [InlineData("INVESTMENT", 0)]
    public void Compute_WithoutReturnOnCapital(string type, int capital)
    {
        var card = ScorecardCalculator.Compute(type, [new ResponsibilityCenter { InvestedCapital = capital }], [], []);

        Assert.Null(card.RocePct);
        Assert.Null(card.RoiPct);
    }
}
