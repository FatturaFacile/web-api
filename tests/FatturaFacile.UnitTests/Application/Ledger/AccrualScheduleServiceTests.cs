// <copyright file="AccrualScheduleServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class AccrualScheduleServiceTests
{
    private static readonly DateOnly Start = new(2026, 11, 1);
    private static readonly DateOnly End = new(2027, 2, 28);

    private readonly AccrualHarness _harness = new();

    [Fact]
    public async Task ResolveFiscalWindowAsync_ByIdUsesThatYearOrIsNotFound()
    {
        var window = await _harness.Schedule.ResolveFiscalWindowAsync(_harness.Journals.Year.Id, 2030, CancellationToken.None);

        Assert.Equal((_harness.Journals.Year, "FY2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31)), (window.FiscalYear, window.YearLabel, window.Start, window.End));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Schedule.ResolveFiscalWindowAsync(Guid.NewGuid(), null, CancellationToken.None));
    }

    [Fact]
    public async Task ResolveFiscalWindowAsync_ByYearCodeFindsTheYearWhoseCodeIsTheNumber()
    {
        var fiscalYear = new FiscalYear("2031", new DateOnly(2031, 4, 1), new DateOnly(2032, 3, 31));
        _harness.Ledger.FiscalYears.Items.Add(fiscalYear);

        var window = await _harness.Schedule.ResolveFiscalWindowAsync(null, 2031, CancellationToken.None);

        Assert.Equal((fiscalYear, "2031", new DateOnly(2032, 3, 31)), (window.FiscalYear, window.YearLabel, window.End));
    }

    [Fact]
    public async Task ResolveFiscalWindowAsync_AnUnknownYearCodeGivesTheCalendarYear()
    {
        var window = await _harness.Schedule.ResolveFiscalWindowAsync(null, 2040, CancellationToken.None);

        Assert.Equal((null, "2040", new DateOnly(2040, 1, 1), new DateOnly(2040, 12, 31)), (window.FiscalYear, window.YearLabel, window.Start, window.End));
    }

    [Fact]
    public async Task ResolveFiscalWindowAsync_WithoutArgumentsUsesTheYearOfTodayAndThenTheLatestYear()
    {
        var current = new FiscalYear("2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        _harness.Ledger.FiscalYears.Items.Add(current);
        var byToday = await _harness.Schedule.ResolveFiscalWindowAsync(null, null, CancellationToken.None);
        _harness.Ledger.FiscalYears.Items.Add(new FiscalYear("FY2030", new DateOnly(2030, 1, 1), new DateOnly(2030, 12, 31)));
        _harness.Calendar.Setup(c => c.TodayAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new DateOnly(2035, 6, 1));

        var latest = await _harness.Schedule.ResolveFiscalWindowAsync(null, null, CancellationToken.None);

        Assert.Equal(current, byToday.FiscalYear);
        Assert.Equal("FY2030", latest.YearLabel);
    }

    [Fact]
    public async Task ResolveFiscalWindowAsync_WithoutAnyYearGivesTheCalendarYearOfToday()
    {
        _harness.Ledger.FiscalYears.Items.Clear();

        var window = await _harness.Schedule.ResolveFiscalWindowAsync(null, null, CancellationToken.None);

        Assert.Equal((null, "2026", new DateOnly(2026, 12, 31)), (window.FiscalYear, window.YearLabel, window.End));
    }

    [Fact]
    public async Task SummaryAsync_ASalesAndASupplierLineBecomeADeferralAndAPrepaidExpense()
    {
        _harness.AddDefaults();
        var (_, sales) = _harness.AddSalesLine("FA-1", 1200m, Start, End);
        var (_, supplier) = _harness.AddPassiveLine("FT-1", 600m, Start, End);

        var summary = await _harness.Schedule.SummaryAsync(new AccrualSummaryFilters(), CancellationToken.None);

        Assert.Equal(("FY2026", "2026-12-31", "2027-01-01"), (summary.YearLabel, summary.CutoffDate, summary.ReversalDate));
        Assert.Equal(_harness.Journals.Year.Id, summary.FiscalYear?.Id);
        Assert.Equal(("FY2026", "2026-01-01", "2026-12-31"), (summary.FiscalYear?.YearCode, summary.FiscalYear?.StartDate, summary.FiscalYear?.EndDate));
        Assert.Equal(await _harness.Journals.Currency.CodeAsync(CancellationToken.None), summary.Currency);
        var deferral = Assert.Single(summary.Items, i => i.SourceLineId == sales.Id);
        Assert.Equal((AccrualSourceTypes.SalesInvoiceLine + ":" + sales.Id.ToString("D"), AccrualTypes.DeferredRevenue, AccrualItemStatuses.Calculated), (deferral.ItemKey, deferral.AccrualType, deferral.Status));
        Assert.Equal(("1200.00", "610.00", "590.00"), (deferral.TotalAmount, deferral.RecognizedAmount, deferral.TransitoryAmount));
        Assert.Equal((120, 61, 59), (deferral.TotalDays, deferral.PeriodDays, deferral.TransitoryDays));
        Assert.Equal((_harness.Journals.Credit.Id, _harness.Deferred.Id), (deferral.IncomeStatementAccountId, deferral.BalanceSheetAccountId));
        Assert.Equal(("4000", "Account 4000", "2300"), (deferral.IncomeStatementAccountCode, deferral.IncomeStatementAccountName, deferral.BalanceSheetAccountCode));
        Assert.Null(deferral.AccrualId);
        Assert.Null(deferral.ClosingJournalEntryId);
        var prepaid = Assert.Single(summary.Items, i => i.SourceLineId == supplier.Id);
        Assert.Equal((AccrualTypes.PrepaidExpense, _harness.Expense.Id, _harness.Prepaid.Id, "295.00"), (prepaid.AccrualType, prepaid.IncomeStatementAccountId, prepaid.BalanceSheetAccountId, prepaid.TransitoryAmount));
    }

    [Fact]
    public async Task SummaryAsync_KpisTotalTheItemsOfTheYear()
    {
        _harness.AddDefaults();
        _ = _harness.AddSalesLine("FA-1", 1200m, Start, End);
        _ = _harness.AddPassiveLine("FT-1", 600m, Start, End);

        var kpis = (await _harness.Schedule.SummaryAsync(new AccrualSummaryFilters(), CancellationToken.None)).Kpis;

        Assert.Equal(("295.00", "590.00", "0.00", "0.00"), (kpis.PrepaidExpenseTotal, kpis.DeferredRevenueTotal, kpis.AccruedRevenueTotal, kpis.AccruedExpenseTotal));
        Assert.Equal(("915.00", "885.00"), (kpis.TotalRecognized, kpis.TotalTransitory));
        Assert.Equal((2, 0, 0, 0), (kpis.PendingClosingCount, kpis.ClosingPostedCount, kpis.PendingReversalCount, kpis.ReversalPostedCount));
    }

    [Fact]
    public async Task SummaryAsync_ADocumentRecordedAfterTheYearEndGivesAnAccruedRevenue()
    {
        _harness.AddDefaults();
        _ = _harness.AddSalesLine("FA-8", 310m, new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 31), date: new DateOnly(2027, 1, 20));

        var item = Assert.Single((await _harness.Schedule.SummaryAsync(new AccrualSummaryFilters(), CancellationToken.None)).Items);

        Assert.Equal((AccrualTypes.AccruedRevenue, "310.00", 31), (item.AccrualType, item.TransitoryAmount, item.TransitoryDays));
        Assert.Equal(_harness.Prepaid.Id, item.BalanceSheetAccountId);
    }

    [Fact]
    public async Task SummaryAsync_SkipsLinesThatNeedNoAdjustment()
    {
        _harness.AddDefaults();
        _ = _harness.AddSalesLine("FA-9", 100m, new DateOnly(2026, 3, 1), new DateOnly(2026, 5, 31));

        var summary = await _harness.Schedule.SummaryAsync(new AccrualSummaryFilters(), CancellationToken.None);

        Assert.Empty(summary.Items);
        Assert.Equal(0, summary.Kpis.PendingClosingCount);
    }

    [Fact]
    public async Task SummaryAsync_JournalLinesUseTheirOwnAccountAndCostCenter()
    {
        _harness.AddDefaults();
        var posted = await _harness.PostCompetenceJournalAsync(800m, Start, End);

        var item = Assert.Single((await _harness.Schedule.SummaryAsync(new AccrualSummaryFilters(), CancellationToken.None)).Items);

        Assert.Equal((AccrualTypes.PrepaidExpense, _harness.Expense.Id, posted.Entry.EntryNumber), (item.AccrualType, item.IncomeStatementAccountId, item.SourceDocumentNumber));
        Assert.Equal("2026-11-10", item.DocumentDate);
    }

    [Fact]
    public async Task SummaryAsync_WithoutDefaultAccountsTheItemHasNoAccounts()
    {
        _ = _harness.AddSalesLine("FA-1", 1200m, Start, End);

        var item = Assert.Single((await _harness.Schedule.SummaryAsync(new AccrualSummaryFilters(), CancellationToken.None)).Items);

        Assert.Null(item.IncomeStatementAccountId);
        Assert.Null(item.BalanceSheetAccountId);
        Assert.Null(item.IncomeStatementAccountCode);
        Assert.Null(item.BalanceSheetAccountName);
    }

    [Fact]
    public async Task SummaryAsync_AnAccrualOfTheYearIsAnItemOfItsOwn()
    {
        _harness.AddDefaults();
        var created = await _harness.Service.CreateAsync(_harness.Draft(), CancellationToken.None);

        var item = Assert.Single((await _harness.Schedule.SummaryAsync(new AccrualSummaryFilters(), CancellationToken.None)).Items);

        Assert.Equal((AccrualSourceTypes.Manual, created.Accrual.Id, created.Accrual.Id, AccrualItemStatuses.ClosingPosted), (item.SourceType, item.AccrualId, item.SourceLineId, item.Status));
        Assert.Equal((created.Entry.Id, created.Entry.EntryNumber, "2026-12-31", JournalStatuses.Posted), (item.ClosingJournalEntryId, item.ClosingJournalEntryNumber, item.ClosingJournalPostingDate, item.ClosingJournalStatus));
        Assert.Equal(("1200.00", "610.00", "590.00", 61), (item.TotalAmount, item.RecognizedAmount, item.TransitoryAmount, item.PeriodDays));
        Assert.Equal(await _harness.Journals.Currency.CodeAsync(CancellationToken.None), item.Currency);
        Assert.Empty(item.YearlySchedule);
        Assert.Null(item.ReversalJournalEntryId);
    }

    [Fact]
    public async Task SummaryAsync_AnAccrualWithoutStoredFiguresIsRecomputed()
    {
        var deferral = AddManual(AccrualTypes.PrepaidExpense, new DateOnly(2026, 12, 31));
        var accrual = AddManual(AccrualTypes.AccruedExpense, new DateOnly(2026, 12, 15));

        var items = (await _harness.Schedule.SummaryAsync(new AccrualSummaryFilters(), CancellationToken.None)).Items;

        var first = items.Single(i => i.AccrualId == deferral.Id);
        var second = items.Single(i => i.AccrualId == accrual.Id);
        Assert.Equal(("610.00", 61, AccrualItemStatuses.Calculated), (first.RecognizedAmount, first.PeriodDays, first.Status));
        Assert.Equal("590.00", second.RecognizedAmount);
        Assert.Equal(45, second.PeriodDays);
    }

    [Fact]
    public async Task SummaryAsync_IgnoresAccrualsOfOtherCutoffsAndWithoutASourceLine()
    {
        _harness.AddDefaults();
        var (invoice, sales) = _harness.AddSalesLine("FA-1", 1200m, Start, End);
        AddPersisted(invoice, sales, new DateOnly(2026, 11, 30), Guid.NewGuid());
        var other = new Accrual(AccrualTypes.PrepaidExpense, "Other", 10m, Start, End, new DateOnly(2026, 12, 31), 120, 59, 5m, _harness.Expense.Id, _harness.Prepaid.Id, new DateOnly(2027, 1, 1));
        other.LinkSource(AccrualSourceTypes.SalesInvoiceLine, documentType: null, documentId: null, lineId: null, documentNumber: null);
        _harness.Journals.Accruals.Items.Add(other);
        AddManual(AccrualTypes.PrepaidExpense, new DateOnly(2027, 3, 31));

        var item = Assert.Single((await _harness.Schedule.SummaryAsync(new AccrualSummaryFilters(), CancellationToken.None)).Items);

        Assert.Equal((sales.Id, AccrualItemStatuses.Calculated), (item.SourceLineId, item.Status));
        Assert.Null(item.AccrualId);
    }

    [Fact]
    public async Task SummaryAsync_APersistedAccrualMakesTheItemClosingPostedAndKeepsItsAccounts()
    {
        _harness.AddDefaults();
        var (invoice, sales) = _harness.AddSalesLine("FA-1", 1200m, Start, End);
        var closing = Guid.NewGuid();
        var persisted = AddPersisted(invoice, sales, new DateOnly(2026, 12, 31), closing);

        var summary = await _harness.Schedule.SummaryAsync(new AccrualSummaryFilters(), CancellationToken.None);

        var item = Assert.Single(summary.Items);
        Assert.Equal((persisted.Id, AccrualItemStatuses.ClosingPosted, closing), (item.AccrualId, item.Status, item.ClosingJournalEntryId));
        Assert.Null(item.ClosingJournalEntryNumber);
        Assert.Null(item.ClosingJournalPostingDate);
        Assert.Equal((1, 1, 0), (summary.Kpis.ClosingPostedCount, summary.Kpis.PendingReversalCount, summary.Kpis.ReversalPostedCount));
        Assert.Equal(0, summary.Kpis.PendingClosingCount);
    }

    [Fact]
    public async Task SummaryAsync_APersistedAccrualOnUnknownAccountsFallsBackToTheDefaultIncomeAccount()
    {
        _harness.AddDefaults();
        var (invoice, sales) = _harness.AddSalesLine("FA-1", 1200m, Start, End);
        var persisted = new Accrual(AccrualTypes.DeferredRevenue, "Gone", 590m, Start, End, new DateOnly(2026, 12, 31), 120, 59, 590m, Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2027, 1, 1));
        persisted.LinkSource(AccrualSourceTypes.SalesInvoiceLine, "sales_invoice", invoice.Id, sales.Id, "FA-1");
        _harness.Journals.Accruals.Items.Add(persisted);

        var item = Assert.Single((await _harness.Schedule.SummaryAsync(new AccrualSummaryFilters(), CancellationToken.None)).Items);

        Assert.Equal(_harness.Journals.Credit.Id, item.IncomeStatementAccountId);
        Assert.Null(item.BalanceSheetAccountId);
        Assert.Equal(AccrualItemStatuses.Calculated, item.Status);
    }

    [Fact]
    public async Task SummaryAsync_AReversedClosingEntryMakesTheItemReversalPosted()
    {
        _harness.AddDefaults();
        _ = _harness.AddSalesLine("FA-1", 1200m, Start, End);
        var closed = await _harness.Closing.GenerateClosingEntriesAsync(new GenerateAccrualClosingEntriesCommand(), CancellationToken.None);
        var entryId = Assert.Single(closed.Posted).JournalEntryId;
        var reversal = await _harness.Journals.Posting.ReverseAsync(entryId, new DateOnly(2027, 1, 1), "Test", actor: null, CancellationToken.None);

        var summary = await _harness.Schedule.SummaryAsync(new AccrualSummaryFilters(), CancellationToken.None);

        var item = Assert.Single(summary.Items);
        Assert.Equal((AccrualItemStatuses.ReversalPosted, reversal.Entry.Id, "2027-01-01", JournalStatuses.Reversed), (item.Status, item.ReversalJournalEntryId, item.ReversalJournalPostingDate, item.ClosingJournalStatus));
        Assert.Equal(reversal.Entry.EntryNumber, item.ReversalJournalEntryNumber);
        Assert.Equal((0, 1, 0, 1), (summary.Kpis.PendingClosingCount, summary.Kpis.ClosingPostedCount, summary.Kpis.PendingReversalCount, summary.Kpis.ReversalPostedCount));
    }

    [Fact]
    public async Task SummaryAsync_TheReversalStoredOnTheAccrualIsLoaded()
    {
        _harness.AddDefaults();
        _ = _harness.AddSalesLine("FA-1", 1200m, Start, End);
        var closed = await _harness.Closing.GenerateClosingEntriesAsync(new GenerateAccrualClosingEntriesCommand { AutoGenerateReversals = true }, CancellationToken.None);

        var item = Assert.Single((await _harness.Schedule.SummaryAsync(new AccrualSummaryFilters(), CancellationToken.None)).Items);

        Assert.Equal(AccrualItemStatuses.ReversalPosted, item.Status);
        Assert.Equal(Assert.Single(closed.Reversals.Reversed).ReversalJournalEntryId, item.ReversalJournalEntryId);
    }

    [Fact]
    public async Task SummaryAsync_ForAYearWithoutARecordUsesTheCalendarYear()
    {
        var summary = await _harness.Schedule.SummaryAsync(new AccrualSummaryFilters { Year = 2040 }, CancellationToken.None);

        Assert.Null(summary.FiscalYear);
        Assert.Equal(("2040", "2040-12-31", "2041-01-01"), (summary.YearLabel, summary.CutoffDate, summary.ReversalDate));
    }

    [Fact]
    public async Task SummaryAsync_RejectsNullFilters() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Schedule.SummaryAsync(null!, CancellationToken.None));

    [Fact]
    public async Task SummaryAsync_FiltersByTypeSourceStatusAndAccount()
    {
        Seed();
        var all = await Items(new AccrualSummaryFilters());

        Assert.Equal(2, all.Count);
        Assert.Equal(AccrualTypes.PrepaidExpense, Assert.Single(await Items(new AccrualSummaryFilters { AccrualType = AccrualTypes.PrepaidExpense })).AccrualType);
        Assert.Equal(AccrualSourceTypes.SalesInvoiceLine, Assert.Single(await Items(new AccrualSummaryFilters { SourceType = AccrualSourceTypes.SalesInvoiceLine })).SourceType);
        Assert.Empty(await Items(new AccrualSummaryFilters { Status = AccrualItemStatuses.ClosingPosted }));
        Assert.Equal(2, (await Items(new AccrualSummaryFilters { Status = AccrualItemStatuses.Calculated, AccrualType = string.Empty, SourceType = string.Empty })).Count);
        Assert.Equal(AccrualTypes.PrepaidExpense, Assert.Single(await Items(new AccrualSummaryFilters { AccountId = _harness.Expense.Id })).AccrualType);
        Assert.Equal(AccrualTypes.DeferredRevenue, Assert.Single(await Items(new AccrualSummaryFilters { AccountId = _harness.Deferred.Id })).AccrualType);
        Assert.Empty(await Items(new AccrualSummaryFilters { AccountId = Guid.NewGuid() }));
    }

    [Fact]
    public async Task SummaryAsync_FiltersByCompetenceWindow()
    {
        Seed();

        Assert.Equal(2, (await Items(new AccrualSummaryFilters { CompetenceFrom = new DateOnly(2026, 12, 1), CompetenceTo = new DateOnly(2027, 1, 31) })).Count);
        Assert.Equal(2, (await Items(new AccrualSummaryFilters { CompetenceFrom = End })).Count);
        Assert.Empty(await Items(new AccrualSummaryFilters { CompetenceFrom = End.AddDays(1) }));
        Assert.Empty(await Items(new AccrualSummaryFilters { CompetenceTo = Start.AddDays(-1) }));
    }

    [Fact]
    public async Task SummaryAsync_SearchesTheDescriptionTheNumberAndTheAccounts()
    {
        Seed();

        Assert.Equal("Rent FT-1", Assert.Single(await Items(new AccrualSummaryFilters { Search = "  RENT " })).Description);
        Assert.Equal("Support FA-1", Assert.Single(await Items(new AccrualSummaryFilters { Search = "fa-1" })).Description);
        Assert.Equal("Rent FT-1", Assert.Single(await Items(new AccrualSummaryFilters { Search = "account 6000" })).Description);
        Assert.Equal(2, (await Items(new AccrualSummaryFilters { Search = "   " })).Count);
        Assert.Empty(await Items(new AccrualSummaryFilters { Search = "nothing like this" }));
    }

    private void Seed()
    {
        _harness.AddDefaults();
        _ = _harness.AddSalesLine("FA-1", 1200m, Start, End);
        _ = _harness.AddPassiveLine("FT-1", 600m, Start, End);
    }

    private async Task<IReadOnlyList<AccrualItemDto>> Items(AccrualSummaryFilters filters) =>
        (await _harness.Schedule.SummaryAsync(filters, CancellationToken.None)).Items;

    private Accrual AddManual(string type, DateOnly cutoff)
    {
        var draft = _harness.Draft(type);
        var accrual = new Accrual(type, "Manual " + type, 1200m, draft.CoverageStart, draft.CoverageEnd, cutoff, 120, 59, 590m, draft.IncomeStatementAccountId, draft.BalanceSheetAccountId, cutoff.AddDays(1));
        _harness.Journals.Accruals.Items.Add(accrual);
        return accrual;
    }

    private Accrual AddPersisted(Invoice invoice, InvoiceItem item, DateOnly cutoff, Guid journalEntryId)
    {
        var accrual = new Accrual(AccrualTypes.DeferredRevenue, "Stored", 590m, Start, End, cutoff, 120, 59, 590m, _harness.Journals.Credit.Id, _harness.Deferred.Id, cutoff.AddDays(1));
        accrual.LinkSource(AccrualSourceTypes.SalesInvoiceLine, "sales_invoice", invoice.Id, item.Id, invoice.InvoiceNumber);
        accrual.LinkJournal(journalEntryId);
        _harness.Journals.Accruals.Items.Add(accrual);
        return accrual;
    }
}
