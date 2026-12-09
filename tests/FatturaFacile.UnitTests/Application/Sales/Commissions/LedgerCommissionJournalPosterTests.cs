// <copyright file="LedgerCommissionJournalPosterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Commissions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Commissions;

public sealed class LedgerCommissionJournalPosterTests
{
    private readonly PostingHarness _harness = new();

    [Fact]
    public async Task PostAsync_DebitsTheExpenseAndCreditsThePayableOnTheLastDayOfTheStatement()
    {
        var statement = Guid.NewGuid();

        var result = await Poster().PostAsync(Request(statement), CancellationToken.None);

        Assert.False(result.IsRefused);
        var entry = Assert.Single(_harness.Journals.Entries.Items);
        Assert.Equal(entry.Id, result.JournalEntryId);
        Assert.Equal((JournalTypes.CommissionStatementSource, statement, new DateOnly(2026, 3, 31)), (entry.SourceDocumentType, entry.SourceDocumentId, entry.PostingDate));
        Assert.Equal(150m, _harness.Journals.Lines.Items.Single(l => l.AccountId == _harness.Journals.Debit.Id).DebitAmount);
        Assert.Equal(150m, _harness.Journals.Lines.Items.Single(l => l.AccountId == _harness.Journals.Credit.Id).CreditAmount);
    }

    [Fact]
    public async Task PostAsync_NamesTheEntryAfterThePeriodAndNumbersIt()
    {
        _ = await Poster().PostAsync(Request(Guid.NewGuid()), CancellationToken.None);

        var entry = Assert.Single(_harness.Journals.Entries.Items);
        Assert.Equal(("Commissions 2026-01-01 / 2026-03-31", "Commissions 2026-01-01 / 2026-03-31"), (entry.Description, entry.DocumentNumber));
        Assert.StartsWith("COMMISSION-", entry.EntryNumber, StringComparison.Ordinal);
        Assert.Equal(["Commission expense", "Commissions payable"], _harness.Journals.Lines.Items.OrderBy(l => l.LineNumber).Select(l => l.Description));
        Assert.NotNull(entry.JournalNumber);
    }

    [Fact]
    public async Task PostAsync_ANegativeStatementBooksTheOppositeSides()
    {
        var result = await Poster().PostAsync(Request(Guid.NewGuid()) with { Amount = -40.004m }, CancellationToken.None);

        Assert.False(result.IsRefused);
        Assert.Equal(40m, _harness.Journals.Lines.Items.Single(l => l.AccountId == _harness.Journals.Debit.Id).CreditAmount);
        Assert.Equal(40m, _harness.Journals.Lines.Items.Single(l => l.AccountId == _harness.Journals.Credit.Id).DebitAmount);
    }

    [Fact]
    public async Task PostAsync_KeepsTheStatementWaitingWithoutAnExchangeRate()
    {
        var result = await Poster().PostAsync(Request(Guid.NewGuid()) with { Currency = "JPY" }, CancellationToken.None);

        Assert.True(result.IsRefused);
        Assert.Contains("exchange rate", result.RefusalReason, StringComparison.Ordinal);
        Assert.Empty(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task PostAsync_BooksAStatementOnlyOnce()
    {
        var statement = Guid.NewGuid();

        var first = await Poster().PostAsync(Request(statement), CancellationToken.None);
        var second = await Poster().PostAsync(Request(statement), CancellationToken.None);

        Assert.Equal(first.JournalEntryId, second.JournalEntryId);
        Assert.Single(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task PostAsync_RefusesWithoutTheExpenseAccount()
    {
        var result = await Poster().PostAsync(Request(Guid.NewGuid()) with { ExpenseAccountId = null }, CancellationToken.None);

        Assert.Equal(LedgerCommissionJournalPoster.MissingExpenseAccountReason, result.RefusalReason);
        Assert.Empty(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task PostAsync_RefusesWithoutThePayableAccount()
    {
        var result = await Poster().PostAsync(Request(Guid.NewGuid()) with { PayableAccountId = null }, CancellationToken.None);

        Assert.Equal(LedgerCommissionJournalPoster.MissingPayableAccountReason, result.RefusalReason);
    }

    [Fact]
    public async Task PostAsync_RefusesAnAccountThatIsNotInTheChart()
    {
        var result = await Poster().PostAsync(Request(Guid.NewGuid()) with { ExpenseAccountId = Guid.NewGuid() }, CancellationToken.None);

        Assert.True(result.IsRefused);
        Assert.StartsWith("Commission posting refused: ", result.RefusalReason, StringComparison.Ordinal);
        Assert.Contains("does not belong to the chart of accounts", result.RefusalReason, StringComparison.Ordinal);
    }

    [Fact]
    public async Task PostAsync_RefusesADateWithoutAnOpenFiscalPeriod()
    {
        var result = await Poster().PostAsync(Request(Guid.NewGuid()) with { PostingDate = new DateOnly(2035, 1, 31) }, CancellationToken.None);

        Assert.True(result.IsRefused);
        Assert.Empty(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task PostAsync_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Poster().PostAsync(null!, CancellationToken.None));

    private LedgerCommissionJournalPoster Poster() => new(_harness.Poster);

    private CommissionJournalRequest Request(Guid statement) =>
        new(statement, new DateOnly(2026, 3, 31), new DateOnly(2026, 1, 1), "EUR", 150m, _harness.Journals.Debit.Id, _harness.Journals.Credit.Id);
}
