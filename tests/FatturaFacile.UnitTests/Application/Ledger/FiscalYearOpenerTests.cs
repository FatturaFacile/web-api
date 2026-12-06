// <copyright file="FiscalYearOpenerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class FiscalYearOpenerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public async Task OpenCalendarYearAsync_CreatesTheYearWithItsTwelveMonths()
    {
        var year = await _harness.Opener.OpenCalendarYearAsync(2027, CancellationToken.None);

        Assert.Equal(("FY2027", new DateOnly(2027, 1, 1), new DateOnly(2027, 12, 31), "open"), (year.YearCode, year.StartDate, year.EndDate, year.Status));
        Assert.Equal(Enumerable.Range(1, 12), _harness.FiscalPeriods.Items.Select(p => p.PeriodNumber).Order());
        var february = _harness.FiscalPeriods.Items.Single(p => p.PeriodNumber == 2);
        Assert.Equal(("February 2027", new DateOnly(2027, 2, 1), new DateOnly(2027, 2, 28), "open"), (february.PeriodName, february.StartDate, february.EndDate, february.Status));
        Assert.All(_harness.FiscalPeriods.Items, p => Assert.Equal(year.Id, p.FiscalYearId));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task OpenCalendarYearAsync_UsesTheLeapDayOfFebruary()
    {
        _ = await _harness.Opener.OpenCalendarYearAsync(2028, CancellationToken.None);

        Assert.Equal(new DateOnly(2028, 2, 29), _harness.FiscalPeriods.Items.Single(p => p.PeriodNumber == 2).EndDate);
    }

    [Fact]
    public async Task OpenCalendarYearAsync_RepeatedChangesNothingAndNeverTouchesAnExistingPeriod()
    {
        var existing = _harness.AddCalendarYear(2027, closed: true);

        var year = await _harness.Opener.OpenCalendarYearAsync(2027, CancellationToken.None);

        Assert.Same(existing, year);
        Assert.Single(_harness.FiscalYears.Items);
        Assert.Equal(12, _harness.FiscalPeriods.Items.Count);
        Assert.All(_harness.FiscalPeriods.Items, p => Assert.True(p.IsClosed));
    }

    [Fact]
    public async Task OpenCalendarYearAsync_AddsOnlyTheMissingMonths()
    {
        var existing = new FiscalYear("FY2027", new DateOnly(2027, 1, 1), new DateOnly(2027, 12, 31));
        _harness.FiscalYears.Items.Add(existing);
        _ = _harness.AddPeriod(existing, 1);
        _ = _harness.AddPeriod(existing, 5);

        _ = await _harness.Opener.OpenCalendarYearAsync(2027, CancellationToken.None);

        Assert.Equal(12, _harness.FiscalPeriods.Items.Count);
        Assert.Equal(10, _harness.FiscalPeriods.Added.Count);
    }

    [Fact]
    public async Task NextYearAsync_FindsTheYearThatStartsTheDayAfter()
    {
        var current = _harness.AddCalendarYear(2026);
        var next = _harness.AddCalendarYear(2027);

        var found = await _harness.Opener.NextYearAsync(current, CancellationToken.None);

        Assert.Same(next, found);
        Assert.Equal(2, _harness.FiscalYears.Items.Count);
    }

    [Fact]
    public async Task NextYearAsync_OpensTheNextCalendarYearOfACalendarYear()
    {
        var current = _harness.AddCalendarYear(2026);

        var found = await _harness.Opener.NextYearAsync(current, CancellationToken.None);

        Assert.Equal("FY2027", found!.YearCode);
        Assert.Equal(2, _harness.FiscalYears.Items.Count);
        Assert.Equal(24, _harness.FiscalPeriods.Items.Count);
    }

    [Fact]
    public async Task NextYearAsync_ReturnsNothingForAYearThatIsNotACalendarYearAndHasNoSuccessor()
    {
        var current = new FiscalYear("FY2026/27", new DateOnly(2026, 4, 1), new DateOnly(2027, 3, 31));
        _harness.FiscalYears.Items.Add(current);

        var found = await _harness.Opener.NextYearAsync(current, CancellationToken.None);

        Assert.Null(found);
        Assert.Single(_harness.FiscalYears.Items);
    }

    [Fact]
    public async Task NextYearAsync_RejectsANullYear() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Opener.NextYearAsync(null!, CancellationToken.None));
}
