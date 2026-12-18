// <copyright file="TimePeriods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>Guards the closed months: no record of a closed month can be added, corrected or deleted.</summary>
/// <param name="closings">The closings of the months.</param>
public sealed class TimePeriods(IRepository<TimePeriodClosing> closings)
{
    /// <summary>Requires the month of an instant to be open.</summary>
    /// <param name="instant">The instant, in UTC.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">The month is closed.</exception>
    public Task AssertOpenAsync(DateTime instant, CancellationToken cancellationToken)
    {
        var local = TimeClock.ToLocal(instant);
        return AssertMonthOpenAsync(local.Year, local.Month, cancellationToken);
    }

    /// <summary>Requires the month of a local day to be open.</summary>
    /// <param name="day">The local day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">The month is closed.</exception>
    public Task AssertDayOpenAsync(DateOnly day, CancellationToken cancellationToken) =>
        AssertMonthOpenAsync(day.Year, day.Month, cancellationToken);

    /// <summary>Tells whether a month is closed.</summary>
    /// <param name="year">The year.</param>
    /// <param name="month">The month.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the month is closed.</returns>
    public Task<bool> IsClosedAsync(int year, int month, CancellationToken cancellationToken) =>
        closings.AnyAsync(x => x.Year == year && x.Month == month && x.Status == TimePeriodClosing.StatusClosed, cancellationToken);

    private async Task AssertMonthOpenAsync(int year, int month, CancellationToken cancellationToken)
    {
        if (await closings.AnyAsync(x => x.Year == year && x.Month == month && x.Status == TimePeriodClosing.StatusClosed, cancellationToken).ConfigureAwait(false))
        {
            throw HrErrors.TimePeriodClosed(year, month);
        }
    }
}
