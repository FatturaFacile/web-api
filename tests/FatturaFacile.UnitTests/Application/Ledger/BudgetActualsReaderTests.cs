// <copyright file="BudgetActualsReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.BudgetHarness;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class BudgetActualsReaderTests
{
    private readonly BudgetHarness _harness = new();

    [Fact]
    public async Task ReadAsync_SumsPostedAndReversedJournalsByAccountCostCenterAndPeriod()
    {
        var center = Guid.NewGuid();
        _ = _harness.AddPosting(_harness.Expense, 1, 100m, 0m);
        _ = _harness.AddPosting(_harness.Expense, 1, 50m, 0m, new PostingOptions { Status = JournalStatuses.Reversed });
        _ = _harness.AddPosting(_harness.Expense, 1, 5m, 2m, new PostingOptions { CostCenterId = center });
        _ = _harness.AddPosting(_harness.Revenue, 2, 0m, 70m);

        var actuals = await _harness.Actuals.ReadAsync(_harness.Journals.Year.Id, CancellationToken.None);

        Assert.Equal(3, actuals.Count);
        var plain = Assert.Single(actuals, a => a.AccountId == _harness.Expense.Id && a.CostCenterId is null);
        Assert.Equal((1, 150m, 0m), (plain.PeriodNumber, plain.Debit, plain.Credit));
        var centered = Assert.Single(actuals, a => a.CostCenterId == center);
        Assert.Equal((5m, 2m), (centered.Debit, centered.Credit));
        Assert.Equal((2, 70m), (Assert.Single(actuals, a => a.AccountId == _harness.Revenue.Id).PeriodNumber, 70m));
    }

    [Fact]
    public async Task ReadAsync_LeavesOutDraftsOpeningClosingAndOtherBooks()
    {
        _ = _harness.AddPosting(_harness.Expense, 1, 1m, 0m, new PostingOptions { Status = JournalStatuses.Draft });
        _ = _harness.AddPosting(_harness.Expense, 1, 1m, 0m, new PostingOptions { JournalType = JournalTypes.Opening });
        _ = _harness.AddPosting(_harness.Expense, 1, 1m, 0m, new PostingOptions { JournalType = JournalTypes.Closing });
        _ = _harness.AddPosting(_harness.Expense, 1, 1m, 0m, new PostingOptions { SourceType = JournalTypes.YearEndClosingSource });
        _ = _harness.AddPosting(_harness.Expense, 1, 1m, 0m, new PostingOptions { SourceType = JournalTypes.OpeningBalanceSource });
        _ = _harness.AddPosting(_harness.Expense, 1, 1m, 0m, new PostingOptions { LedgerType = JournalTypes.TaxLedger });

        Assert.Empty(await _harness.Actuals.ReadAsync(_harness.Journals.Year.Id, CancellationToken.None));
    }

    [Fact]
    public async Task ReadAsync_ReadsOnlyTheFiscalYearAndFoldsTheAdjustmentPeriodIntoTheLast()
    {
        var next = _harness.Ledger.AddCalendarYear(2027);
        _ = _harness.AddPosting(_harness.Expense, 3, 9m, 0m, new PostingOptions { YearId = next.Id });
        _ = _harness.AddPosting(_harness.Expense, 12, 10m, 0m);
        _ = _harness.AddPosting(_harness.Expense, 13, 5m, 0m);

        var actuals = await _harness.Actuals.ReadAsync(_harness.Journals.Year.Id, CancellationToken.None);

        var last = Assert.Single(actuals);
        Assert.Equal((12, 15m), (last.PeriodNumber, last.Debit));
    }

    [Fact]
    public async Task ReadAsync_UsesTheAmountsInTheAccountingCurrency()
    {
        _ = _harness.AddPosting(_harness.Expense, 1, 100m, 0m, new PostingOptions { FunctionalDebit = 110m });
        _ = _harness.AddPosting(_harness.Revenue, 1, 0m, 100m, new PostingOptions { FunctionalCredit = 120m });

        var actuals = await _harness.Actuals.ReadAsync(_harness.Journals.Year.Id, CancellationToken.None);

        Assert.Equal(110m, Assert.Single(actuals, a => a.AccountId == _harness.Expense.Id).Debit);
        Assert.Equal(120m, Assert.Single(actuals, a => a.AccountId == _harness.Revenue.Id).Credit);
    }
}
