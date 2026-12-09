// <copyright file="ErarioLedgerReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Accounting;
using FatturaFacile.Application.Features.VatCompliance;
using FatturaFacile.Application.VatCompliance;
using FatturaFacile.Domain.Accounting;
using FatturaFacile.Domain.Entities;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Accounting;

/// <summary>
/// The Erario c/IVA movements are read from the module journal.
/// </summary>
public sealed class ErarioLedgerReaderTests : IDisposable
{
    private static readonly DateTime Day = new(2026, 6, 15, 0, 0, 0, DateTimeKind.Unspecified);

    private readonly DesktopStore _store = new();

    private JournalHarness Journals => _store.Posting.Journals;

    [Theory]
    [InlineData("2200", "Whatever", true)]
    [InlineData("9999", "Erario c/IVA", true)]
    [InlineData("9999", "IVA dovuta", true)]
    [InlineData("9999", "Erario", false)]
    [InlineData("9999", "Cassa", false)]
    public void IsErarioAccount_MatchesTheVatPayableCodeOrName(string code, string name, bool expected)
    {
        var account = _store.Posting.Ledger.AddAccount(code);
        account.Rename(name);

        Assert.Equal(expected, ErarioLedgerReader.IsErarioAccount(account));
    }

    [Fact]
    public void IsErarioAccount_NullAccount_Throws() =>
        Assert.Throws<ArgumentNullException>(() => ErarioLedgerReader.IsErarioAccount(null!));

    [Fact]
    public async Task ReadAsync_NullRepositories_Throw()
    {
        var accounts = _store.Posting.Ledger.Accounts;

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => ErarioLedgerReader.ReadAsync(null!, Journals.Entries, Journals.Lines, 2026, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => ErarioLedgerReader.ReadAsync(accounts, null!, Journals.Lines, 2026, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => ErarioLedgerReader.ReadAsync(accounts, Journals.Entries, null!, 2026, CancellationToken.None));
    }

    [Fact]
    public async Task ReadAsync_WithoutAnErarioAccount_ReportsItMissing()
    {
        var ledger = await ErarioLedgerReader.ReadAsync(_store.Posting.Ledger.Accounts, Journals.Entries, Journals.Lines, 2026, CancellationToken.None);

        Assert.False(ledger.AccountFound);
        Assert.Empty(ledger.Movements);
    }

    [Fact]
    public async Task ReadAsync_SumsThePostedCreditsMinusDebitsOfTheYear()
    {
        var erario = _store.Posting.Ledger.AddAccount("2200", type: LedgerAccountTypes.Liability);
        await Book(erario, credit: 22m, Day);
        await Book(erario, credit: 5m, Day.AddDays(3));
        await Book(erario, credit: 99m, Day.AddYears(1));
        _ = await _store.Journal.CreateAsync(Lines(erario, 40m, Day, post: false), CancellationToken.None);
        var debitSide = await _store.Journal.CreateAsync(Lines(erario, -3m, Day.AddDays(4), post: true), CancellationToken.None);

        var ledger = await ErarioLedgerReader.ReadAsync(_store.Posting.Ledger.Accounts, Journals.Entries, Journals.Lines, 2026, CancellationToken.None);

        Assert.True(ledger.AccountFound);
        Assert.Equal(3, ledger.Movements.Count);
        Assert.Equal(24m, ledger.Total());
        Assert.Equal(27m, ledger.Between(Day, Day.AddDays(3)));
        Assert.NotEqual(Guid.Empty, debitSide.Id);
    }

    [Fact]
    public async Task ReadAsync_CountsAReversedEntryAndItsReversalAsNothing()
    {
        var erario = _store.Posting.Ledger.AddAccount("2200", type: LedgerAccountTypes.Liability);
        var entry = await _store.Journal.CreateAsync(Lines(erario, 30m, Day, post: true), CancellationToken.None);
        _ = await _store.Journal.ReverseAsync(entry.Id, Day.AddDays(1), "undo", CancellationToken.None);

        var ledger = await ErarioLedgerReader.ReadAsync(_store.Posting.Ledger.Accounts, Journals.Entries, Journals.Lines, 2026, CancellationToken.None);

        Assert.Equal(2, ledger.Movements.Count);
        Assert.Equal(0m, ledger.Total());
    }

    [Fact]
    public async Task ReconciliationHandlers_ReadTheModuleJournal()
    {
        var erario = _store.Posting.Ledger.AddAccount("2200", type: LedgerAccountTypes.Liability);
        await Book(erario, credit: 22m, Day);
        _store.Typed<VatReturn>().Items.Add(new VatReturn { Country = "IT", PeriodFrom = new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Unspecified), PeriodTo = new DateTime(2026, 6, 30, 0, 0, 0, DateTimeKind.Unspecified), InputVat = 0m });
        var accounts = _store.Posting.Ledger.Accounts;

        var erarioResult = await new GetErarioReconciliationQueryHandler(_store, accounts, Journals.Entries, Journals.Lines).Handle(new GetErarioReconciliationQuery(2026), CancellationToken.None);
        var annualResult = await new GetAnnualVatReconciliationQueryHandler(_store, accounts, Journals.Entries, Journals.Lines).Handle(new GetAnnualVatReconciliationQuery(2026), CancellationToken.None);

        Assert.True(erarioResult.AccountFound);
        Assert.Equal(2026, erarioResult.Year);
        Assert.Equal(2026, annualResult.Year);
        Assert.Equal(22m, erarioResult.TotalLedger);
    }

    [Fact]
    public Task ReconciliationHandlers_NullRequest_Throws() =>
        Task.WhenAll(
            Assert.ThrowsAsync<ArgumentNullException>(() => new GetErarioReconciliationQueryHandler(_store, _store.Posting.Ledger.Accounts, Journals.Entries, Journals.Lines).Handle(null!, CancellationToken.None)),
            Assert.ThrowsAsync<ArgumentNullException>(() => new GetAnnualVatReconciliationQueryHandler(_store, _store.Posting.Ledger.Accounts, Journals.Entries, Journals.Lines).Handle(null!, CancellationToken.None)));

    /// <inheritdoc/>
    public void Dispose() => _store.Dispose();

    private DesktopJournalRequest Lines(LedgerAccount erario, decimal credit, DateTime date, bool post) =>
        credit >= 0m
            ? new DesktopJournalRequest(date, "VAT", LedgerBook.Statutory, [new JournalLineInput(Journals.Debit.Id, credit, 0m), new JournalLineInput(erario.Id, 0m, credit)], post, "manual")
            : new DesktopJournalRequest(date, "VAT", LedgerBook.Statutory, [new JournalLineInput(Journals.Credit.Id, 0m, -credit), new JournalLineInput(erario.Id, -credit, 0m)], post, "manual");

    private async Task Book(LedgerAccount erario, decimal credit, DateTime date) =>
        _ = await _store.Journal.CreateAsync(Lines(erario, credit, date, post: true), CancellationToken.None);
}
