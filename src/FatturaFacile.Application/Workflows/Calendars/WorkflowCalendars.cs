// <copyright file="WorkflowCalendars.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Calendars;

/// <summary>Finds the working time of a node: its own calendar, else the default one, else calendar hours.</summary>
/// <param name="calendars">The calendars.</param>
/// <param name="holidays">The holidays.</param>
public sealed class WorkflowCalendars(IRepository<WorkflowBusinessCalendar> calendars, IRepository<WorkflowCalendarHoliday> holidays)
{
    private readonly Dictionary<Guid, WorkflowWorkingTime> _known = [];

    /// <summary>The working time of a calendar.</summary>
    /// <param name="calendarId">The calendar of the node.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<WorkflowWorkingTime> ForAsync(Guid? calendarId, CancellationToken cancellationToken)
    {
        var key = calendarId ?? Guid.Empty;
        if (_known.TryGetValue(key, out var known))
        {
            return known;
        }

        var calendar = calendarId is { } id ? await calendars.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        if (calendar is null)
        {
            var defaults = await calendars.ListAsync(c => c.IsDefault, cancellationToken).ConfigureAwait(false);
            calendar = defaults.Count > 0 ? defaults[0] : null;
        }

        HashSet<DateOnly> days = [];
        if (calendar is not null)
        {
            var calendarKey = calendar.Id;
            var rows = await holidays.ListAsync(h => h.CalendarId == calendarKey, cancellationToken).ConfigureAwait(false);
            days.UnionWith(rows.Select(h => h.HolidayDate));
        }

        var found = new WorkflowWorkingTime(calendar, days);
        _known[key] = found;
        return found;
    }
}
