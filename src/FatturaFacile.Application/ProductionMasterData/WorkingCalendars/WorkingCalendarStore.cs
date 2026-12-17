// <copyright file="WorkingCalendarStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>Reads and replaces the parts of working calendars.</summary>
/// <param name="shifts">The shifts.</param>
/// <param name="closures">The shutdowns.</param>
/// <param name="mapper">The mapper.</param>
public sealed class WorkingCalendarStore(
    IRepository<ManufacturingCalendarShift> shifts,
    IRepository<ManufacturingCalendarClosure> closures,
    IMapper mapper)
{
    /// <summary>Builds the views of calendars with their shifts and shutdowns.</summary>
    /// <param name="calendars">The calendars.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views, in the given order.</returns>
    public Task<IReadOnlyList<WorkingCalendarDto>> DescribeAsync(IReadOnlyList<ManufacturingWorkingCalendar> calendars, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(calendars);
        return DescribeCoreAsync(calendars, cancellationToken);
    }

    /// <summary>Loads the resolver of a calendar.</summary>
    /// <param name="calendar">The calendar.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resolver.</returns>
    public Task<WorkingCalendarResolver> ResolverAsync(ManufacturingWorkingCalendar calendar, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(calendar);
        return ResolverCoreAsync(calendar, cancellationToken);
    }

    /// <summary>Removes the shifts of a calendar.</summary>
    /// <param name="calendarId">The calendar.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task RemoveShiftsAsync(Guid calendarId, CancellationToken cancellationToken)
    {
        foreach (var shift in await shifts.ListAsync(s => s.CalendarId == calendarId, cancellationToken).ConfigureAwait(false))
        {
            shifts.Remove(shift);
        }
    }

    /// <summary>Removes the shutdowns of a calendar.</summary>
    /// <param name="calendarId">The calendar.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task RemoveClosuresAsync(Guid calendarId, CancellationToken cancellationToken)
    {
        foreach (var closure in await closures.ListAsync(c => c.CalendarId == calendarId, cancellationToken).ConfigureAwait(false))
        {
            closures.Remove(closure);
        }
    }

    private async Task<IReadOnlyList<WorkingCalendarDto>> DescribeCoreAsync(IReadOnlyList<ManufacturingWorkingCalendar> calendars, CancellationToken cancellationToken)
    {
        var ids = calendars.Select(c => c.Id).ToList();
        var week = (await shifts.ListAsync(s => ids.Contains(s.CalendarId), cancellationToken).ConfigureAwait(false)).ToLookup(s => s.CalendarId);
        var closed = (await closures.ListAsync(c => ids.Contains(c.CalendarId), cancellationToken).ConfigureAwait(false)).ToLookup(c => c.CalendarId);
        WorkingCalendarDto View(ManufacturingWorkingCalendar calendar) => mapper.Map<WorkingCalendarDto>(calendar) with
        {
            Shifts = [.. week[calendar.Id].OrderBy(s => s.DayOfWeek).ThenBy(s => s.StartTime).Select(mapper.Map<CalendarShiftDto>)],
            Closures = [.. closed[calendar.Id].OrderBy(c => c.StartsOn).Select(mapper.Map<CalendarClosureDto>)],
        };
        return [.. calendars.Select(View)];

    }

    private async Task<WorkingCalendarResolver> ResolverCoreAsync(ManufacturingWorkingCalendar calendar, CancellationToken cancellationToken)
    {
        var id = calendar.Id;
        var week = await shifts.ListAsync(s => s.CalendarId == id, cancellationToken).ConfigureAwait(false);
        var closed = await closures.ListAsync(c => c.CalendarId == id, cancellationToken).ConfigureAwait(false);
        return new(calendar, week, closed);

    }
}
