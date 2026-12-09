// <copyright file="DesktopFiscalCalendar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Accounting;

/// <summary>
/// Opens the fiscal year of a posting date on the desktop. The desktop never went through the fiscal year setup of the web
/// application, so its first posting of a year finds no fiscal period: the calendar year is opened on the spot (twelve monthly
/// periods) instead of refusing the posting.
/// </summary>
/// <param name="periods">The fiscal period repository.</param>
/// <param name="opener">The fiscal year opener.</param>
public sealed class DesktopFiscalCalendar(IRepository<FiscalPeriod> periods, FiscalYearOpener opener)
{
    /// <summary>
    /// Makes sure a fiscal period covers the date, opening the calendar year of the date when none does. The year is saved.
    /// </summary>
    /// <param name="date">The posting date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when a period covers the date.</returns>
    public async Task EnsureOpenAsync(DateOnly date, CancellationToken cancellationToken = default)
    {
        if (await periods.AnyAsync(p => p.StartDate <= date && p.EndDate >= date, cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        _ = await opener.OpenCalendarYearAsync(date.Year, cancellationToken).ConfigureAwait(false);
    }
}
