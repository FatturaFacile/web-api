// <copyright file="MpsWorkingDays.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MasterSchedule.Engine;
using FatturaFacile.Application.ProductionMasterData.WorkingCalendars;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MasterSchedule.Common;

/// <summary>The working days of the factory calendars.</summary>
/// <param name="calendars">The calendars.</param>
/// <param name="shifts">The calendar shifts.</param>
/// <param name="store">The calendar reader.</param>
public sealed class MpsWorkingDays(
    IRepository<ManufacturingWorkingCalendar> calendars,
    IRepository<ManufacturingCalendarShift> shifts,
    WorkingCalendarStore store)
{
    /// <summary>Counts the working days of each period.</summary>
    /// <param name="calendarId">The calendar, the default one when null.</param>
    /// <param name="periods">The periods.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The counts, in period order.</returns>
    public Task<IReadOnlyList<int>> CountAsync(Guid? calendarId, IReadOnlyList<MpsPeriod> periods, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(periods);
        return CountAsyncCoreAsync(calendarId, periods, cancellationToken);
    }

    /// <summary>Gets the working day test of a calendar; weekdays when there is no calendar.</summary>
    /// <param name="calendarId">The calendar, the default one when null.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The test.</returns>
    public async Task<Func<DateOnly, bool>> PredicateAsync(Guid? calendarId, CancellationToken cancellationToken)
    {
        var all = await calendars.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var calendar = calendarId is { } id
            ? all.FirstOrDefault(c => c.Id == id)
            : all.OrderByDescending(c => c.IsDefault).ThenBy(c => c.Code, StringComparer.Ordinal).FirstOrDefault();
        if (calendar is null)
        {
            return day => day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday);
        }

        var key = calendar.Id;
        var shifted = await shifts.AnyAsync(s => s.CalendarId == key, cancellationToken).ConfigureAwait(false);
        var resolver = await store.ResolverAsync(calendar, cancellationToken).ConfigureAwait(false);
        return day =>
        {
            var resolved = resolver.Resolve(day);
            return string.Equals(resolved.DayType, "working_shift", StringComparison.Ordinal) && (!shifted || resolved.AvailableMinutes > 0);
        };
    }

    private async Task<IReadOnlyList<int>> CountAsyncCoreAsync(Guid? calendarId, IReadOnlyList<MpsPeriod> periods, CancellationToken cancellationToken)
    {
        var works = await PredicateAsync(calendarId, cancellationToken).ConfigureAwait(false);
        return [.. periods.Select(p => Enumerable.Range(0, p.End.DayNumber - p.Start.DayNumber + 1).Count(i => works(p.Start.AddDays(i))))];
    }
}
