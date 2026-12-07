// <copyright file="StatementCalendar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Finds the fiscal periods and years the financial statements are made for: a missing one (or one of another tenant) is a 404.
/// </summary>
/// <param name="periods">The fiscal period repository.</param>
/// <param name="years">The fiscal year repository.</param>
public sealed class StatementCalendar(IRepository<FiscalPeriod> periods, IRepository<FiscalYear> years)
{
    /// <summary>
    /// Loads a fiscal period.
    /// </summary>
    /// <param name="id">The identifier of the period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The period.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The period does not exist.</exception>
    public async Task<FiscalPeriod> PeriodAsync(Guid id, CancellationToken cancellationToken) =>
        await periods.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw FiscalCalendarErrors.PeriodMissing();

    /// <summary>
    /// Loads a fiscal year.
    /// </summary>
    /// <param name="id">The identifier of the year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The year.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The year does not exist.</exception>
    public async Task<FiscalYear> YearAsync(Guid id, CancellationToken cancellationToken) =>
        await years.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw FiscalCalendarErrors.YearMissing();

    /// <summary>
    /// Finds the fiscal year that ended last before a year began.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The previous year, or <see langword="null"/> when there is none.</returns>
    public Task<FiscalYear?> PreviousYearAsync(FiscalYear year, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(year);
        return PreviousYearCoreAsync(year.StartDate, cancellationToken);
    }

    private async Task<FiscalYear?> PreviousYearCoreAsync(DateOnly start, CancellationToken cancellationToken)
    {
        var earlier = await years.ListAsync(y => y.EndDate < start, cancellationToken).ConfigureAwait(false);
        return earlier.OrderByDescending(y => y.EndDate).FirstOrDefault();
    }
}
