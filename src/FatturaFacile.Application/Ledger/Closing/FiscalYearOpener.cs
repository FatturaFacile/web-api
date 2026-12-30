// <copyright file="FiscalYearOpener.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Periods;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// Opens a calendar fiscal year with its twelve monthly periods (Laravel "OpenFiscalYearAction") and finds the year that follows a
/// closed one. Repeating it changes nothing, and it never touches the status of a period that already exists.
/// </summary>
/// <param name="years">The fiscal year repository.</param>
/// <param name="periods">The fiscal period repository.</param>
/// <param name="calendars">The fiscal calendar repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class FiscalYearOpener(
    IRepository<FiscalYear> years,
    IRepository<FiscalPeriod> periods,
    IRepository<FiscalCalendar> calendars,
    IUnitOfWork unitOfWork)
{
    /// <summary>
    /// Opens the calendar year "FY" plus the year, with its twelve months, unless it exists already.
    /// </summary>
    /// <param name="year">The calendar year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The fiscal year.</returns>
    public async Task<FiscalYear> OpenCalendarYearAsync(int year, CancellationToken cancellationToken)
    {
        var code = string.Create(CultureInfo.InvariantCulture, $"FY{year}");
        var found = (await years.ListAsync(y => y.YearCode == code, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var fiscalYear = found ?? new FiscalYear(code, new DateOnly(year, 1, 1), new DateOnly(year, 12, 31));
        if (found is null)
        {
            await years.AddAsync(fiscalYear, cancellationToken).ConfigureAwait(false);
        }

        var yearId = fiscalYear.Id;
        var existing = (await periods.ListAsync(p => p.FiscalYearId == yearId, cancellationToken).ConfigureAwait(false)).Select(p => p.PeriodNumber).ToHashSet();
        for (var month = FiscalCalendarRules.FirstPeriodNumber; month <= FiscalCalendarRules.LastRegularPeriodNumber; month++)
        {
            if (existing.Contains(month))
            {
                continue;
            }

            var start = new DateOnly(year, month, 1);
            var end = new DateOnly(year, month, DateTime.DaysInMonth(year, month));
            await periods.AddAsync(new FiscalPeriod(yearId, month, start.ToString("MMMM yyyy", CultureInfo.InvariantCulture), start, end), cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return fiscalYear;
    }

    /// <summary>
    /// Creates a fiscal year and its periods as a calendar cuts them, and saves them.
    /// </summary>
    /// <param name="calendar">The fiscal calendar.</param>
    /// <param name="fiscalYear">The calendar year in which the fiscal year ends.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The fiscal year.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">A year of the ledger already covers some of the days.</exception>
    public Task<FiscalYear> OpenFromCalendarAsync(FiscalCalendar calendar, int fiscalYear, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(calendar);
        return OpenFromCalendarCoreAsync(calendar, fiscalYear, cancellationToken);
    }

    /// <summary>
    /// Finds the year that starts the day after a year ends; a calendar year opens it when it is missing, any other year must have
    /// it in place first.
    /// </summary>
    /// <param name="year">The fiscal year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The next year, or <see langword="null"/> when there is none and it cannot be opened.</returns>
    public Task<FiscalYear?> NextYearAsync(FiscalYear year, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(year);
        return NextYearCoreAsync(year, cancellationToken);
    }

    private async Task<FiscalYear> OpenFromCalendarCoreAsync(FiscalCalendar calendar, int number, CancellationToken cancellationToken)
    {
        var plan = FiscalCalendarGenerator.Generate(calendar, number);
        var ledger = calendar.LedgerType;
        var start = plan.StartDate;
        var end = plan.EndDate;
        if (await years.AnyAsync(y => y.LedgerType == ledger && y.StartDate <= end && y.EndDate >= start, cancellationToken).ConfigureAwait(false))
        {
            throw PeriodErrors.OverlappingYear();
        }

        var suffix = string.Equals(ledger, JournalTypes.StatutoryLedger, StringComparison.Ordinal) ? string.Empty : "-" + ledger.ToUpperInvariant();
        var year = new FiscalYear(string.Create(CultureInfo.InvariantCulture, $"FY{number}{suffix}"), start, end);
        year.AssignCalendar(ledger, calendar.Id);
        await years.AddAsync(year, cancellationToken).ConfigureAwait(false);
        foreach (var span in plan.Periods)
        {
            var period = new FiscalPeriod(year.Id, span.Number, span.Name, span.StartDate, span.EndDate);
            period.AssignLedger(ledger);
            await periods.AddAsync(period, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return year;
    }

    private async Task<FiscalYear?> NextYearCoreAsync(FiscalYear year, CancellationToken cancellationToken)
    {
        var nextStart = year.EndDate.AddDays(1);
        var ledger = year.LedgerType;
        var next = (await years.ListAsync(y => y.StartDate == nextStart && y.LedgerType == ledger, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (next is not null)
        {
            return next;
        }

        if (year.CalendarId is { } calendarId
            && await calendars.GetByIdAsync(calendarId, cancellationToken).ConfigureAwait(false) is { } calendar)
        {
            // A week-based year may end in the first days of January: a week earlier is inside its number's calendar year
            return await OpenFromCalendarCoreAsync(calendar, year.EndDate.AddDays(-7).Year + 1, cancellationToken).ConfigureAwait(false);
        }

        return year.IsCalendarYear
            ? await OpenCalendarYearAsync(year.EndDate.Year + 1, cancellationToken).ConfigureAwait(false)
            : null;
    }
}
