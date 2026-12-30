// <copyright file="WorkflowHolidayWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Calendars;

/// <summary>Writes holidays into a calendar, one row per day.</summary>
/// <param name="holidays">The holidays.</param>
public sealed class WorkflowHolidayWriter(IRepository<WorkflowCalendarHoliday> holidays)
{
    /// <summary>Adds the days, updating the ones already listed. The caller saves.</summary>
    /// <param name="calendar">The calendar.</param>
    /// <param name="days">The days, one per date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The written rows.</returns>
    public Task<IReadOnlyList<WorkflowCalendarHoliday>> UpsertAsync(
        WorkflowBusinessCalendar calendar,
        IReadOnlyList<WorkflowPublicHoliday> days,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(calendar);
        ArgumentNullException.ThrowIfNull(days);
        return UpsertCoreAsync(calendar, days, cancellationToken);
    }

    private async Task<IReadOnlyList<WorkflowCalendarHoliday>> UpsertCoreAsync(
        WorkflowBusinessCalendar calendar,
        IReadOnlyList<WorkflowPublicHoliday> days,
        CancellationToken cancellationToken)
    {
        var id = calendar.Id;
        var listed = (await holidays.ListAsync(h => h.CalendarId == id, cancellationToken).ConfigureAwait(false)).ToDictionary(h => h.HolidayDate);
        List<WorkflowCalendarHoliday> written = [];
        foreach (var day in days)
        {
            var known = listed.TryGetValue(day.Date, out var row);
            row ??= new WorkflowCalendarHoliday { CalendarId = id, HolidayDate = day.Date };
            row.Name = day.Name;
            row.HolidayType = day.Type;
            row.Region = day.Region;
            if (known)
            {
                holidays.Update(row);
            }
            else
            {
                row.AssignTenant(calendar.TenantId);
                await holidays.AddAsync(row, cancellationToken).ConfigureAwait(false);
            }

            written.Add(row);
        }

        return written;
    }
}
