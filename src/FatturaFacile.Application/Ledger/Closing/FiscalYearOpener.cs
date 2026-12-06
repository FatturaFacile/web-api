// <copyright file="FiscalYearOpener.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// Opens a calendar fiscal year with its twelve monthly periods (Laravel "OpenFiscalYearAction") and finds the year that follows a
/// closed one. Repeating it changes nothing, and it never touches the status of a period that already exists.
/// </summary>
/// <param name="years">The fiscal year repository.</param>
/// <param name="periods">The fiscal period repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class FiscalYearOpener(IRepository<FiscalYear> years, IRepository<FiscalPeriod> periods, IUnitOfWork unitOfWork)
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

    private async Task<FiscalYear?> NextYearCoreAsync(FiscalYear year, CancellationToken cancellationToken)
    {
        var nextStart = year.EndDate.AddDays(1);
        var next = (await years.ListAsync(y => y.StartDate == nextStart, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (next is null && year.IsCalendarYear)
        {
            next = await OpenCalendarYearAsync(year.EndDate.Year + 1, cancellationToken).ConfigureAwait(false);
        }

        return next;
    }
}
