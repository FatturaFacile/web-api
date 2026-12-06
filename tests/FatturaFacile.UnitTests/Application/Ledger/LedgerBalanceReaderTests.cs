// <copyright file="LedgerBalanceReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class LedgerBalanceReaderTests
{
    private static readonly DateOnly March = new(2026, 3, 31);

    private readonly JournalHarness _harness = new();

    [Fact]
    public async Task IncomeMovementsAsync_SumsThePostedIncomeAccountsOfTheBook()
    {
        _ = await _harness.PostAsync(March, 100m);
        _ = await _harness.PostAsync(new DateOnly(2026, 4, 1), 50m);
        _ = await _harness.PostAsync(new DateOnly(2026, 4, 1), 7m, JournalStatuses.Draft);
        _ = await _harness.Posting.CreateAndPostAsync(_harness.Request(March, 9m) with { LedgerType = JournalTypes.TaxLedger }, actor: null, CancellationToken.None);

        var rows = await _harness.Balances.IncomeMovementsAsync(new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), JournalTypes.StatutoryLedger, CancellationToken.None);

        var revenue = Assert.Single(rows);
        Assert.Equal(("4000", LedgerAccountTypes.Revenue, 0m, 150m), (revenue.AccountCode, revenue.AccountType, revenue.Debit, revenue.Credit));
    }

    [Fact]
    public async Task IncomeMovementsAsync_LeavesOutTheDatesOutsideTheRangeAndTheOpeningAndClosingEntries()
    {
        _ = await _harness.PostAsync(March, 100m);
        _ = await _harness.PostAsync(new DateOnly(2026, 6, 1), 40m);
        _ = await _harness.Posting.CreateAndPostAsync(_harness.Request(March, 11m) with { JournalType = JournalTypes.Opening }, actor: null, CancellationToken.None);
        _ = await _harness.Posting.CreateAndPostAsync(_harness.Request(March, 12m) with { SourceDocumentType = JournalTypes.YearEndClosingSource }, actor: null, CancellationToken.None);

        var rows = await _harness.Balances.IncomeMovementsAsync(new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), JournalTypes.StatutoryLedger, CancellationToken.None);

        Assert.Equal(100m, Assert.Single(rows).Credit);
    }

    [Fact]
    public async Task ClosedBalancesAsync_SumsTheBalanceSheetAccountsUpToTheDate()
    {
        _ = await _harness.PostAsync(March, 100m);
        _ = await _harness.PostAsync(new DateOnly(2026, 9, 1), 30m);

        var rows = await _harness.Balances.ClosedBalancesAsync(new DateOnly(2026, 6, 30), JournalTypes.StatutoryLedger, CancellationToken.None);

        var asset = Assert.Single(rows);
        Assert.Equal(("1100", 100m, 0m), (asset.AccountCode, asset.Debit, asset.Credit));
    }

    [Fact]
    public async Task ClosedBalancesAsync_LeavesOutTheOpeningEntriesOfTheYear()
    {
        _ = await _harness.Posting.CreateAndPostAsync(_harness.Request(March, 100m) with { JournalType = JournalTypes.Opening }, actor: null, CancellationToken.None);

        var rows = await _harness.Balances.ClosedBalancesAsync(new DateOnly(2026, 12, 31), JournalTypes.StatutoryLedger, CancellationToken.None);

        Assert.Empty(rows);
    }

    [Fact]
    public void AccountTypes_SplitTheIncomeStatementFromTheBalanceSheet()
    {
        Assert.Empty(LedgerBalanceReader.IncomeTypes.Intersect(LedgerBalanceReader.BalanceSheetTypes, StringComparer.Ordinal));
        Assert.Contains(LedgerAccountTypes.Revenue, LedgerBalanceReader.IncomeTypes);
        Assert.Contains(LedgerAccountTypes.Equity, LedgerBalanceReader.BalanceSheetTypes);
    }
}
