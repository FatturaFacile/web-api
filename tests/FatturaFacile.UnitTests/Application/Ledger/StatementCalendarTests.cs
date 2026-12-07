// <copyright file="StatementCalendarTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class StatementCalendarTests
{
    private readonly StatementHarness _harness = new();

    [Fact]
    public async Task PeriodAsync_FindsThePeriod()
    {
        var march = _harness.Period(3);

        var found = await _harness.Calendar.PeriodAsync(march.Id, CancellationToken.None);

        Assert.Equal(march.Id, found.Id);
    }

    [Fact]
    public async Task PeriodAsync_ThrowsForAnUnknownPeriod()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Calendar.PeriodAsync(Guid.NewGuid(), CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.PeriodNotFound, error.Code);
    }

    [Fact]
    public async Task YearAsync_FindsTheYear()
    {
        var found = await _harness.Calendar.YearAsync(_harness.Year.Id, CancellationToken.None);

        Assert.Equal(_harness.Year.Id, found.Id);
    }

    [Fact]
    public async Task YearAsync_ThrowsForAnUnknownYear()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Calendar.YearAsync(Guid.NewGuid(), CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.YearNotFound, error.Code);
    }

    [Fact]
    public async Task PreviousYearAsync_FindsTheYearThatEndedLastBefore()
    {
        var older = new FiscalYear("FY2024", new DateOnly(2024, 1, 1), new DateOnly(2024, 12, 31));
        var previous = new FiscalYear("FY2025", new DateOnly(2025, 1, 1), new DateOnly(2025, 12, 31));
        var later = new FiscalYear("FY2027", new DateOnly(2027, 1, 1), new DateOnly(2027, 12, 31));
        _harness.Ledger.FiscalYears.Items.Add(older);
        _harness.Ledger.FiscalYears.Items.Add(previous);
        _harness.Ledger.FiscalYears.Items.Add(later);

        var found = await _harness.Calendar.PreviousYearAsync(_harness.Year, CancellationToken.None);

        Assert.Equal(previous.Id, found?.Id);
    }

    [Fact]
    public async Task PreviousYearAsync_IsNullForTheFirstYear() =>
        Assert.Null(await _harness.Calendar.PreviousYearAsync(_harness.Year, CancellationToken.None));

    [Fact]
    public async Task PreviousYearAsync_RejectsANullYear() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Calendar.PreviousYearAsync(null!, CancellationToken.None));
}
