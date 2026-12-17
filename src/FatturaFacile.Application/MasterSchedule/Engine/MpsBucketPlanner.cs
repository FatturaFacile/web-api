// <copyright file="MpsBucketPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MasterSchedule;

namespace FatturaFacile.Application.MasterSchedule.Engine;

/// <summary>Cuts a horizon into periods.</summary>
public static class MpsBucketPlanner
{
    /// <summary>The most periods of a horizon.</summary>
    public const int MaxBuckets = 400;

    /// <summary>Counts the periods and cuts them; weeks end on Sunday.</summary>
    /// <param name="start">The first day.</param>
    /// <param name="end">The last day.</param>
    /// <param name="granularity">The granularity.</param>
    /// <returns>The periods, at most one more than <see cref="MaxBuckets"/> to report an excess.</returns>
    public static IReadOnlyList<MpsPeriod> Plan(DateOnly start, DateOnly end, string granularity)
    {
        var periods = new List<MpsPeriod>();
        var cursor = start;
        while (cursor <= end && periods.Count <= MaxBuckets)
        {
            var natural = granularity switch
            {
                MpsVocabulary.Daily => cursor,
                MpsVocabulary.Weekly => cursor.AddDays((7 - (int)cursor.DayOfWeek) % 7),
                _ => new DateOnly(cursor.Year, cursor.Month, DateTime.DaysInMonth(cursor.Year, cursor.Month)),
            };
            var last = natural < end ? natural : end;
            periods.Add(new MpsPeriod(periods.Count, cursor, last));
            cursor = last.AddDays(1);
        }

        return periods;
    }
}
