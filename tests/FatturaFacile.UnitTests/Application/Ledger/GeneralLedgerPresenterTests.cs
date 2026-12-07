// <copyright file="GeneralLedgerPresenterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.GeneralLedgerBook;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GeneralLedgerPresenterTests
{
    private static readonly DateOnly Day = new(2026, 3, 5);

    [Fact]
    public void Present_FormatsTheDate()
    {
        var entry = CountryReturnHarness.Entry(Day, "1100", 10m, 0m);

        var iso = GeneralLedgerPresenter.Present(entry, null);
        var european = GeneralLedgerPresenter.Present(entry, GeneralLedgerDateFormats.European);

        Assert.Equal(("2026-03-05", "05/03/2026"), (iso.Date, european.Date));
        Assert.Equal((entry.JournalEntryId, "JE-1100", "sales_invoice", "1100", "Account 1100", "Line \"x\"", 10m, 0m), (iso.JournalEntryId, iso.EntryNumber, iso.Source, iso.AccountCode, iso.AccountName, iso.Description, iso.Debit, iso.Credit));
    }

    [Fact]
    public void Totals_AddUpTheLines()
    {
        var totals = GeneralLedgerPresenter.Totals([CountryReturnHarness.Entry(Day, "1100", 10m, 0m), CountryReturnHarness.Entry(Day, "4000", 0m, 4m)]);

        Assert.Equal(new GeneralLedgerTotalsDto(2, 10m, 4m, 6m), totals);
    }

    [Fact]
    public void Page_CutsThePageAndTotalsTheWholeListing()
    {
        var entries = Enumerable.Range(1, 5).Select(i => CountryReturnHarness.Entry(Day, "1100", i, 0m)).ToList();

        var page = GeneralLedgerPresenter.Page(entries, 2, 2, null);

        Assert.Equal([3m, 4m], page.Entries.Select(e => e.Debit));
        Assert.Equal(new GeneralLedgerPaginationDto(2, 2, 5, 3), page.Pagination);
        Assert.Equal(new GeneralLedgerTotalsDto(5, 15m, 0m, 15m), page.Totals);
    }

    [Fact]
    public void Page_StartsAtTheFirstPageOf50Lines()
    {
        var entries = Enumerable.Range(1, 60).Select(i => CountryReturnHarness.Entry(Day, "1100", i, 0m)).ToList();

        var page = GeneralLedgerPresenter.Page(entries, null, null, GeneralLedgerDateFormats.European);

        Assert.Equal(50, page.Entries.Count);
        Assert.Equal("05/03/2026", page.Entries[0].Date);
        Assert.Equal(new GeneralLedgerPaginationDto(1, 50, 60, 2), page.Pagination);
    }

    [Fact]
    public void Page_OfNothingHasOnePage()
    {
        var page = GeneralLedgerPresenter.Page([], null, null, null);

        Assert.Empty(page.Entries);
        Assert.Equal(new GeneralLedgerPaginationDto(1, 50, 0, 1), page.Pagination);
    }

    [Fact]
    public void Methods_RejectNull()
    {
        Assert.Throws<ArgumentNullException>(() => GeneralLedgerPresenter.Present(null!, null));
        Assert.Throws<ArgumentNullException>(() => GeneralLedgerPresenter.Totals(null!));
        Assert.Throws<ArgumentNullException>(() => GeneralLedgerPresenter.Page(null!, null, null, null));
    }
}
