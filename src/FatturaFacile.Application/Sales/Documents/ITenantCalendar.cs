// <copyright file="ITenantCalendar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Documents;

/// <summary>
/// The calendar of the active tenant: "today" is the date on the wall clock of the company (preference
/// "company.timezone"), not in UTC.
/// </summary>
public interface ITenantCalendar
{
    /// <summary>
    /// Gets the current date of the company.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Today in the time zone of the tenant; UTC when the tenant has no valid time zone.</returns>
    public Task<DateOnly> TodayAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Gets the current date and time on the calendar of the active tenant.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The local date and time of the tenant.</returns>
    public Task<DateTime> NowAsync(CancellationToken cancellationToken);
}
