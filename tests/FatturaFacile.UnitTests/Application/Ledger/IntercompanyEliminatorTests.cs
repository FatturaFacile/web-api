// <copyright file="IntercompanyEliminatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class IntercompanyEliminatorTests
{
    private readonly ConsolidationGroup _group = ConsolidationEngineFixtures.Group();
    private readonly Guid _a = Guid.NewGuid();
    private readonly Guid _b = Guid.NewGuid();
    private readonly Guid _accountA = Guid.NewGuid();
    private readonly Guid _accountB = Guid.NewGuid();

    [Fact]
    public void Apply_EliminatesAReconciledReceivableAgainstThePayable()
    {
        var workspace = Run(100m, -100m, ConsolidationVocabulary.MappingReceivablePayable);

        var posted = Assert.Single(workspace.Adjustments);
        Assert.Equal(ConsolidationVocabulary.AdjustmentIntercompanyBalance, posted.Adjustment.AdjustmentType);
        Assert.Equal("Elimination of 1500 of Alpha against 2500 of Beta", posted.Adjustment.Description);
        Assert.Null(posted.Adjustment.MemberTenantId);
        Assert.NotNull(posted.Adjustment.RelationId);
        Assert.Equal([_a, _b], posted.Lines.Select(l => l.EntityTenantId));
        Assert.Equal([-100m, 100m], posted.Lines.Select(l => l.Net));
        Assert.Empty(workspace.Warnings);
    }

    [Fact]
    public void Apply_PutsTheResidualDifferenceWithinTheToleranceOnTheDifferenceAccount()
    {
        var workspace = Run(100m, -99.995m, ConsolidationVocabulary.MappingReceivablePayable);

        var posted = Assert.Single(workspace.Adjustments);
        Assert.Equal(["1500", "2500", "CONS-DIFF"], posted.Lines.Select(l => l.AccountCode));
        Assert.Equal([-100m, 99.995m, 0.005m], posted.Lines.Select(l => l.Net));
        Assert.Equal(0m, ConsolidationEngineFixtures.NetOfAdjustments(workspace));
    }

    [Fact]
    public void Apply_KeepsTheDifferenceOnTheAccountsWhenItIsNotReconciled()
    {
        var workspace = Run(100m, -90m, ConsolidationVocabulary.MappingReceivablePayable);

        var posted = Assert.Single(workspace.Adjustments);
        Assert.Equal([-90m, 90m], posted.Lines.Select(l => l.Net));
        Assert.Equal(["The intercompany difference of 10.0000 between 1500 and 2500 stays on the accounts."], workspace.Warnings);
    }

    [Fact]
    public void Apply_KeepsTheDifferenceOnTheAccountsWhenTheLargerSideIsTheOtherOne()
    {
        var workspace = Run(80m, -100m, ConsolidationVocabulary.MappingReceivablePayable);

        var posted = Assert.Single(workspace.Adjustments);
        Assert.Equal([-80m, 80m], posted.Lines.Select(l => l.Net));
        Assert.Single(workspace.Warnings);
    }

    [Fact]
    public void Apply_ClearsBothSidesAndPostsTheDifferenceWhenThePolicyAsksForIt()
    {
        _group.SetPolicies(ConsolidationVocabulary.PostToDifferenceAccount, ConsolidationVocabulary.GoodwillNone, ConsolidationVocabulary.ProRata, ConsolidationVocabulary.Historical, ConsolidationVocabulary.ConsolidationReserve);

        var workspace = Run(100m, -90m, ConsolidationVocabulary.MappingReceivablePayable);

        var posted = Assert.Single(workspace.Adjustments);
        Assert.Equal(["1500", "2500", "CONS-DIFF"], posted.Lines.Select(l => l.AccountCode));
        Assert.Equal([-100m, 90m, 10m], posted.Lines.Select(l => l.Net));
        Assert.Empty(workspace.Warnings);
    }

    [Fact]
    public void Apply_WarnsWhenTheBalancesHaveTheSameSign()
    {
        var workspace = Run(100m, 50m, ConsolidationVocabulary.MappingReceivablePayable);

        Assert.Empty(workspace.Adjustments);
        Assert.Equal(["The balances of Alpha and Beta on 1500 and 2500 cannot be matched."], workspace.Warnings);
    }

    [Fact]
    public void Apply_WarnsWhenOneSideHasNothingToMatch()
    {
        var workspace = Run(100m, 0m, ConsolidationVocabulary.MappingReceivablePayable);

        Assert.Empty(workspace.Adjustments);
        Assert.Single(workspace.Warnings);
    }

    [Fact]
    public void Apply_SkipsThePairWithoutAnyBalance()
    {
        var workspace = Run(0m, 0m, ConsolidationVocabulary.MappingReceivablePayable);

        Assert.Empty(workspace.Adjustments);
        Assert.Empty(workspace.Warnings);
    }

    [Fact]
    public void Apply_SkipsAMappingWhoseAccountsAreNotInTheLedgers()
    {
        var relation = ConsolidationEngineFixtures.Relation(_group, _a, _b, ConsolidationVocabulary.MappingReceivablePayable, Guid.NewGuid(), Guid.NewGuid());

        var workspace = Run(relation, 100m, -100m);

        Assert.Empty(workspace.Adjustments);
        Assert.Empty(workspace.Warnings);
    }

    [Fact]
    public void Apply_WarnsWhenTheMappingHasNoAccountOfTheOtherCompany()
    {
        var relation = ConsolidationEngineFixtures.Relation(_group, _a, _b, ConsolidationVocabulary.MappingReceivablePayable, _accountA, accountB: null);

        var workspace = Run(relation, 100m, -100m);

        Assert.Empty(workspace.Adjustments);
        Assert.Equal(["The receivable_payable mapping of Alpha has no account of Beta."], workspace.Warnings);
    }

    [Fact]
    public void Apply_EliminatesTheRevenueAgainstTheCost()
    {
        var workspace = Run(-200m, 200m, ConsolidationVocabulary.MappingRevenueCost, typeA: "revenue", typeB: "expense");

        var posted = Assert.Single(workspace.Adjustments);
        Assert.Equal(ConsolidationVocabulary.AdjustmentIntercompanyRevenueCost, posted.Adjustment.AdjustmentType);
        Assert.Equal([200m, -200m], posted.Lines.Select(l => l.Net));
        Assert.Equal(["revenue", "expense"], posted.Lines.Select(l => l.AccountType));
    }

    [Fact]
    public void Apply_LeavesTheInvestmentMappingsToTheInvestmentStep()
    {
        var workspace = Run(100m, -100m, ConsolidationVocabulary.MappingInvestmentEquity);

        Assert.Empty(workspace.Adjustments);
        Assert.Empty(workspace.Warnings);
    }

    [Fact]
    public void Apply_RejectsANullWorkspace() =>
        Assert.Throws<ArgumentNullException>(() => IntercompanyEliminator.Apply(null!));

    private ConsolidationWorkspace Run(decimal netA, decimal netB, string type, string typeA = "asset", string typeB = "liability") =>
        Run(ConsolidationEngineFixtures.Relation(_group, _a, _b, type, _accountA, _accountB), netA, netB, typeA, typeB);

    private ConsolidationWorkspace Run(RelationInput relation, decimal netA, decimal netB, string typeA = "asset", string typeB = "liability")
    {
        var members = new[]
        {
            ConsolidationEngineFixtures.Input(ConsolidationEngineFixtures.Member(_group, _a), "Alpha", "EUR", [ConsolidationEngineFixtures.Account(_accountA, "1500", typeA, netA)]),
            ConsolidationEngineFixtures.Input(ConsolidationEngineFixtures.Member(_group, _b), "Beta", "EUR", [ConsolidationEngineFixtures.Account(_accountB, "2500", typeB, netB)]),
        };
        var workspace = ConsolidationEngineFixtures.Built(ConsolidationEngineFixtures.Inputs(_group, members, relations: [relation]));
        IntercompanyEliminator.Apply(workspace);
        return workspace;
    }
}
