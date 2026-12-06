// <copyright file="BidCostCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs.Scoring;

namespace FatturaFacile.UnitTests.Domain.Buying.Rfqs;

public sealed class BidCostCalculatorTests
{
    [Fact]
    public void Calculate_AddsTheLandedChargesTheDutyAndTheFinancingCost()
    {
        var bid = new BidHeaderInput
        {
            BidId = Guid.NewGuid(),
            SupplierId = Guid.NewGuid(),
            ShippingCost = 10m,
            InsuranceCost = 5m,
            CustomsDutyPercent = 10m,
            OtherLandedCharges = 2m,
            PaymentTermsDays = 30,
            ReferencePaymentTermsDays = 60,
            CostOfCapitalAnnualPercent = 10m,
        };

        var result = BidCostCalculator.Calculate(bid, 100m);

        Assert.Equal(100m, result.NetAmount);
        Assert.Equal(11.5m, result.CustomsDuty);
        Assert.Equal(128.5m, result.LandedCost);
        Assert.Equal(1.0562m, result.FinancingCost);
        Assert.Equal(129.5562m, result.TotalCostOfOwnership);
    }

    [Fact]
    public void Calculate_HasNoExtrasWhenNothingIsDeclared()
    {
        var bid = new BidHeaderInput { BidId = Guid.NewGuid(), SupplierId = Guid.NewGuid() };

        var result = BidCostCalculator.Calculate(bid, 50m);

        Assert.Equal(50m, result.LandedCost);
        Assert.Equal(0m, result.FinancingCost);
        Assert.Equal(50m, result.TotalCostOfOwnership);
    }

    [Fact]
    public void Calculate_RewardsLongerPaymentTermsWithANegativeFinancingCost()
    {
        var bid = new BidHeaderInput
        {
            BidId = Guid.NewGuid(),
            SupplierId = Guid.NewGuid(),
            PaymentTermsDays = 90,
            ReferencePaymentTermsDays = 30,
            CostOfCapitalAnnualPercent = 12m,
        };

        var result = BidCostCalculator.Calculate(bid, 1000m);

        Assert.True(result.FinancingCost < 0m);
    }

    [Fact]
    public void Calculate_RejectsAMissingBid() =>
        Assert.Throws<ArgumentNullException>(() => BidCostCalculator.Calculate(null!, 1m));
}
