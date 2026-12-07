// <copyright file="ConsolidationAccountMappingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class ConsolidationAccountMappingTests
{
    [Fact]
    public void New_KeepsTheValuesAndTrimsTheText()
    {
        var group = Guid.NewGuid();
        var tenant = Guid.NewGuid();
        var account = Guid.NewGuid();

        var mapping = new ConsolidationAccountMapping(group, tenant, account, " 1000 ", " Cash ");

        Assert.Equal((group, tenant, account, "1000", "Cash"), (mapping.GroupId, mapping.MemberTenantId, mapping.AccountId, mapping.GroupAccountCode, mapping.GroupAccountName));
        Assert.Null(mapping.TenantId);
    }

    [Fact]
    public void New_AcceptsAMissingName() =>
        Assert.Null(new ConsolidationAccountMapping(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "1", null).GroupAccountName);

    [Fact]
    public void New_RequiresACodeAndLimitsTheText()
    {
        Assert.Throws<ArgumentException>(() => new ConsolidationAccountMapping(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), " ", null));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ConsolidationAccountMapping(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), new string('c', 41), null));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ConsolidationAccountMapping(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "1", new string('n', 256)));
    }

    [Fact]
    public void AssignTenant_SetsTheOwner()
    {
        var mapping = new ConsolidationAccountMapping(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "1", null);
        var tenant = Guid.NewGuid();

        mapping.AssignTenant(tenant);

        Assert.Equal(tenant, mapping.TenantId);
    }
}
