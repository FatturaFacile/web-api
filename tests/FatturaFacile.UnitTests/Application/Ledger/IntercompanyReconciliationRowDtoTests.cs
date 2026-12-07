// <copyright file="IntercompanyReconciliationRowDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class IntercompanyReconciliationRowDtoTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public void From_ShowsTheBalancesTheDifferenceAndTheTolerance()
    {
        var group = _harness.AddGroup();
        var relation = _harness.AddRelation(group, _harness.Parent, _harness.Subsidiary);
        var mapping = _harness.AddRelationMapping(relation, ConsolidationVocabulary.MappingRevenueCost);
        var measure = new IntercompanyPairMeasure(relation, mapping, 100m, -99.995m, 0.005m);

        var dto = IntercompanyReconciliationRowDto.From(measure, "Acme", "Subsidiary");

        Assert.Equal((relation.Id, _harness.Parent.Id, "Acme", _harness.Subsidiary.Id, "Subsidiary"), (dto.RelationId, dto.EntityATenantId, dto.EntityAName, dto.EntityBTenantId, dto.EntityBName));
        Assert.Equal(("revenue_cost", mapping.AccountAId, mapping.AccountBId), (dto.MappingType, dto.AccountAId, dto.AccountBId));
        Assert.Equal(("100.0000", "-99.9950", "0.0050", "0.0100", true), (dto.BalanceA, dto.BalanceB, dto.Difference, dto.Tolerance, dto.IsReconciled));
    }

    [Fact]
    public void From_FlagsADifferenceAboveTheTolerance()
    {
        var group = _harness.AddGroup();
        var relation = _harness.AddRelation(group, _harness.Parent, _harness.Subsidiary);
        var measure = new IntercompanyPairMeasure(relation, _harness.AddRelationMapping(relation), 100m, -90m, 10m);

        Assert.False(IntercompanyReconciliationRowDto.From(measure, "A", "B").IsReconciled);
    }

    [Fact]
    public void From_RejectsANullMeasure() =>
        Assert.Throws<ArgumentNullException>(() => IntercompanyReconciliationRowDto.From(null!, "A", "B"));
}
