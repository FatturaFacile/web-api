// <copyright file="MpsBucketSync.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MasterSchedule.Engine;
using FatturaFacile.Domain.MasterSchedule;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MasterSchedule.Common;

/// <summary>Aligns the buckets of a horizon with its window, calendar and time fences.</summary>
/// <param name="store">The schedule reader.</param>
/// <param name="buckets">The buckets.</param>
/// <param name="workingDays">The calendar.</param>
public sealed class MpsBucketSync(MpsStore store, IRepository<MpsTimeBucket> buckets, MpsWorkingDays workingDays)
{
    /// <summary>Builds the buckets of every schedule without saving them; unreleased buckets outside the window are removed.</summary>
    /// <param name="horizon">The horizon.</param>
    /// <param name="schedules">The schedules.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The buckets per schedule, in period order, and the ones to add.</returns>
    public Task<(IReadOnlyDictionary<Guid, IReadOnlyList<MpsTimeBucket>> Rows, IReadOnlySet<Guid> Added)> SyncAsync(
        MpsPlanningHorizon horizon, IReadOnlyList<MpsItemSchedule> schedules, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(horizon);
        ArgumentNullException.ThrowIfNull(schedules);
        return SyncAsyncCoreAsync(horizon, schedules, cancellationToken);
    }

    /// <summary>Stages the buckets for saving.</summary>
    /// <param name="rows">The buckets.</param>
    /// <param name="added">The new ones.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task StageAsync(IEnumerable<MpsTimeBucket> rows, IReadOnlySet<Guid> added, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(added);
        return StageAsyncCoreAsync(rows, added, cancellationToken);
    }

    private async Task<(IReadOnlyDictionary<Guid, IReadOnlyList<MpsTimeBucket>> Rows, IReadOnlySet<Guid> Added)> SyncAsyncCoreAsync(
        MpsPlanningHorizon horizon, IReadOnlyList<MpsItemSchedule> schedules, CancellationToken cancellationToken)
    {
        var periods = MpsBucketPlanner.Plan(horizon.HorizonStart, horizon.HorizonEnd, horizon.BucketGranularity);
        var days = await workingDays.CountAsync(horizon.WorkingCalendarId, periods, cancellationToken).ConfigureAwait(false);
        var existing = await store.BucketsAsync(horizon.Id, cancellationToken).ConfigureAwait(false);
        var rows = new Dictionary<Guid, IReadOnlyList<MpsTimeBucket>>();
        var added = new HashSet<Guid>();
        foreach (var schedule in schedules)
        {
            var old = existing[schedule.Id].ToDictionary(b => (b.PeriodStart, b.PeriodEnd));
            var list = new List<MpsTimeBucket>(periods.Count);
            foreach (var period in periods)
            {
                if (!old.Remove((period.Start, period.End), out var bucket))
                {
                    bucket = new MpsTimeBucket { ScheduleId = schedule.Id, HorizonId = horizon.Id, PeriodStart = period.Start, PeriodEnd = period.End };
                    _ = added.Add(bucket.Id);
                }

                bucket.BucketIndex = period.Index;
                bucket.WorkingDaysCount = days[period.Index];
                bucket.TimeFenceZone = MpsTimeFences.Classify(horizon.AnchorDate, period.Start, horizon.FrozenTimeFenceDays, horizon.SlushyTimeFenceDays);
                bucket.IsFrozen = bucket.IsManuallyLocked || bucket.ReleasedAt is not null
                    || string.Equals(bucket.TimeFenceZone, MpsVocabulary.Frozen, StringComparison.Ordinal);
                list.Add(bucket);
            }

            foreach (var stale in old.Values.Where(b => b.ReleasedAt is null))
            {
                buckets.Remove(stale);
            }

            rows[schedule.Id] = list;
        }

        return (rows, added);
    }

    private async Task StageAsyncCoreAsync(IEnumerable<MpsTimeBucket> rows, IReadOnlySet<Guid> added, CancellationToken cancellationToken)
    {
        foreach (var bucket in rows)
        {
            if (added.Contains(bucket.Id))
            {
                await buckets.AddAsync(bucket, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                buckets.Update(bucket);
            }
        }
    }
}
