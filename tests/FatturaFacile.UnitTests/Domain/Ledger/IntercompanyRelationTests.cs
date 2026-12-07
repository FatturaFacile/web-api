// <copyright file="IntercompanyRelationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class IntercompanyRelationTests
{
    [Fact]
    public void New_PairsTwoCompaniesWithTheDefaultTolerance()
    {
        var group = Guid.NewGuid();
        var a = Guid.NewGuid();
        var b = Guid.NewGuid();

        var relation = new IntercompanyRelation(group, a, b);

        Assert.Equal((group, a, b, 0.01m), (relation.GroupId, relation.EntityATenantId, relation.EntityBTenantId, relation.ToleranceAmount));
        Assert.Null(relation.Currency);
        Assert.Null(relation.Description);
        Assert.Null(relation.TenantId);
    }

    [Fact]
    public void New_RejectsTheSameCompanyTwice()
    {
        var a = Guid.NewGuid();

        Assert.Throws<ArgumentException>(() => new IntercompanyRelation(Guid.NewGuid(), a, a));
    }

    [Fact]
    public void AssignTenant_SetsTheOwner()
    {
        var relation = new IntercompanyRelation(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var tenant = Guid.NewGuid();

        relation.AssignTenant(tenant);

        Assert.Equal(tenant, relation.TenantId);
    }

    [Fact]
    public void Describe_ReplacesTheTermsAndCapitalisesTheCurrency()
    {
        var relation = new IntercompanyRelation(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        relation.Describe(0m, "chf", " Text ");

        Assert.Equal((0m, "CHF", "Text"), (relation.ToleranceAmount, relation.Currency, relation.Description));
        relation.Describe(1m, null, " ");
        Assert.Null(relation.Currency);
        Assert.Null(relation.Description);
    }

    [Fact]
    public void Describe_RejectsABadTolerance()
    {
        var relation = new IntercompanyRelation(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        Assert.Throws<ArgumentOutOfRangeException>(() => relation.Describe(-0.01m, null, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => relation.Describe(0m, "EURO", null));
        Assert.Throws<ArgumentOutOfRangeException>(() => relation.Describe(0m, null, new string('d', IntercompanyRelation.DescriptionMaxLength + 1)));
    }
}
