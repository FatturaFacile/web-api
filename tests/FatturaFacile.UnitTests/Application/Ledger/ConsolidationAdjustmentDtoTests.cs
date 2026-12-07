// <copyright file="ConsolidationAdjustmentDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationAdjustmentDtoTests
{
    [Fact]
    public void From_ListsTheLinesInOrderOfTheirNumber()
    {
        var run = Guid.NewGuid();
        var relation = Guid.NewGuid();
        var member = Guid.NewGuid();
        var adjustment = new ConsolidationAdjustment(run, ConsolidationVocabulary.AdjustmentIntercompanyBalance, relation, member, "Elimination", 10m);
        var second = new ConsolidationAdjustmentLine(run, adjustment.Id, 2, member, "2000", "Payable", "liability", 0m, 10m);
        var first = new ConsolidationAdjustmentLine(run, adjustment.Id, 1, member, "1000", "Receivable", "asset", 10m, 0m);

        var dto = ConsolidationAdjustmentDto.From(adjustment, [second, first]);

        Assert.Equal((adjustment.Id, "intercompany_balance", relation, member, "Elimination", "10.0000"), (dto.Id, dto.AdjustmentType, dto.RelationId, dto.MemberTenantId, dto.Description, dto.Amount));
        Assert.Equal(["1000", "2000"], dto.Lines.Select(l => l.AccountCode));
    }

    [Fact]
    public void From_AcceptsAnAdjustmentWithoutLines()
    {
        var adjustment = new ConsolidationAdjustment(Guid.NewGuid(), ConsolidationVocabulary.AdjustmentDividend, relationId: null, memberTenantId: null, "None", 0m);

        var dto = ConsolidationAdjustmentDto.From(adjustment, []);

        Assert.Empty(dto.Lines);
        Assert.Null(dto.RelationId);
        Assert.Null(dto.MemberTenantId);
    }

    [Fact]
    public void From_RejectsNullArguments()
    {
        var adjustment = new ConsolidationAdjustment(Guid.NewGuid(), ConsolidationVocabulary.AdjustmentDividend, relationId: null, memberTenantId: null, "None", 0m);

        Assert.Throws<ArgumentNullException>(() => ConsolidationAdjustmentDto.From(null!, []));
        Assert.Throws<ArgumentNullException>(() => ConsolidationAdjustmentDto.From(adjustment, null!));
    }
}
