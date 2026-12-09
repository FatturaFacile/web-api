// <copyright file="LedgerProvisionJournalPosterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Receivables.Analytics;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables;

public sealed class LedgerProvisionJournalPosterTests
{
    private readonly PostingHarness _harness = new();

    [Fact]
    public async Task PostAsync_AnIncreaseDebitsTheExpenseAndCreditsTheProvision()
    {
        var (expense, provision) = Roles();
        var posting = Guid.NewGuid();

        var entryId = await Poster().PostAsync(new ProvisionJournalRequest(posting, new DateOnly(2026, 6, 30), "EUR", 80m), CancellationToken.None);

        var entry = Assert.Single(_harness.Journals.Entries.Items);
        Assert.Equal(entry.Id, entryId);
        Assert.Equal(("receivable_provision", posting), (entry.SourceDocumentType, entry.SourceDocumentId));
        Assert.Equal((JournalTypes.Adjusting, "Bad debt provision at 2026-06-30 (increase)"), (entry.JournalType, entry.Description));
        Assert.Equal((80m, -80m), (_harness.NetDebit(expense), _harness.NetDebit(provision)));
    }

    [Fact]
    public async Task PostAsync_AReleaseDebitsTheProvisionAndCreditsTheExpense()
    {
        var (expense, provision) = Roles();

        _ = await Poster().PostAsync(new ProvisionJournalRequest(Guid.NewGuid(), new DateOnly(2026, 6, 30), "EUR", -30m), CancellationToken.None);

        Assert.Equal((-30m, 30m), (_harness.NetDebit(expense), _harness.NetDebit(provision)));
    }

    [Fact]
    public async Task EnsureReadyAsync_AcceptsConfiguredAccountsInAnOpenPeriod()
    {
        _ = Roles();

        await Poster().EnsureReadyAsync(new DateOnly(2026, 6, 30), CancellationToken.None);

        Assert.Empty(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task EnsureReadyAsync_RefusesOnTheAccountsFieldWithoutRolesOrPeriod()
    {
        var withoutRoles = await Assert.ThrowsAsync<RequestValidationException>(() => Poster().EnsureReadyAsync(new DateOnly(2026, 6, 30), CancellationToken.None));
        _ = Roles();
        var withoutPeriod = await Assert.ThrowsAsync<RequestValidationException>(() => Poster().EnsureReadyAsync(new DateOnly(2035, 6, 30), CancellationToken.None));

        Assert.Equal("accounts", Assert.Single(withoutRoles.Errors.Keys));
        Assert.Equal("accounts", Assert.Single(withoutPeriod.Errors.Keys));
    }

    [Fact]
    public async Task PostAsync_BooksAPostingOnlyOnce()
    {
        _ = Roles();
        var request = new ProvisionJournalRequest(Guid.NewGuid(), new DateOnly(2026, 6, 30), "EUR", 80m);

        var first = await Poster().PostAsync(request, CancellationToken.None);
        var second = await Poster().PostAsync(request, CancellationToken.None);

        Assert.Equal(first, second);
        Assert.Single(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task PostAsync_RefusesWithoutTheExpenseRole() =>
        await Assert.ThrowsAsync<RequestValidationException>(() => Poster().PostAsync(new ProvisionJournalRequest(Guid.NewGuid(), new DateOnly(2026, 6, 30), "EUR", 80m), CancellationToken.None));

    [Fact]
    public async Task PostAsync_RefusesWithoutTheProvisionRole()
    {
        _ = _harness.AddRole(PostingAccountRoles.BadDebtExpense, "6800", LedgerAccountTypes.Expense);

        await Assert.ThrowsAsync<RequestValidationException>(() => Poster().PostAsync(new ProvisionJournalRequest(Guid.NewGuid(), new DateOnly(2026, 6, 30), "EUR", 80m), CancellationToken.None));
    }

    [Fact]
    public async Task PostAsync_RefusesADateWithoutAnOpenFiscalPeriod()
    {
        _ = Roles();

        await Assert.ThrowsAsync<RequestValidationException>(() => Poster().PostAsync(new ProvisionJournalRequest(Guid.NewGuid(), new DateOnly(2035, 6, 30), "EUR", 80m), CancellationToken.None));
    }

    [Fact]
    public async Task PostAsync_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Poster().PostAsync(null!, CancellationToken.None));

    private LedgerProvisionJournalPoster Poster() => new(_harness.Poster, _harness.Journals.PostingAccounts, _harness.Journals.Periods);

    private (LedgerAccount Expense, LedgerAccount Provision) Roles() =>
        (_harness.AddRole(PostingAccountRoles.BadDebtExpense, "6800", LedgerAccountTypes.Expense), _harness.AddRole(PostingAccountRoles.BadDebtProvision, "1190"));
}
