// <copyright file="TenantScopedMemberLedgerReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class TenantScopedMemberLedgerReaderTests
{
    private readonly ReportHarness _harness = new();
    private readonly Mock<ITenantProvider> _tenants = new();
    private readonly Mock<ICompanyBranchProvider> _companies = new();

    [Fact]
    public async Task ReadAsync_ReadsBalanceSheetAccountsCumulativeAndIncomeAccountsForTheYearOnly()
    {
        _ = _harness.AddPair(new DateOnly(2025, 1, 5), _harness.Cash, _harness.Capital, 500m);
        _ = _harness.AddPair(new DateOnly(2025, 6, 5), _harness.Cash, _harness.Sales, 100m);
        _ = _harness.AddPair(new DateOnly(2026, 2, 5), _harness.Cash, _harness.Sales, 300m);
        _ = _harness.AddPair(new DateOnly(2026, 3, 5), _harness.Expense, _harness.Cash, 50m);
        _ = _harness.AddPair(new DateOnly(2026, 4, 5), _harness.Wip, _harness.Payable, 20m);
        _ = _harness.AddPair(new DateOnly(2026, 4, 6), _harness.Payable, _harness.Wip, 20m);
        _ = _harness.AddEntry(
            new DateOnly(2026, 12, 31),
            [new Leg(_harness.Sales, Debit: 300m), new Leg(_harness.Expense, Credit: 50m), new Leg(_harness.Capital, Credit: 250m)],
            journalType: JournalTypes.Closing);
        _ = _harness.AddPair(new DateOnly(2027, 1, 5), _harness.Cash, _harness.Capital, 999m);

        var ledger = await Reader().ReadAsync(_harness.Ledger.Tenant.Id, new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), CancellationToken.None);

        Assert.Equal("EUR", ledger.Currency);
        Assert.Equal(["1100", "3000", "4000", "6000"], ledger.Accounts.Select(a => a.AccountCode));
        Assert.Equal([850m, -750m, -300m, 50m], ledger.Accounts.Select(a => a.Net));
        Assert.Equal(_harness.Cash.Id, ledger.Accounts[0].AccountId);
        Assert.Equal(_harness.Cash.Name, ledger.Accounts[0].AccountName);
        Assert.Equal("asset", ledger.Accounts[0].AccountType);
    }

    [Fact]
    public async Task ReadAsync_ReadsInTheScopeOfTheMemberAndPutsTheCallerBack()
    {
        var own = Guid.NewGuid();
        _ = _tenants.SetupGet(t => t.TenantId).Returns(own);
        var member = Guid.NewGuid();

        _ = await Reader().ReadAsync(member, new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), CancellationToken.None);

        _tenants.Verify(t => t.SetTenant(member), Times.Once);
        _tenants.Verify(t => t.SetTenant(own), Times.Once);
    }

    [Fact]
    public async Task ReadAsync_UsesTheDefaultCurrencyOfTheMember()
    {
        var swiss = new Tenant("Swiss", "Swiss AG", "CH", "chf");
        _harness.Ledger.Tenants.Items.Add(swiss);

        var ledger = await Reader().ReadAsync(swiss.Id, new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), CancellationToken.None);

        Assert.Equal("CHF", ledger.Currency);
        Assert.DoesNotContain(ledger.Accounts, a => a.Net == 0m);
    }

    [Fact]
    public async Task ReadAsync_FallsBackToEuroForAnUnknownTenant()
    {
        var ledger = await Reader().ReadAsync(Guid.NewGuid(), new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), CancellationToken.None);

        Assert.Equal("EUR", ledger.Currency);
        Assert.Empty(ledger.Accounts);
    }

    private TenantScopedMemberLedgerReader Reader() =>
        new(new MemberTenantScope(_tenants.Object, _companies.Object), _harness.Reader, _harness.Ledger.Tenants);
}
