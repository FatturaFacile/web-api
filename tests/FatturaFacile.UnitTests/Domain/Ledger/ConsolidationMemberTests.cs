// <copyright file="ConsolidationMemberTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class ConsolidationMemberTests
{
    [Fact]
    public void New_StartsWithTheDefaults()
    {
        var group = Guid.NewGuid();
        var tenant = Guid.NewGuid();

        var member = new ConsolidationMember(group, tenant, 60m, "proportional");

        Assert.Equal((group, tenant, 60m, "proportional"), (member.GroupId, member.MemberTenantId, member.OwnershipPercentage, member.ConsolidationMethod));
        Assert.False(member.IsParent);
        Assert.Null(member.HolderTenantId);
        Assert.Null(member.TaxRate);
        Assert.Equal(0, member.FiscalYearOffsetMonths);
        Assert.Equal("own_year", member.ConsolidationBasis);
        Assert.Null(member.TenantId);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100.5)]
    public void New_RejectsAnOwnershipOutOfRange(double ownership) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ConsolidationMember(Guid.NewGuid(), Guid.NewGuid(), Math.Round((decimal)ownership, 8, MidpointRounding.ToEven), "full"));

    [Fact]
    public void New_RejectsAnUnknownMethod() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ConsolidationMember(Guid.NewGuid(), Guid.NewGuid(), 100m, "other"));

    [Fact]
    public void AssignTenantAndMarkParent_SetTheValues()
    {
        var member = new ConsolidationMember(Guid.NewGuid(), Guid.NewGuid(), 100m, "full");
        var tenant = Guid.NewGuid();

        member.AssignTenant(tenant);
        member.MarkParent(parent: true);

        Assert.Equal(tenant, member.TenantId);
        Assert.True(member.IsParent);
    }

    [Fact]
    public void Reconfigure_ReplacesTheTerms()
    {
        var member = new ConsolidationMember(Guid.NewGuid(), Guid.NewGuid(), 100m, "full");
        var holder = Guid.NewGuid();

        member.Reconfigure(40m, "equity", holder, -3, "interim_twelve_months", 24m);

        Assert.Equal((40m, "equity", holder, -3, "interim_twelve_months", 24m), (member.OwnershipPercentage, member.ConsolidationMethod, member.HolderTenantId, member.FiscalYearOffsetMonths, member.ConsolidationBasis, member.TaxRate));
        member.Reconfigure(100m, "full", holderTenantId: null, 11, "own_year", taxRate: null);
        Assert.Null(member.HolderTenantId);
        Assert.Null(member.TaxRate);
    }

    [Fact]
    public void Reconfigure_RejectsEachOutOfRangeValue()
    {
        var member = new ConsolidationMember(Guid.NewGuid(), Guid.NewGuid(), 100m, "full");

        Assert.Throws<ArgumentOutOfRangeException>(() => member.Reconfigure(0m, "full", null, 0, "own_year", null));
        Assert.Throws<ArgumentOutOfRangeException>(() => member.Reconfigure(10m, "x", null, 0, "own_year", null));
        Assert.Throws<ArgumentOutOfRangeException>(() => member.Reconfigure(10m, "full", null, 12, "own_year", null));
        Assert.Throws<ArgumentOutOfRangeException>(() => member.Reconfigure(10m, "full", null, -12, "own_year", null));
        Assert.Throws<ArgumentOutOfRangeException>(() => member.Reconfigure(10m, "full", null, 0, "x", null));
        Assert.Throws<ArgumentOutOfRangeException>(() => member.Reconfigure(10m, "full", null, 0, "own_year", -1m));
        Assert.Throws<ArgumentOutOfRangeException>(() => member.Reconfigure(10m, "full", null, 0, "own_year", 100.1m));
    }
}
