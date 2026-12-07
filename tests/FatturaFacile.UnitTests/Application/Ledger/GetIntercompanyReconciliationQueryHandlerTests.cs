// <copyright file="GetIntercompanyReconciliationQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetIntercompanyReconciliationQueryHandlerTests
{
    private readonly ConsolidationRunFixtures _fixtures = new();
    private readonly ConsolidationGroup _group;
    private readonly IntercompanyRelation _relation;

    public GetIntercompanyReconciliationQueryHandlerTests()
    {
        _group = Harness.AddGroup();
        _ = Harness.AddMember(_group, Harness.Parent);
        _ = Harness.AddMember(_group, Harness.Subsidiary);
        _relation = Harness.AddRelation(_group, Harness.Parent, Harness.Subsidiary);
    }

    private ConsolidationHarness Harness => _fixtures.Harness;

    [Fact]
    public async Task Handle_ComparesTheTwoSidesOfEveryMappingOfTheRelations()
    {
        var receivableA = Guid.NewGuid();
        var payableB = Guid.NewGuid();
        var revenueA = Guid.NewGuid();
        var costB = Guid.NewGuid();
        _fixtures.SetLedger(Harness.Parent, "EUR", Account(receivableA, "1100", "asset", 100m), Account(revenueA, "4000", "revenue", -50m));
        _fixtures.SetLedger(Harness.Subsidiary, "EUR", Account(payableB, "2100", "liability", -100m), Account(costB, "6000", "expense", 30m));
        AddMapping(ConsolidationVocabulary.MappingReceivablePayable, receivableA, payableB);
        AddMapping(ConsolidationVocabulary.MappingRevenueCost, revenueA, costB);
        AddMapping(ConsolidationVocabulary.MappingReceivablePayable, receivableA, accountB: null);
        AddMapping(ConsolidationVocabulary.MappingInvestmentEquity, receivableA, payableB);

        var dto = await Handler().Handle(new GetIntercompanyReconciliationQuery(_group.Id) { FiscalPeriodId = _fixtures.Period.Id }, CancellationToken.None);

        Assert.Equal((_group.Id, _fixtures.Period.Id, "EUR", "2026-01-31"), (dto.GroupId, dto.FiscalPeriodId, dto.GroupCurrency, dto.PeriodEnd));
        Assert.Equal(2, dto.Rows.Count);
        Assert.All(dto.Rows, r => Assert.Equal(("Acme", "Subsidiary"), (r.EntityAName, r.EntityBName)));
        var matching = Assert.Single(dto.Rows, r => string.Equals(r.MappingType, ConsolidationVocabulary.MappingReceivablePayable, StringComparison.Ordinal));
        Assert.Equal(("100.0000", "-100.0000", "0.0000", true), (matching.BalanceA, matching.BalanceB, matching.Difference, matching.IsReconciled));
        var different = Assert.Single(dto.Rows, r => string.Equals(r.MappingType, ConsolidationVocabulary.MappingRevenueCost, StringComparison.Ordinal));
        Assert.Equal(("-50.0000", "30.0000", "-20.0000", false), (different.BalanceA, different.BalanceB, different.Difference, different.IsReconciled));
        Assert.Equal((1, 1, false), (dto.ReconciledCount, dto.UnreconciledCount, dto.IsReconciled));
    }

    [Fact]
    public async Task Handle_IsReconciledWithoutAnyMapping()
    {
        var dto = await Handler().Handle(new GetIntercompanyReconciliationQuery(_group.Id) { FiscalPeriodId = _fixtures.Period.Id }, CancellationToken.None);

        Assert.Empty(dto.Rows);
        Assert.Equal((0, 0, true), (dto.ReconciledCount, dto.UnreconciledCount, dto.IsReconciled));
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownGroup() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new GetIntercompanyReconciliationQuery(Guid.NewGuid()) { FiscalPeriodId = _fixtures.Period.Id }, CancellationToken.None));

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private static MemberAccountBalance Account(Guid id, string code, string type, decimal net) => new(id, code, "Account " + code, type, net);

    private void AddMapping(string type, Guid accountA, Guid? accountB) =>
        Harness.RelationMappings.Items.Add(new IntercompanyAccountMapping(_relation.Id, type, accountA, accountB));

    private GetIntercompanyReconciliationQueryHandler Handler() => new(Harness.Store, _fixtures.Loader);
}
