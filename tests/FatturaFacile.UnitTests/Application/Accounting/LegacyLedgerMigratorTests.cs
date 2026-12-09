// <copyright file="LegacyLedgerMigratorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Accounting;
using FatturaFacile.Domain.Entities;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Accounting;

/// <summary>
/// The legacy desktop general ledger rows move into the module chart and journal, once.
/// </summary>
public sealed class LegacyLedgerMigratorTests : IDisposable
{
    private static readonly DateTime Day = new(2026, 6, 15, 0, 0, 0, DateTimeKind.Unspecified);

    private readonly DesktopStore _store = new();

    private JournalHarness Journals => _store.Posting.Journals;

    [Theory]
    [InlineData("asset", "debit", "asset")]
    [InlineData("Revenue", "credit", "revenue")]
    [InlineData("cost", "debit", "expense")]
    [InlineData("costs", "debit", "expense")]
    [InlineData("income", "credit", "revenue")]
    [InlineData("revenues", "credit", "revenue")]
    [InlineData("payable", "credit", "liability")]
    [InlineData("payables", "credit", "liability")]
    [InlineData("receivable", "debit", "asset")]
    [InlineData("receivables", "debit", "asset")]
    [InlineData("other", "credit", "liability")]
    [InlineData(null, "debit", "asset")]
    [InlineData("", null, "asset")]
    public void MapAccountType_KeepsTheModuleTypesAndTranslatesTheOthers(string? legacy, string? normal, string expected) =>
        Assert.Equal(expected, LegacyLedgerMigrator.MapAccountType(legacy, normal));

    [Theory]
    [InlineData("credit", "credit")]
    [InlineData(" CREDIT ", "credit")]
    [InlineData("debit", "debit")]
    [InlineData("other", "debit")]
    [InlineData(null, "debit")]
    public void MapNormalBalance_IsDebitUnlessCredit(string? legacy, string expected) =>
        Assert.Equal(expected, LegacyLedgerMigrator.MapNormalBalance(legacy));

    [Theory]
    [InlineData("revenue", "asset", "revenue")]
    [InlineData("asset", "liability", "liability")]
    [InlineData("asset", "asset", "asset")]
    [InlineData("cost", "cost", "expense")]
    [InlineData("expense", "cost", "expense")]
    [InlineData("", "", "asset")]
    public void ResolveAccountType_TakesTheTypeColumnThatIsNotTheDefault(string type, string accountType, string expected) =>
        Assert.Equal(expected, LegacyLedgerMigrator.ResolveAccountType(new ChartOfAccount { Type = type, AccountType = accountType, NormalBalance = "debit" }));

    [Fact]
    public void ResolveAccountType_NullAccount_Throws() =>
        Assert.Throws<ArgumentNullException>(() => LegacyLedgerMigrator.ResolveAccountType(null!));

    [Fact]
    public async Task Migrate_NothingToMove_ReturnsTheEmptyResult()
    {
        var result = await _store.Migrator.MigrateAsync(CancellationToken.None);

        Assert.Same(LegacyLedgerMigrationResult.Empty, result);
        Assert.True(result.IsComplete);
    }

    [Fact]
    public async Task Migrate_AccountsWithoutEntries_TakesOverTheChart()
    {
        _ = Account("7000", "cost", "debit");
        _ = Account("1100", "asset", "debit");

        var result = await _store.Migrator.MigrateAsync(CancellationToken.None);

        Assert.Equal(1, result.AccountsCreated);
        var created = Journals.Ledger.Accounts.Items.Single(a => string.Equals(a.AccountCode, "7000", StringComparison.Ordinal));
        Assert.Equal((LedgerAccountTypes.Expense, NormalBalances.Debit, "it_general_ledger"), (created.AccountType, created.NormalBalance, created.Standard));
        Assert.Single(Journals.Ledger.Accounts.Items, a => string.Equals(a.AccountCode, "1100", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Migrate_BooksThePostedAndTheDraftEntries()
    {
        var cash = Account("1100", "asset", "debit");
        var cost = Account("7000", "cost", "debit");
        var posted = Entry("PN-1", Day, locked: true, (cash, 0m, 80m), (cost, 80m, 0m));
        var draft = Entry("PN-2", Day.AddDays(1), locked: false, (cash, 10m, 0m), (cost, 0m, 10m));

        var result = await _store.Migrator.MigrateAsync(CancellationToken.None);

        Assert.True(result.IsComplete);
        Assert.Equal((1, 2, 0, 0), (result.AccountsCreated, result.EntriesMigrated, result.EntriesAlreadyMigrated, result.ReversalsLinked));
        var migratedPosted = Journals.Entries.Items.Single(e => e.SourceDocumentId == posted.Id);
        var migratedDraft = Journals.Entries.Items.Single(e => e.SourceDocumentId == draft.Id);
        Assert.Equal((JournalTypes.LegacyGeneralLedgerSource, "PN-1", JournalStatuses.Posted), (migratedPosted.SourceDocumentType, migratedPosted.EntryNumber, migratedPosted.Status));
        Assert.Equal((JournalStatuses.Draft, "PN-2"), (migratedDraft.Status, migratedDraft.EntryNumber));
        Assert.Equal(new DateOnly(2026, 6, 15), migratedPosted.PostingDate);
        var lines = Journals.Lines.Items.Where(l => l.JournalEntryId == migratedPosted.Id).OrderBy(l => l.LineNumber).ToList();
        Assert.Equal([0m, 80m], lines.Select(l => l.DebitAmount).Order());
        Assert.Equal(Journals.Ledger.Accounts.Items.Single(a => string.Equals(a.AccountCode, "7000", StringComparison.Ordinal)).Id, lines.Single(l => l.DebitAmount == 80m).AccountId);
    }

    [Fact]
    public async Task Migrate_IsIdempotent()
    {
        var cash = Account("1100", "asset", "debit");
        var cost = Account("7000", "cost", "debit");
        _ = Entry("PN-1", Day, locked: true, (cash, 0m, 80m), (cost, 80m, 0m));
        _ = await _store.Migrator.MigrateAsync(CancellationToken.None);
        var entries = Journals.Entries.Items.Count;
        var accounts = Journals.Ledger.Accounts.Items.Count;

        var second = await _store.Migrator.MigrateAsync(CancellationToken.None);

        Assert.Equal((0, 0, 1, 0), (second.AccountsCreated, second.EntriesMigrated, second.EntriesAlreadyMigrated, second.ReversalsLinked));
        Assert.Equal(entries, Journals.Entries.Items.Count);
        Assert.Equal(accounts, Journals.Ledger.Accounts.Items.Count);
    }

    [Fact]
    public async Task Migrate_ReportsTheEntriesItCannotMoveAndKeepsGoing()
    {
        var cash = Account("1100", "asset", "debit");
        var cost = Account("7000", "cost", "debit");
        var strangerAccount = new ChartOfAccount { Code = "9999", AccountCode = "9999", Name = "Not in the chart" };
        _ = Entry("PN-OK", Day, locked: true, (cash, 0m, 5m), (cost, 5m, 0m));
        _ = Entry("PN-EMPTY", Day, locked: true);
        _ = Entry("PN-SKEW", Day, locked: true, (cash, 0m, 5m), (cost, 4m, 0m));
        _ = Entry("PN-STRANGER", Day, locked: true, (cash, 0m, 5m), (strangerAccount, 5m, 0m));
        _ = Journals.Ledger.AddCalendarYear(2024, closed: true);
        _ = Entry("PN-CLOSED", new DateTime(2024, 3, 1, 0, 0, 0, DateTimeKind.Unspecified), locked: true, (cash, 0m, 5m), (cost, 5m, 0m));

        var result = await _store.Migrator.MigrateAsync(CancellationToken.None);

        Assert.False(result.IsComplete);
        Assert.Equal(1, result.EntriesMigrated);
        Assert.Equal(4, result.Problems.Count);
        Assert.Contains(result.Problems, p => p.Contains("PN-EMPTY", StringComparison.Ordinal) && p.Contains("no line", StringComparison.Ordinal));
        Assert.Contains(result.Problems, p => p.Contains("PN-SKEW", StringComparison.Ordinal) && p.Contains("not balanced", StringComparison.Ordinal));
        Assert.Contains(result.Problems, p => p.Contains("PN-STRANGER", StringComparison.Ordinal) && p.Contains("not in the chart", StringComparison.Ordinal));
        Assert.Contains(result.Problems, p => p.Contains("PN-CLOSED", StringComparison.Ordinal));
        Assert.Equal("PN-OK", Assert.Single(Journals.Entries.Items).EntryNumber);
    }

    [Fact]
    public async Task Migrate_GivesANewNumberToABlankOrRepeatedOne()
    {
        var cash = Account("1100", "asset", "debit");
        var cost = Account("7000", "cost", "debit");
        _ = Entry("PN-1", Day, locked: true, (cash, 0m, 5m), (cost, 5m, 0m));
        _ = Entry("PN-1", Day.AddDays(1), locked: true, (cash, 0m, 6m), (cost, 6m, 0m));
        _ = Entry(string.Empty, Day.AddDays(2), locked: true, (cash, 0m, 7m), (cost, 7m, 0m));

        var result = await _store.Migrator.MigrateAsync(CancellationToken.None);

        Assert.True(result.IsComplete);
        var numbers = Journals.Entries.Items.Select(e => e.EntryNumber).ToList();
        Assert.Equal(3, numbers.Distinct(StringComparer.Ordinal).Count());
        Assert.Contains("PN-1", numbers);
        Assert.Equal(2, numbers.Count(n => n.StartsWith("LG-", StringComparison.Ordinal)));
    }

    [Fact]
    public async Task Migrate_OpensTheFiscalYearOfAnEntryThatHasNone()
    {
        var cash = Account("1100", "asset", "debit");
        var cost = Account("7000", "cost", "debit");
        _ = Entry("PN-1", new DateTime(2025, 2, 3, 0, 0, 0, DateTimeKind.Unspecified), locked: true, (cash, 0m, 5m), (cost, 5m, 0m));

        var result = await _store.Migrator.MigrateAsync(CancellationToken.None);

        Assert.Equal(1, result.EntriesMigrated);
        Assert.Contains(Journals.Ledger.FiscalYears.Items, y => string.Equals(y.YearCode, "FY2025", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Migrate_RestoresTheReversalLinks()
    {
        var cash = Account("1100", "asset", "debit");
        var cost = Account("7000", "cost", "debit");
        var original = Entry("PN-1", Day, locked: true, (cash, 0m, 5m), (cost, 5m, 0m));
        var reversal = Entry("PN-2", Day.AddDays(1), locked: true, (cash, 5m, 0m), (cost, 0m, 5m));
        reversal.ReversalOfEntryId = original.Id;

        var first = await _store.Migrator.MigrateAsync(CancellationToken.None);
        var second = await _store.Migrator.MigrateAsync(CancellationToken.None);

        var migratedOriginal = Journals.Entries.Items.Single(e => e.SourceDocumentId == original.Id);
        var migratedReversal = Journals.Entries.Items.Single(e => e.SourceDocumentId == reversal.Id);
        Assert.Equal(1, first.ReversalsLinked);
        Assert.Equal(0, second.ReversalsLinked);
        Assert.Equal(JournalStatuses.Reversed, migratedOriginal.Status);
        Assert.Equal(migratedReversal.Id, migratedOriginal.ReversalJournalEntryId);
        Assert.Equal(JournalTypes.Reversing, migratedReversal.JournalType);
        Assert.Equal(migratedOriginal.Id, migratedReversal.ReversalJournalEntryId);
    }

    [Fact]
    public async Task Migrate_LeavesADraftOriginalUnlinked()
    {
        var cash = Account("1100", "asset", "debit");
        var cost = Account("7000", "cost", "debit");
        var original = Entry("PN-1", Day, locked: false, (cash, 0m, 5m), (cost, 5m, 0m));
        var reversal = Entry("PN-2", Day.AddDays(1), locked: true, (cash, 5m, 0m), (cost, 0m, 5m));
        reversal.ReversalOfEntryId = original.Id;

        var result = await _store.Migrator.MigrateAsync(CancellationToken.None);

        Assert.Equal(0, result.ReversalsLinked);
        Assert.Equal(JournalStatuses.Draft, Journals.Entries.Items.Single(e => e.SourceDocumentId == original.Id).Status);
    }

    [Fact]
    public async Task Migrate_UsesTheCodeWhenTheAccountCodeIsMissingAndSkipsAccountsWithoutCode()
    {
        var cash = new ChartOfAccount { Code = " 1100 ", AccountCode = null, Name = "Cash" };
        var cost = new ChartOfAccount { Code = "7000", AccountCode = " ", Name = string.Empty, AccountType = "cost" };
        var nameless = new ChartOfAccount { Code = null, AccountCode = null, Name = "No code" };
        _store.Typed<ChartOfAccount>().Items.Add(cash);
        _store.Typed<ChartOfAccount>().Items.Add(cost);
        _store.Typed<ChartOfAccount>().Items.Add(nameless);
        _ = Entry("PN-1", Day, locked: true, (cash, 0m, 5m), (cost, 5m, 0m));

        var result = await _store.Migrator.MigrateAsync(CancellationToken.None);

        Assert.True(result.IsComplete);
        Assert.Equal(1, result.AccountsCreated);
        Assert.Equal("7000", Journals.Ledger.Accounts.Items.Single(a => string.Equals(a.AccountCode, "7000", StringComparison.Ordinal)).Name);
        Assert.Equal(1, result.EntriesMigrated);
    }

    /// <inheritdoc/>
    public void Dispose() => _store.Dispose();

    private ChartOfAccount Account(string code, string type, string normal)
    {
        var account = new ChartOfAccount { Code = code, AccountCode = code, Name = "Account " + code, AccountType = type, NormalBalance = normal, Standard = "it_general_ledger" };
        _store.Typed<ChartOfAccount>().Items.Add(account);
        return account;
    }

    private GeneralLedgerEntry Entry(string number, DateTime date, bool locked, params (ChartOfAccount Account, decimal Debit, decimal Credit)[] lines)
    {
        var entry = new GeneralLedgerEntry { EntryNumber = number, PostingDate = date, DocumentDate = date, Description = "Legacy " + number, IsLocked = locked };
        _store.Typed<GeneralLedgerEntry>().Items.Add(entry);
        var lineNumber = 1;
        foreach (var (account, debit, credit) in lines)
        {
            _store.Typed<GeneralLedgerLine>().Items.Add(new GeneralLedgerLine { GeneralLedgerEntryId = entry.Id, AccountId = account.Id, LineNumber = lineNumber++, Debit = debit, Credit = credit });
        }

        return entry;
    }
}
