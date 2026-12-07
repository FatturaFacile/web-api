// <copyright file="ConsolidationInputsLoaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationInputsLoaderTests
{
    private static readonly DateOnly PeriodEnd = new(2026, 1, 31);
    private static readonly DateOnly YearStart = new(2026, 1, 1);

    private readonly ConsolidationRunFixtures _fixtures = new();
    private readonly ConsolidationGroup _group;

    public ConsolidationInputsLoaderTests()
    {
        _group = Harness.AddGroup();
    }

    private ConsolidationHarness Harness => _fixtures.Harness;

    [Fact]
    public async Task LoadAsync_ReadsTheMembersOfThePeriodThroughTheLedgerReader()
    {
        _ = Harness.AddMember(_group, Harness.Parent);
        _ = Harness.AddMember(_group, Harness.Subsidiary, 80m);
        _fixtures.SetLedger(Harness.Parent, "EUR", ConsolidationRunFixtures.Balance("1000", "asset", 5m));

        var inputs = await _fixtures.Loader.LoadAsync(_group, _fixtures.Period.Id, CancellationToken.None);

        Assert.Equal((_group, _fixtures.Period.Id, YearStart, YearStart, PeriodEnd), (inputs.Group, inputs.FiscalPeriodId, inputs.YearStart, inputs.PeriodStart, inputs.PeriodEnd));
        Assert.Equal(["Acme", "Subsidiary"], inputs.Members.Select(m => m.Name));
        Assert.True(inputs.Members[0].Member.IsParent);
        Assert.Equal("1000", Assert.Single(inputs.Members[0].Ledger.Accounts).AccountCode);
        Assert.Empty(inputs.Members[1].Ledger.Accounts);
        Assert.All(inputs.Members, m => Assert.Equal((1m, 1m), (m.ClosingRate, m.AverageRate)));
        _fixtures.Ledgers.Verify(l => l.ReadAsync(Harness.Subsidiary.Id, YearStart, PeriodEnd, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task LoadAsync_ShiftsTheWindowOfAMemberWithAnotherFiscalYear()
    {
        var member = Harness.AddMember(_group, Harness.Subsidiary);
        member.Reconfigure(100m, ConsolidationVocabulary.MethodFull, holderTenantId: null, 1, ConsolidationVocabulary.BasisOwnYear, taxRate: null);

        _ = await _fixtures.Loader.LoadAsync(_group, _fixtures.Period.Id, CancellationToken.None);

        _fixtures.Ledgers.Verify(l => l.ReadAsync(Harness.Subsidiary.Id, new DateOnly(2026, 2, 1), new DateOnly(2026, 2, 28), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task LoadAsync_TranslatesAForeignMemberAtTheClosingAndTheAverageRate()
    {
        _ = Harness.AddMember(_group, Harness.Subsidiary);
        _fixtures.SetLedger(Harness.Subsidiary, "CHF", ConsolidationRunFixtures.Balance("1000", "asset", 5m));
        _fixtures.AddRate("CHF", "EUR", PeriodEnd, 1.05m);
        _fixtures.AddRate("CHF", "EUR", YearStart, 1.03m);

        var inputs = await _fixtures.Loader.LoadAsync(_group, _fixtures.Period.Id, CancellationToken.None);

        var member = Assert.Single(inputs.Members);
        Assert.Equal((1.05m, 1.04m), (member.ClosingRate, member.AverageRate));
    }

    [Fact]
    public async Task LoadAsync_RefusesAForeignMemberWithoutARate()
    {
        _ = Harness.AddMember(_group, Harness.Subsidiary);
        _fixtures.SetLedger(Harness.Subsidiary, "CHF");

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _fixtures.Loader.LoadAsync(_group, _fixtures.Period.Id, CancellationToken.None));

        Assert.Equal("exchange_rate_missing", error.Code);
    }

    [Fact]
    public async Task LoadAsync_RefusesAMemberTheUserCannotReachAnyMore()
    {
        _ = Harness.AddMember(_group, Harness.Parent);
        _ = Harness.AddMember(_group, Harness.Outsider);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _fixtures.Loader.LoadAsync(_group, _fixtures.Period.Id, CancellationToken.None));

        Assert.Equal([ConsolidationErrors.MemberInaccessibleMessage], error.Errors["group_id"]);
        _fixtures.Ledgers.Verify(l => l.ReadAsync(Harness.Outsider.Id, It.IsAny<DateOnly>(), It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task LoadAsync_FailsForAnUnknownPeriod() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _fixtures.Loader.LoadAsync(_group, Guid.NewGuid(), CancellationToken.None));

    [Fact]
    public async Task LoadAsync_RejectsANullGroup() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _fixtures.Loader.LoadAsync(null!, _fixtures.Period.Id, CancellationToken.None));

    [Fact]
    public async Task LoadAsync_LoadsTheMappingsAndTheRelationsWithTheirMappings()
    {
        _ = Harness.AddMember(_group, Harness.Parent);
        _ = Harness.AddMember(_group, Harness.Subsidiary);
        _ = Harness.AddAccountMapping(_group, Harness.Parent, "2000");
        _ = Harness.AddAccountMapping(_group, Harness.Parent, "1000");
        _ = Harness.AddAccountMapping(Harness.AddGroup("Other"), Harness.Parent, "9000");
        var relation = Harness.AddRelation(_group, Harness.Parent, Harness.Subsidiary);
        var revenue = Harness.AddRelationMapping(relation, ConsolidationVocabulary.MappingRevenueCost);
        var balance = Harness.AddRelationMapping(relation, ConsolidationVocabulary.MappingReceivablePayable);
        _ = Harness.AddRelationMapping(Harness.AddRelation(Harness.AddGroup("Foreign"), Harness.Parent, Harness.Subsidiary));

        var inputs = await _fixtures.Loader.LoadAsync(_group, _fixtures.Period.Id, CancellationToken.None);

        Assert.Equal(["1000", "2000"], inputs.Mappings.Select(m => m.GroupAccountCode));
        var loaded = Assert.Single(inputs.Relations);
        Assert.Equal(relation, loaded.Relation);
        Assert.Equal([balance, revenue], loaded.Mappings);
    }

    [Fact]
    public async Task LoadAsync_KeepsTheDividendsOfTheYearBetweenMembers()
    {
        _ = Harness.AddMember(_group, Harness.Parent);
        _ = Harness.AddMember(_group, Harness.Subsidiary);
        var kept = Harness.AddDividend(_group, Harness.Parent, Harness.Subsidiary);
        Harness.Dividends.Items.Add(new IntragroupDividend(_group.Id, Harness.Parent.Id, Harness.Outsider.Id, new DateOnly(2026, 1, 15), 5m, Guid.NewGuid(), Guid.NewGuid()));
        Harness.Dividends.Items.Add(new IntragroupDividend(_group.Id, Harness.Outsider.Id, Harness.Parent.Id, new DateOnly(2026, 1, 15), 5m, Guid.NewGuid(), Guid.NewGuid()));
        Harness.Dividends.Items.Add(new IntragroupDividend(_group.Id, Harness.Parent.Id, Harness.Subsidiary.Id, new DateOnly(2025, 12, 31), 5m, Guid.NewGuid(), Guid.NewGuid()));
        Harness.Dividends.Items.Add(new IntragroupDividend(_group.Id, Harness.Parent.Id, Harness.Subsidiary.Id, new DateOnly(2026, 2, 1), 5m, Guid.NewGuid(), Guid.NewGuid()));
        _ = Harness.AddDividend(Harness.AddGroup("Other"), Harness.Parent, Harness.Subsidiary);

        var inputs = await _fixtures.Loader.LoadAsync(_group, _fixtures.Period.Id, CancellationToken.None);

        Assert.Equal(kept, Assert.Single(inputs.Dividends));
    }

    [Fact]
    public async Task LoadAsync_KeepsTheTransactionsUpToThePeriodBetweenMembersWithTheirRate()
    {
        _ = Harness.AddMember(_group, Harness.Parent);
        _ = Harness.AddMember(_group, Harness.Subsidiary);
        var euro = Harness.AddTransaction(_group, Harness.Parent, Harness.Subsidiary);
        var dollars = new IntragroupTransaction(_group.Id, Harness.Subsidiary.Id, Harness.Parent.Id, ConsolidationVocabulary.AssetFixed, new DateOnly(2025, 12, 20), Guid.NewGuid(), Guid.NewGuid());
        dollars.Describe(relationId: null, description: null, currency: "usd", salePrice: 10m, sellerCost: 5m, marginAmount: null);
        Harness.Transactions.Items.Add(dollars);
        Harness.Transactions.Items.Add(NewTransaction(Harness.Outsider.Id, Harness.Parent.Id, new DateOnly(2026, 1, 5)));
        Harness.Transactions.Items.Add(NewTransaction(Harness.Parent.Id, Harness.Outsider.Id, new DateOnly(2026, 1, 5)));
        Harness.Transactions.Items.Add(NewTransaction(Harness.Parent.Id, Harness.Subsidiary.Id, new DateOnly(2026, 2, 1)));
        _fixtures.AddRate("USD", "EUR", new DateOnly(2025, 12, 20), 0.9m);

        var inputs = await _fixtures.Loader.LoadAsync(_group, _fixtures.Period.Id, CancellationToken.None);

        Assert.Equal([dollars, euro], inputs.Transactions.Select(t => t.Transaction));
        Assert.Equal([0.9m, 1m], inputs.Transactions.Select(t => t.Rate));
    }

    [Fact]
    public async Task AcquisitionsAsync_TranslatesAtTheRateOfTheAcquisitionDateByDefault()
    {
        var chf = AddAcquisition(new DateOnly(2025, 6, 1), "chf");
        var plain = AddAcquisition(new DateOnly(2025, 7, 1), null);
        _ = AddAcquisition(new DateOnly(2026, 2, 1), "chf");
        var adjustment = Harness.AddAdjustment(chf, "9000");
        _ = Harness.AddAdjustment(chf, "1000");
        var impairment = Harness.AddImpairment(chf, 2025);
        _ = Harness.AddImpairment(plain, 2026);
        _fixtures.AddRate("CHF", "EUR", new DateOnly(2025, 6, 1), 1.02m);
        _fixtures.AddRate("CHF", "EUR", PeriodEnd, 1.05m);

        var rows = await _fixtures.Loader.AcquisitionsAsync(_group, PeriodEnd, CancellationToken.None);

        Assert.Equal([chf, plain], rows.Select(r => r.Acquisition));
        Assert.Equal([1.02m, 1m], rows.Select(r => r.Rate));
        Assert.Equal(["1000", "9000"], rows[0].Adjustments.Select(a => a.AccountCode));
        Assert.Contains(adjustment, rows[0].Adjustments);
        Assert.Equal(impairment, Assert.Single(rows[0].Impairments));
        Assert.Equal(2026, Assert.Single(rows[1].Impairments).FiscalYear);
    }

    [Fact]
    public async Task AcquisitionsAsync_TranslatesAtTheClosingRateWhenTheGroupSaysSo()
    {
        _group.SetPolicies(ConsolidationVocabulary.KeepDifference, ConsolidationVocabulary.GoodwillNone, ConsolidationVocabulary.ProRata, ConsolidationVocabulary.Closing, ConsolidationVocabulary.ConsolidationReserve);
        _ = AddAcquisition(new DateOnly(2025, 6, 1), "chf");
        _fixtures.AddRate("CHF", "EUR", new DateOnly(2025, 6, 1), 1.02m);
        _fixtures.AddRate("CHF", "EUR", PeriodEnd, 1.05m);

        var rows = await _fixtures.Loader.AcquisitionsAsync(_group, PeriodEnd, CancellationToken.None);

        Assert.Equal(1.05m, Assert.Single(rows).Rate);
    }

    [Fact]
    public async Task AcquisitionsAsync_RejectsANullGroup() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _fixtures.Loader.AcquisitionsAsync(null!, PeriodEnd, CancellationToken.None));

    private ConsolidationAcquisition AddAcquisition(DateOnly date, string? currency)
    {
        var acquisition = Harness.AddAcquisition(_group, Harness.Subsidiary, date);
        acquisition.Describe(cost: null, acquiredPercentage: null, currency, expectedFutureCharges: null, provisionReleaseYears: null);
        return acquisition;
    }

    private IntragroupTransaction NewTransaction(Guid seller, Guid buyer, DateOnly date)
    {
        var transaction = new IntragroupTransaction(_group.Id, seller, buyer, ConsolidationVocabulary.AssetInventory, date, Guid.NewGuid(), Guid.NewGuid());
        transaction.Describe(relationId: null, description: null, currency: null, salePrice: null, sellerCost: null, marginAmount: null);
        return transaction;
    }
}
