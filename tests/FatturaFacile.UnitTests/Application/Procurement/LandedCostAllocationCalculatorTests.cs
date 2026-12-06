// <copyright file="LandedCostAllocationCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.LandedCosts;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class LandedCostAllocationCalculatorTests
{
    private static readonly Guid Receipt = Guid.NewGuid();

    [Fact]
    public void BasisOf_ByValueUsesTheUnitCostOfTheReceiptLine() => Assert.Equal(60m, LandedCostAllocationCalculator.BasisOf(LandedCostTypes.ByValue, 10m, 6m, 5m, 2m));

    [Fact]
    public void BasisOf_ByValueFallsBackToTheOrderPrice() => Assert.Equal(50m, LandedCostAllocationCalculator.BasisOf(LandedCostTypes.ByValue, 10m, null, 5m, null));

    [Fact]
    public void BasisOf_ByWeightUsesTheUnitWeightOrZero()
    {
        Assert.Equal(25m, LandedCostAllocationCalculator.BasisOf(LandedCostTypes.ByWeight, 10m, 6m, 5m, 2.5m));
        Assert.Equal(0m, LandedCostAllocationCalculator.BasisOf(LandedCostTypes.ByWeight, 10m, 6m, 5m, null));
    }

    [Fact]
    public void BasisOf_ByQuantityUsesTheAcceptedQuantity() => Assert.Equal(10.1235m, LandedCostAllocationCalculator.BasisOf(LandedCostTypes.ByQuantity, 10.12345m, 6m, 5m, 2m));

    [Fact]
    public void Allocate_ReturnsNothingWithoutAPositiveBasis()
    {
        var shares = LandedCostAllocationCalculator.Allocate(100m, [Basis(0m), Basis(-1m)]);

        Assert.Empty(shares);
        Assert.Empty(LandedCostAllocationCalculator.Allocate(100m, []));
    }

    [Fact]
    public void Allocate_SplitsProportionallyAndSkipsTheLinesWithoutBasis()
    {
        var first = Basis(1m);
        var second = Basis(2m);

        var shares = LandedCostAllocationCalculator.Allocate(10m, [first, Basis(0m), second]);

        Assert.Equal([3.33m, 6.67m], shares.Select(s => s.Amount));
        Assert.Equal([first.PurchaseReceiptLineId, second.PurchaseReceiptLineId], shares.Select(s => s.PurchaseReceiptLineId));
        Assert.Equal([1m, 2m], shares.Select(s => s.Basis));
        Assert.Equal(Receipt, shares[0].PurchaseReceiptId);
    }

    [Fact]
    public void Allocate_ThePositiveRoundingRemainderGoesToTheFirstLargestShare()
    {
        var shares = LandedCostAllocationCalculator.Allocate(100m, [Basis(1m), Basis(1m), Basis(1m)]);

        Assert.Equal([33.34m, 33.33m, 33.33m], shares.Select(s => s.Amount));
    }

    [Fact]
    public void Allocate_TheNegativeRoundingRemainderComesOffTheLargestShare()
    {
        var shares = LandedCostAllocationCalculator.Allocate(100m, [Basis(1m), Basis(3m), Basis(3m)]);

        Assert.Equal([14.29m, 42.85m, 42.86m], shares.Select(s => s.Amount));
        Assert.Equal(100m, shares.Sum(s => s.Amount));
    }

    [Fact]
    public void Allocate_ALaterLargerBasisWinsTheRemainder()
    {
        var shares = LandedCostAllocationCalculator.Allocate(100m, [Basis(1m), Basis(1m), Basis(2m)]);

        Assert.Equal([25m, 25m, 50m], shares.Select(s => s.Amount));
    }

    [Fact]
    public void Allocate_RefusesMissingBases() => Assert.Throws<ArgumentNullException>(() => LandedCostAllocationCalculator.Allocate(1m, null!));

    private static LandedCostBasis Basis(decimal value) => new(Receipt, Guid.NewGuid(), value);
}
