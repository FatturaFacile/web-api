// <copyright file="WorkLocationSummary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>
/// Counts the worked days of a user by work location for a period. A day counts once: with the location of its daily
/// record when set, otherwise the location of the first clock event of the local day that carries one; a day with records
/// but no location is "unspecified". Remote work days are the home based ones (remote and smart working).
/// </summary>
/// <param name="days">The daily records.</param>
/// <param name="events">The clock events.</param>
public sealed class WorkLocationSummary(IRepository<DailyTimeRecord> days, IRepository<ClockEvent> events)
{
    private const string Unspecified = "unspecified";

    /// <summary>Counts the days.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="from">The first local day.</param>
    /// <param name="to">The last local day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The days by location, with the remote work days and the total.</returns>
    public async Task<IReadOnlyDictionary<string, int>> DaysByLocationAsync(Guid userId, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var found = new Dictionary<DateOnly, string?>();
        foreach (var record in await days.ListAsync(x => x.UserId == userId && x.WorkDate >= from && x.WorkDate <= to, cancellationToken).ConfigureAwait(false))
        {
            found[record.WorkDate] = record.WorkLocation;
        }

        var start = TimeClock.StartOfDayUtc(from);
        var end = TimeClock.StartOfDayUtc(to.AddDays(1));
        var clockEvents = await events.ListAsync(x => x.UserId == userId && x.VoidedAt == null && x.OccurredAt >= start && x.OccurredAt < end, cancellationToken).ConfigureAwait(false);
        foreach (var clockEvent in clockEvents.OrderBy(x => x.OccurredAt).ThenBy(x => x.CreatedAt))
        {
            var day = TimeClock.LocalDay(clockEvent.OccurredAt);
            if (!found.TryGetValue(day, out var known) || known is null)
            {
                found[day] = clockEvent.WorkLocation ?? known;
            }
        }

        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var location in WorkLocations.All)
        {
            counts[location] = 0;
        }

        counts[Unspecified] = 0;
        foreach (var location in found.Values)
        {
            counts[location ?? Unspecified]++;
        }

        counts["remote_work_days"] = counts[WorkLocations.Remote] + counts[WorkLocations.SmartWorking];
        counts["total_days"] = found.Count;
        return counts;
    }
}
