// <copyright file="LedgerAccountMappingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class LedgerAccountMappingTests
{
    [Fact]
    public void Constructor_AppliesTheValues()
    {
        var values = Values(allocation: 33.33335m);

        var mapping = new LedgerAccountMapping(values);

        Assert.Equal(values.SourceAccountId, mapping.SourceAccountId);
        Assert.Equal("ch_kmu_pme", mapping.SourceStandard);
        Assert.Equal("1000", mapping.TargetAccountCode);
        Assert.Equal("note", mapping.Notes);
        Assert.Equal(33.3334m, mapping.AllocationPercentage);
        Assert.True(mapping.IsBidirectional);
        Assert.True(mapping.IsActive);
    }

    [Fact]
    public void Apply_ReplacesTheValues()
    {
        var mapping = new LedgerAccountMapping(Values());
        var target = Guid.NewGuid();

        mapping.Apply(Values(MappingTypes.Split, 50m) with { TargetAccountId = target, Notes = null });

        Assert.Equal(MappingTypes.Split, mapping.MappingType);
        Assert.Equal(target, mapping.TargetAccountId);
        Assert.Null(mapping.Notes);
    }

    [Fact]
    public void Apply_RejectsAnUnknownType() =>
        Assert.Throws<ArgumentException>(() => new LedgerAccountMapping(Values("bogus")));

    [Fact]
    public void Constructor_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => new LedgerAccountMapping(null!));

    [Fact]
    public void AssignTenantAndCompany_StampTheOwners()
    {
        var mapping = new LedgerAccountMapping(Values());
        var tenant = Guid.NewGuid();
        var company = Guid.NewGuid();

        mapping.AssignTenant(tenant);
        mapping.AssignCompany(company);

        Assert.Equal(tenant, mapping.TenantId);
        Assert.Equal(company, mapping.CompanyId);
    }

    private static LedgerAccountMappingValues Values(string type = MappingTypes.Direct, decimal allocation = 100m) => new(
        Guid.NewGuid(), null, "ch_kmu_pme", "it_general_ledger", "1000", "Cassa", type, IsBidirectional: true, allocation, " note ", IsActive: true);
}
