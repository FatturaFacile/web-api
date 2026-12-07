// <copyright file="MemberBalanceBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class MemberBalanceBuilderTests
{
    private readonly ConsolidationGroup _group = ConsolidationEngineFixtures.Group();
    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _cash = Guid.NewGuid();
    private readonly Guid _capital = Guid.NewGuid();
    private readonly Guid _sales = Guid.NewGuid();
    private readonly Guid _costs = Guid.NewGuid();

    [Fact]
    public void Build_CopiesTheBalancesOfAMemberInTheGroupCurrency()
    {
        var workspace = Build(Member(ConsolidationVocabulary.MethodFull, 100m, "EUR"));

        Assert.Equal(4, workspace.Balances.Count);
        var cash = workspace.BalanceOf(_tenant, _cash)!;
        Assert.Equal("1000", cash.AccountCode);
        Assert.Equal("Account 1000", cash.AccountName);
        Assert.Equal("asset", cash.AccountType);
        Assert.Equal(ConsolidationVocabulary.MethodFull, cash.ConsolidationMethod);
        Assert.Equal(100m, cash.OwnershipPercentage);
        Assert.Equal("EUR", cash.LocalCurrency);
        Assert.Equal(ConsolidationVocabulary.RateNone, cash.RateBasis);
        Assert.Equal(1m, cash.Rate);
        Assert.Equal(1000m, cash.LocalNet);
        Assert.Equal(1000m, cash.GroupNet);
        Assert.Equal(100m, cash.ConsolidatedShare);
        Assert.Empty(workspace.Adjustments);
    }

    [Fact]
    public void Build_ComparesTheCurrenciesIgnoringTheCase()
    {
        var workspace = Build(Member(ConsolidationVocabulary.MethodFull, 100m, "eur", closing: 0.5m, average: 0.5m));

        Assert.Equal(ConsolidationVocabulary.RateNone, workspace.BalanceOf(_tenant, _cash)!.RateBasis);
        Assert.Empty(workspace.Adjustments);
    }

    [Fact]
    public void Build_TranslatesTheBalanceSheetAtTheClosingRateAndTheIncomeAtTheAverageRate()
    {
        var workspace = Build(Member(ConsolidationVocabulary.MethodFull, 100m, "USD", closing: 0.9m, average: 0.8m));

        var cash = workspace.BalanceOf(_tenant, _cash)!;
        var sales = workspace.BalanceOf(_tenant, _sales)!;
        Assert.Equal(ConsolidationVocabulary.RateClosing, cash.RateBasis);
        Assert.Equal(0.9m, cash.Rate);
        Assert.Equal(900m, cash.GroupNet);
        Assert.Equal(ConsolidationVocabulary.RateAverage, sales.RateBasis);
        Assert.Equal(0.8m, sales.Rate);
        Assert.Equal(-400m, sales.GroupNet);
        Assert.Equal(80m, workspace.BalanceOf(_tenant, _costs)!.GroupNet);
    }

    [Fact]
    public void Build_PostsTheTranslationDifferenceOnTheTranslationReserve()
    {
        var workspace = Build(Member(ConsolidationVocabulary.MethodFull, 100m, "USD", closing: 0.9m, average: 0.8m));

        var posted = Assert.Single(workspace.Adjustments);
        Assert.Equal(ConsolidationVocabulary.AdjustmentTranslationDifference, posted.Adjustment.AdjustmentType);
        Assert.Equal(_tenant, posted.Adjustment.MemberTenantId);
        Assert.Equal("Translation difference of Alpha", posted.Adjustment.Description);
        var line = Assert.Single(posted.Lines);
        Assert.Equal("CONS-CTA", line.AccountCode);
        Assert.Equal("Translation reserve", line.AccountName);
        Assert.Equal("equity", line.AccountType);
        Assert.Equal(_tenant, line.EntityTenantId);
        Assert.Equal(-40m, line.Net);
    }

    [Fact]
    public void Build_BalancesTheMemberWithTheTranslationDifference()
    {
        var workspace = Build(Member(ConsolidationVocabulary.MethodFull, 100m, "USD", closing: 0.9m, average: 0.8m));

        Assert.Equal(0m, workspace.Balances.Sum(b => b.Contribution) + ConsolidationEngineFixtures.NetOfAdjustments(workspace));
    }

    [Fact]
    public void Build_ScalesTheBalancesOfAProportionalMember()
    {
        var workspace = Build(Member(ConsolidationVocabulary.MethodProportional, 60m, "EUR"));

        var cash = workspace.BalanceOf(_tenant, _cash)!;
        Assert.Equal(60m, cash.ConsolidatedShare);
        Assert.Equal(1000m, cash.GroupNet);
        Assert.Equal(600m, cash.Contribution);
    }

    [Fact]
    public void Build_TranslatesTheShareOfAProportionalMember()
    {
        var workspace = Build(Member(ConsolidationVocabulary.MethodProportional, 50m, "USD", closing: 0.9m, average: 0.8m));

        var line = Assert.Single(Assert.Single(workspace.Adjustments).Lines);
        Assert.Equal(-20m, line.Net);
    }

    [Fact]
    public void Build_CarriesAnEquityMemberWithoutLineByLineContribution()
    {
        var workspace = Build(Member(ConsolidationVocabulary.MethodEquity, 30m, "USD", closing: 0.9m, average: 0.8m));

        Assert.All(workspace.Balances, b => Assert.Equal(0m, b.ConsolidatedShare));
        Assert.All(workspace.Balances, b => Assert.Equal(0m, b.Contribution));
        var posted = Assert.Single(workspace.Adjustments);
        Assert.Equal(ConsolidationVocabulary.AdjustmentEquityMethod, posted.Adjustment.AdjustmentType);
    }

    [Fact]
    public void Build_PostsTheShareOfTheResultOfAnEquityMember()
    {
        var workspace = Build(Member(ConsolidationVocabulary.MethodEquity, 30m, "EUR"));

        var posted = Assert.Single(workspace.Adjustments);
        Assert.Equal(_tenant, posted.Adjustment.MemberTenantId);
        Assert.Equal("Share of the result of Alpha carried at equity", posted.Adjustment.Description);
        Assert.Equal(["CONS-EQM-RES", "CONS-EQM-PL"], posted.Lines.Select(l => l.AccountCode));
        Assert.Equal(["asset", "revenue"], posted.Lines.Select(l => l.AccountType));
        Assert.Equal([120m, -120m], posted.Lines.Select(l => l.Net));
    }

    [Fact]
    public void Build_PostsNothingForAnEquityMemberWithoutResult()
    {
        var accounts = new[] { ConsolidationEngineFixtures.Account(_cash, "1000", "asset", 100m), ConsolidationEngineFixtures.Account(_capital, "3000", "equity", -100m) };

        var workspace = Build(Member(ConsolidationVocabulary.MethodEquity, 30m, "EUR", accounts: accounts));

        Assert.Empty(workspace.Adjustments);
    }

    [Fact]
    public void Build_UsesTheGroupAccountOfTheMapping()
    {
        var mapping = new ConsolidationAccountMapping(_group.Id, _tenant, _cash, "G-CASH", "Group cash");
        var duplicate = new ConsolidationAccountMapping(_group.Id, _tenant, _cash, "G-OTHER", "Ignored");

        var workspace = Build(Member(ConsolidationVocabulary.MethodFull, 100m, "EUR"), [mapping, duplicate]);

        var cash = workspace.BalanceOf(_tenant, _cash)!;
        Assert.Equal("G-CASH", cash.AccountCode);
        Assert.Equal("Group cash", cash.AccountName);
        Assert.Equal("3000", workspace.BalanceOf(_tenant, _capital)!.AccountCode);
    }

    [Fact]
    public void Build_KeepsTheLocalNameWhenTheMappingHasNone()
    {
        var mapping = new ConsolidationAccountMapping(_group.Id, _tenant, _cash, "G-CASH", groupAccountName: null);

        var workspace = Build(Member(ConsolidationVocabulary.MethodFull, 100m, "EUR"), [mapping]);

        Assert.Equal("Account 1000", workspace.BalanceOf(_tenant, _cash)!.AccountName);
    }

    [Fact]
    public void Build_RefusesAnUnmappedAccountWhenTheMappingIsRequired()
    {
        _group.SetMappingRequired(required: true);

        var error = Assert.Throws<RequestValidationException>(() => Build(Member(ConsolidationVocabulary.MethodFull, 100m, "EUR")));

        Assert.Contains(ConsolidationErrors.MappingRequiredMessage, error.Errors["group_id"]);
    }

    [Fact]
    public void Build_AcceptsTheMappingOfEveryAccountWhenItIsRequired()
    {
        _group.SetMappingRequired(required: true);
        var mappings = new[] { _cash, _capital, _sales, _costs }.Select(id => new ConsolidationAccountMapping(_group.Id, _tenant, id, "G-" + id, groupAccountName: null)).ToList();

        var workspace = Build(Member(ConsolidationVocabulary.MethodFull, 100m, "EUR"), mappings);

        Assert.Equal(4, workspace.Balances.Count);
    }

    [Fact]
    public void Build_AcceptsUnmappedAccountsWhenTheMappingIsOptional()
    {
        var workspace = Build(Member(ConsolidationVocabulary.MethodFull, 100m, "EUR"));

        Assert.Equal(4, workspace.Balances.Count);
    }

    [Fact]
    public void Build_RejectsANullWorkspace() =>
        Assert.Throws<ArgumentNullException>(() => MemberBalanceBuilder.Build(null!));

    private ConsolidationMemberInput Member(string method, decimal ownership, string currency, decimal closing = 1m, decimal average = 1m, IReadOnlyList<MemberAccountBalance>? accounts = null) =>
        ConsolidationEngineFixtures.Input(
            ConsolidationEngineFixtures.Member(_group, _tenant, ownership, method),
            "Alpha",
            currency,
            accounts ?? DefaultAccounts(),
            closing,
            average);

    private MemberAccountBalance[] DefaultAccounts() =>
    [
        ConsolidationEngineFixtures.Account(_cash, "1000", "asset", 1000m),
        ConsolidationEngineFixtures.Account(_capital, "3000", "equity", -600m),
        ConsolidationEngineFixtures.Account(_sales, "4000", "revenue", -500m),
        ConsolidationEngineFixtures.Account(_costs, "5000", "expense", 100m),
    ];

    private ConsolidationWorkspace Build(ConsolidationMemberInput member, IReadOnlyList<ConsolidationAccountMapping>? mappings = null)
    {
        var workspace = new ConsolidationWorkspace(Guid.NewGuid(), ConsolidationEngineFixtures.Inputs(_group, [member], mappings));
        MemberBalanceBuilder.Build(workspace);
        return workspace;
    }
}
