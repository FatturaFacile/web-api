// <copyright file="UsTaxNexusTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class UsTaxNexusTests
{
    private static readonly DateOnly Start = new(2026, 1, 1);

    [Fact]
    public void Constructor_KeepsTheFields()
    {
        var nexus = new UsTaxNexus("tx", "physical", Start);

        Assert.Equal(("TX", "physical", Start), (nexus.State, nexus.NexusType, nexus.EstablishedOn));
        Assert.Null(nexus.EndedOn);
        Assert.Null(nexus.RegistrationNumber);
    }

    [Fact]
    public void Constructor_RejectsAnUnknownType() =>
        Assert.Throws<ArgumentException>(() => new UsTaxNexus("TX", "other", Start));

    [Fact]
    public void Constructor_RejectsABadState() =>
        Assert.Throws<ArgumentException>(() => new UsTaxNexus("T", "physical", Start));

    [Fact]
    public void Revise_ReplacesTheAttributes()
    {
        var nexus = new UsTaxNexus("TX", "physical", Start);

        nexus.Revise("economic", Start.AddDays(5), Start.AddDays(50), " REG-1 ", 100_000m, 200);

        Assert.Equal(("economic", Start.AddDays(5), Start.AddDays(50), "REG-1", 100_000m, 200), (nexus.NexusType, nexus.EstablishedOn, nexus.EndedOn, nexus.RegistrationNumber, nexus.SalesThreshold, nexus.TransactionsThreshold));
    }

    [Fact]
    public void Revise_RejectsAnEndBeforeTheStart()
    {
        var nexus = new UsTaxNexus("TX", "physical", Start);

        Assert.Throws<ArgumentOutOfRangeException>(() => nexus.Revise("physical", Start, Start.AddDays(-1), null, null, null));
    }

    [Fact]
    public void Revise_RejectsANegativeSalesThreshold()
    {
        var nexus = new UsTaxNexus("TX", "physical", Start);

        Assert.Throws<ArgumentOutOfRangeException>(() => nexus.Revise("physical", Start, null, null, -1m, null));
    }

    [Fact]
    public void Revise_RejectsANegativeTransactionsThreshold()
    {
        var nexus = new UsTaxNexus("TX", "physical", Start);

        Assert.Throws<ArgumentOutOfRangeException>(() => nexus.Revise("physical", Start, null, null, 0m, -1));
    }

    [Fact]
    public void IsActiveOn_ChecksThePeriod()
    {
        var nexus = new UsTaxNexus("TX", "physical", Start);

        Assert.False(nexus.IsActiveOn(Start.AddDays(-1)));
        Assert.True(nexus.IsActiveOn(Start));
        Assert.True(nexus.IsActiveOn(new DateOnly(2090, 1, 1)));
        nexus.Revise("physical", Start, Start.AddDays(10), null, null, null);
        Assert.True(nexus.IsActiveOn(Start.AddDays(10)));
        Assert.False(nexus.IsActiveOn(Start.AddDays(11)));
    }

    [Fact]
    public void AssignTenant_KeepsTheTenant()
    {
        var nexus = new UsTaxNexus("TX", "physical", Start);
        var tenant = Guid.NewGuid();

        nexus.AssignTenant(tenant);

        Assert.Equal(tenant, nexus.TenantId);
    }
}
