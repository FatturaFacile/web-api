// <copyright file="InvestmentEliminatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class InvestmentEliminatorTests
{
    private readonly ConsolidationGroup _group = ConsolidationEngineFixtures.Group();
    private readonly Guid _parent = Guid.NewGuid();
    private readonly Guid _sub = Guid.NewGuid();
    private readonly Guid _investment = Guid.NewGuid();
    private readonly Guid _capital = Guid.NewGuid();
    private readonly Guid _revenue = Guid.NewGuid();
    private readonly Guid _expense = Guid.NewGuid();

    [Fact]
    public void Apply_EliminatesTheInvestmentAgainstTheEquityOfAWhollyOwnedCompany()
    {
        var workspace = Run();

        var posted = Assert.Single(workspace.Adjustments);
        Assert.Equal(ConsolidationVocabulary.AdjustmentInvestmentEquity, posted.Adjustment.AdjustmentType);
        Assert.Equal("Elimination of the investment of Parent in Sub", posted.Adjustment.Description);
        Assert.Equal(_sub, posted.Adjustment.MemberTenantId);
        Assert.NotNull(posted.Adjustment.RelationId);
        Assert.Equal(["1800", "3000"], posted.Lines.Select(l => l.AccountCode));
        Assert.Equal([-1000m, 1000m], posted.Lines.Select(l => l.Net));
        Assert.Empty(workspace.Warnings);
    }

    [Fact]
    public void Apply_SplitsTheEquityAndTheResultWithTheMinorityOfAPartlyOwnedCompany()
    {
        var workspace = Run(ownership: 80m, investment: 700m);

        var posted = Assert.Single(workspace.Adjustments);
        Assert.Equal(["1800", "3000", "CONS-MINORITY", "CONS-DIFF", "CONS-MINORITY-PL", "CONS-MINORITY"], posted.Lines.Select(l => l.AccountCode));
        Assert.Equal([-700m, 1000m, -200m, -100m, 40m, -40m], posted.Lines.Select(l => l.Net));
        Assert.Equal(0m, ConsolidationEngineFixtures.NetOfAdjustments(workspace));
    }

    [Fact]
    public void Apply_EliminatesOnlyTheShareOfAProportionalCompany()
    {
        var workspace = Run(ConsolidationVocabulary.MethodProportional, ownership: 60m, investment: 600m);

        var posted = Assert.Single(workspace.Adjustments);
        Assert.Equal([-600m, 600m], posted.Lines.Select(l => l.Net));
    }

    [Fact]
    public void Apply_LeavesTheInvestmentInACompanyCarriedAtEquity()
    {
        var workspace = Run(ConsolidationVocabulary.MethodEquity, ownership: 30m);

        Assert.DoesNotContain(workspace.Adjustments, a => string.Equals(a.Adjustment.AdjustmentType, ConsolidationVocabulary.AdjustmentInvestmentEquity, StringComparison.Ordinal));
        Assert.Empty(workspace.Warnings);
    }

    [Fact]
    public void Apply_IgnoresAnInvesteeThatIsNotAMember()
    {
        var relation = ConsolidationEngineFixtures.Relation(_group, _parent, Guid.NewGuid(), ConsolidationVocabulary.MappingInvestmentEquity, _investment, _capital);

        var workspace = Run(relations: [relation]);

        Assert.Empty(workspace.Adjustments);
        Assert.Empty(workspace.Warnings);
    }

    [Fact]
    public void Apply_IgnoresAMappingWithoutEquityAccount()
    {
        var relation = ConsolidationEngineFixtures.Relation(_group, _parent, _sub, ConsolidationVocabulary.MappingInvestmentEquity, _investment, accountB: null);

        var workspace = Run(relations: [relation]);

        Assert.Empty(workspace.Adjustments);
        Assert.Empty(workspace.Warnings);
    }

    [Fact]
    public void Apply_IgnoresTheOtherMappingTypes()
    {
        var relation = ConsolidationEngineFixtures.Relation(_group, _parent, _sub, ConsolidationVocabulary.MappingReceivablePayable, _investment, _capital);

        Assert.Empty(Run(relations: [relation]).Adjustments);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Apply_WarnsWhenTheInvestmentOrTheEquityHasNoBalance(bool missingInvestment)
    {
        var relation = ConsolidationEngineFixtures.Relation(_group, _parent, _sub, ConsolidationVocabulary.MappingInvestmentEquity, missingInvestment ? Guid.NewGuid() : _investment, missingInvestment ? _capital : Guid.NewGuid());

        var workspace = Run(relations: [relation]);

        Assert.Empty(workspace.Adjustments);
        Assert.Equal(["The investment of Parent in Sub has no balance to eliminate."], workspace.Warnings);
    }

    [Fact]
    public void Apply_PostsTheGoodwillAndItsAmortisationOfThePriorAndTheCurrentYear()
    {
        _group.SetPolicies(ConsolidationVocabulary.KeepDifference, ConsolidationVocabulary.GoodwillStraightLine, ConsolidationVocabulary.ProRata, ConsolidationVocabulary.Historical, ConsolidationVocabulary.ConsolidationReserve);
        _group.SetGoodwillAmortisationYears(5);

        var workspace = Run(investment: 1500m, acquisitions: [Acquisition(new DateOnly(2025, 1, 1), 1500m)]);

        Assert.Equal(
            [ConsolidationVocabulary.AdjustmentInvestmentEquity, ConsolidationVocabulary.AdjustmentGoodwill, ConsolidationVocabulary.AdjustmentGoodwillAmortisation],
            workspace.Adjustments.Select(a => a.Adjustment.AdjustmentType));
        Assert.Equal([-1500m, 1000m, 500m], workspace.Adjustments[0].Lines.Select(l => l.Net));
        var goodwill = workspace.Adjustments[1];
        Assert.Equal("Goodwill of the acquisition of Sub", goodwill.Adjustment.Description);
        Assert.Equal(["CONS-GW", "CONS-DIFF"], goodwill.Lines.Select(l => l.AccountCode));
        Assert.Equal([500m, -500m], goodwill.Lines.Select(l => l.Net));
        var amortisation = workspace.Adjustments[2];
        Assert.Equal("Amortisation and impairment of the goodwill of Sub", amortisation.Adjustment.Description);
        Assert.Equal(["CONS-GW-AMORT", "CONS-DIFF", "CONS-GW"], amortisation.Lines.Select(l => l.AccountCode));
        Assert.Equal([100m, 100m, -200m], amortisation.Lines.Select(l => l.Net));
        Assert.Equal(0m, ConsolidationEngineFixtures.NetOfAdjustments(workspace));
        Assert.Empty(workspace.Warnings);
    }

    [Fact]
    public void Apply_PostsTheGoodwillOnceWhenTheInvesteeHasTwoInvestmentMappings()
    {
        _group.SetPolicies(ConsolidationVocabulary.KeepDifference, ConsolidationVocabulary.GoodwillImpairmentOnly, ConsolidationVocabulary.ProRata, ConsolidationVocabulary.Historical, ConsolidationVocabulary.ConsolidationReserve);
        var secondInvestment = Guid.NewGuid();
        var secondCapital = Guid.NewGuid();
        var relation = new IntercompanyRelation(_group.Id, _parent, _sub);
        var mappings = new[]
        {
            new IntercompanyAccountMapping(relation.Id, ConsolidationVocabulary.MappingInvestmentEquity, _investment, _capital),
            new IntercompanyAccountMapping(relation.Id, ConsolidationVocabulary.MappingInvestmentEquity, secondInvestment, secondCapital),
        };
        var members = new[]
        {
            ConsolidationEngineFixtures.Input(
                ConsolidationEngineFixtures.Member(_group, _parent),
                "Parent",
                "EUR",
                [ConsolidationEngineFixtures.Account(_investment, "1800", "asset", 1000m), ConsolidationEngineFixtures.Account(secondInvestment, "1810", "asset", 500m)]),
            ConsolidationEngineFixtures.Input(
                ConsolidationEngineFixtures.Member(_group, _sub),
                "Sub",
                "EUR",
                [ConsolidationEngineFixtures.Account(_capital, "3000", "equity", -1000m), ConsolidationEngineFixtures.Account(secondCapital, "3010", "equity", -300m)]),
        };
        var inputs = ConsolidationEngineFixtures.Inputs(_group, members, relations: [new RelationInput(relation, mappings)], acquisitions: [Acquisition(new DateOnly(2026, 1, 1), 1500m)]);
        var workspace = ConsolidationEngineFixtures.Built(inputs);

        InvestmentEliminator.Apply(workspace);

        Assert.Equal(2, workspace.Adjustments.Count(a => string.Equals(a.Adjustment.AdjustmentType, ConsolidationVocabulary.AdjustmentInvestmentEquity, StringComparison.Ordinal)));
        Assert.Single(workspace.Adjustments, a => string.Equals(a.Adjustment.AdjustmentType, ConsolidationVocabulary.AdjustmentGoodwill, StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(ConsolidationVocabulary.ConsolidationReserve, "liability")]
    [InlineData(ConsolidationVocabulary.ImmediateIncome, "revenue")]
    public void Apply_PostsTheNegativeGoodwillOnTheReserveOrAsIncome(string treatment, string expectedType)
    {
        _group.SetPolicies(ConsolidationVocabulary.KeepDifference, ConsolidationVocabulary.GoodwillStraightLine, ConsolidationVocabulary.ProRata, ConsolidationVocabulary.Historical, treatment);

        var workspace = Run(investment: 800m, acquisitions: [Acquisition(new DateOnly(2026, 1, 1), 800m)]);

        Assert.Equal(2, workspace.Adjustments.Count);
        var negative = workspace.Adjustments[1];
        Assert.Equal(ConsolidationVocabulary.AdjustmentGoodwill, negative.Adjustment.AdjustmentType);
        Assert.Equal("Negative goodwill of the acquisition of Sub", negative.Adjustment.Description);
        Assert.Equal(["CONS-DIFF", "CONS-NEG-GW"], negative.Lines.Select(l => l.AccountCode));
        Assert.Equal([200m, -200m], negative.Lines.Select(l => l.Net));
        Assert.Equal(["equity", expectedType], negative.Lines.Select(l => l.AccountType));
    }

    [Fact]
    public void Apply_PostsNoGoodwillWhenTheCostIsUnknown()
    {
        _group.SetPolicies(ConsolidationVocabulary.KeepDifference, ConsolidationVocabulary.GoodwillStraightLine, ConsolidationVocabulary.ProRata, ConsolidationVocabulary.Historical, ConsolidationVocabulary.ConsolidationReserve);

        var workspace = Run(acquisitions: [Acquisition(new DateOnly(2026, 1, 1), cost: null)]);

        Assert.Single(workspace.Adjustments);
        Assert.Empty(workspace.Warnings);
    }

    [Fact]
    public void Apply_IgnoresTheAcquisitionsWhenThereIsNoGoodwillMethod()
    {
        var workspace = Run(investment: 1500m, acquisitions: [Acquisition(new DateOnly(2026, 1, 1), 1500m)]);

        Assert.Single(workspace.Adjustments);
        Assert.Empty(workspace.Warnings);
    }

    [Fact]
    public void Apply_WarnsAboutAnAcquisitionWithoutInvestmentMapping()
    {
        _group.SetPolicies(ConsolidationVocabulary.KeepDifference, ConsolidationVocabulary.GoodwillStraightLine, ConsolidationVocabulary.ProRata, ConsolidationVocabulary.Historical, ConsolidationVocabulary.ConsolidationReserve);

        var workspace = Run(relations: [], acquisitions: [Acquisition(new DateOnly(2026, 1, 1), 1500m)]);

        Assert.Empty(workspace.Adjustments);
        Assert.Equal(["The acquisition of Sub has no investment and equity mapping: its goodwill is not posted."], workspace.Warnings);
    }

    [Fact]
    public void Apply_RejectsANullWorkspace() =>
        Assert.Throws<ArgumentNullException>(() => InvestmentEliminator.Apply(null!));

    private AcquisitionInput Acquisition(DateOnly date, decimal? cost) =>
        new(ConsolidationEngineFixtures.Acquisition(_group, _sub, date, 1000m, cost), [], [], 1m);

    private ConsolidationWorkspace Run(
        string method = ConsolidationVocabulary.MethodFull,
        decimal ownership = 100m,
        decimal investment = 1000m,
        IReadOnlyList<RelationInput>? relations = null,
        IReadOnlyList<AcquisitionInput>? acquisitions = null)
    {
        var members = new[]
        {
            ConsolidationEngineFixtures.Input(ConsolidationEngineFixtures.Member(_group, _parent), "Parent", "EUR", [ConsolidationEngineFixtures.Account(_investment, "1800", "asset", investment)]),
            ConsolidationEngineFixtures.Input(
                ConsolidationEngineFixtures.Member(_group, _sub, ownership, method),
                "Sub",
                "EUR",
                [
                    ConsolidationEngineFixtures.Account(_capital, "3000", "equity", -1000m),
                    ConsolidationEngineFixtures.Account(_revenue, "4000", "revenue", -300m),
                    ConsolidationEngineFixtures.Account(_expense, "5000", "expense", 100m),
                ]),
        };
        var inputs = ConsolidationEngineFixtures.Inputs(
            _group,
            members,
            relations: relations ?? [ConsolidationEngineFixtures.Relation(_group, _parent, _sub, ConsolidationVocabulary.MappingInvestmentEquity, _investment, _capital)],
            acquisitions: acquisitions);
        var workspace = ConsolidationEngineFixtures.Built(inputs);
        InvestmentEliminator.Apply(workspace);
        return workspace;
    }
}
