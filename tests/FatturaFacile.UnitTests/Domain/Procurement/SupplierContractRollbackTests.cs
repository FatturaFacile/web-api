// <copyright file="SupplierContractRollbackTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class SupplierContractRollbackTests
{
    [Fact]
    public void Unconsume_GivesBackTheConsumedAmount()
    {
        var contract = NewContract();
        contract.Consume(100m);

        contract.Unconsume(40m);

        Assert.Equal(60m, contract.ConsumedAmount);
    }

    [Fact]
    public void Unconsume_NeverGoesBelowZero()
    {
        var contract = NewContract();
        contract.Consume(10m);

        contract.Unconsume(25m);

        Assert.Equal(0m, contract.ConsumedAmount);
    }

    [Fact]
    public void Unconsume_RoundsToTwoDecimalsAwayFromZero()
    {
        var contract = NewContract();
        contract.Consume(10m);

        contract.Unconsume(0.006m);

        Assert.Equal(9.99m, contract.ConsumedAmount);
    }

    [Fact]
    public void Unconsume_ZeroChangesNothing()
    {
        var contract = NewContract();
        contract.Consume(10m);

        contract.Unconsume(0m);

        Assert.Equal(10m, contract.ConsumedAmount);
    }

    [Fact]
    public void Unconsume_RejectsANegativeAmount()
    {
        var contract = NewContract();
        contract.Consume(10m);

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => contract.Unconsume(-1m));

        Assert.Equal(10m, contract.ConsumedAmount);
    }

    [Fact]
    public void Unrelease_GivesBackTheReleasedQuantity()
    {
        var line = NewLine();
        line.Release(10m);

        line.Unrelease(4m);

        Assert.Equal(6m, line.ReleasedQuantity);
    }

    [Fact]
    public void Unrelease_NeverGoesBelowZero()
    {
        var line = NewLine();
        line.Release(2m);

        line.Unrelease(5m);

        Assert.Equal(0m, line.ReleasedQuantity);
    }

    [Fact]
    public void Unrelease_RoundsToFourDecimalsAwayFromZero()
    {
        var line = NewLine();
        line.Release(10m);

        line.Unrelease(0.00006m);

        Assert.Equal(9.9999m, line.ReleasedQuantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Unrelease_RejectsAQuantityThatIsNotPositive(int quantity)
    {
        var line = NewLine();
        line.Release(3m);

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => line.Unrelease(quantity));

        Assert.Equal(3m, line.ReleasedQuantity);
    }

    private static SupplierContract NewContract() =>
        new(Guid.NewGuid(), "C-1", "Framework", SupplierContractTypes.Framework, TestDays.Of("2026-01-01"), TestDays.Of("2026-12-31"));

    private static SupplierContractLine NewLine() => new(Guid.NewGuid(), "Bolts", 10m, TestDays.Of("2026-01-01"));
}
