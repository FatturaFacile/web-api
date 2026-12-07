// <copyright file="ConsolidationAdjustmentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class ConsolidationAdjustmentTests
{
    [Fact]
    public void New_KeepsTheValues()
    {
        var run = Guid.NewGuid();
        var relation = Guid.NewGuid();
        var member = Guid.NewGuid();

        var adjustment = new ConsolidationAdjustment(run, ConsolidationVocabulary.AdjustmentGoodwill, relation, member, "  Goodwill  ", 12.5m);

        Assert.Equal((run, ConsolidationVocabulary.AdjustmentGoodwill, relation, member, "Goodwill", 12.5m), (adjustment.RunId, adjustment.AdjustmentType, adjustment.RelationId, adjustment.MemberTenantId, adjustment.Description, adjustment.Amount));
        Assert.Null(adjustment.TenantId);
    }

    [Fact]
    public void New_AcceptsNoRelationAndNoMember()
    {
        var adjustment = new ConsolidationAdjustment(Guid.NewGuid(), ConsolidationVocabulary.AdjustmentDividend, relationId: null, memberTenantId: null, "x", 1m);

        Assert.Null(adjustment.RelationId);
        Assert.Null(adjustment.MemberTenantId);
    }

    [Fact]
    public void New_CutsALongDescription()
    {
        var adjustment = new ConsolidationAdjustment(Guid.NewGuid(), ConsolidationVocabulary.AdjustmentDividend, null, null, new string('d', 400), 1m);

        Assert.Equal(ConsolidationAdjustment.DescriptionMaxLength, adjustment.Description.Length);
    }

    [Fact]
    public void New_KeepsADescriptionOfTheLimit() =>
        Assert.Equal(255, new ConsolidationAdjustment(Guid.NewGuid(), ConsolidationVocabulary.AdjustmentDividend, null, null, new string('d', 255), 1m).Description.Length);

    [Fact]
    public void New_RejectsAnUnknownType() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ConsolidationAdjustment(Guid.NewGuid(), "other", null, null, "x", 1m));

    [Fact]
    public void New_RejectsABlankDescription() =>
        Assert.Throws<ArgumentException>(() => new ConsolidationAdjustment(Guid.NewGuid(), ConsolidationVocabulary.AdjustmentDividend, null, null, " ", 1m));

    [Fact]
    public void AssignTenant_SetsTheOwner()
    {
        var adjustment = new ConsolidationAdjustment(Guid.NewGuid(), ConsolidationVocabulary.AdjustmentDividend, null, null, "x", 1m);
        var tenant = Guid.NewGuid();

        adjustment.AssignTenant(tenant);

        Assert.Equal(tenant, adjustment.TenantId);
    }
}
