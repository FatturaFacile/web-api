// <copyright file="IntercompanyAccountMappingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class IntercompanyAccountMappingTests
{
    [Fact]
    public void New_KeepsTheTypeAndTheAccounts()
    {
        var relation = Guid.NewGuid();
        var a = Guid.NewGuid();
        var b = Guid.NewGuid();

        var mapping = new IntercompanyAccountMapping(relation, "revenue_cost", a, b);

        Assert.Equal((relation, "revenue_cost", a, (Guid?)b), (mapping.RelationId, mapping.MappingType, mapping.AccountAId, mapping.AccountBId));
        Assert.Null(mapping.TenantId);
    }

    [Fact]
    public void New_AcceptsAMissingSecondAccount() =>
        Assert.Null(new IntercompanyAccountMapping(Guid.NewGuid(), "investment_equity", Guid.NewGuid(), null).AccountBId);

    [Fact]
    public void New_RejectsAnUnknownType() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new IntercompanyAccountMapping(Guid.NewGuid(), "other", Guid.NewGuid(), null));

    [Fact]
    public void AssignTenant_SetsTheOwner()
    {
        var mapping = new IntercompanyAccountMapping(Guid.NewGuid(), "revenue_cost", Guid.NewGuid(), null);
        var tenant = Guid.NewGuid();

        mapping.AssignTenant(tenant);

        Assert.Equal(tenant, mapping.TenantId);
    }
}
