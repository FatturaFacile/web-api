// <copyright file="MpsStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MasterSchedule;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MasterSchedule.Common;

/// <summary>The lookups of the schedule aggregate tables.</summary>
/// <param name="horizons">The horizons.</param>
/// <param name="schedules">The item schedules.</param>
/// <param name="buckets">The buckets.</param>
public sealed class MpsStore(IRepository<MpsPlanningHorizon> horizons, IRepository<MpsItemSchedule> schedules, IRepository<MpsTimeBucket> buckets)
{
    /// <summary>Reads a horizon.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked horizon.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The horizon does not exist.</exception>
    public async Task<MpsPlanningHorizon> HorizonAsync(Guid id, CancellationToken cancellationToken) =>
        await horizons.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw MpsErrors.HorizonNotFound();

    /// <summary>Reads an item schedule.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked schedule.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The schedule does not exist.</exception>
    public async Task<MpsItemSchedule> ScheduleAsync(Guid id, CancellationToken cancellationToken) =>
        await schedules.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw MpsErrors.ScheduleNotFound();

    /// <summary>Lists the schedules of a horizon in the order they were added.</summary>
    /// <param name="horizonId">The horizon.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The schedules.</returns>
    public async Task<IReadOnlyList<MpsItemSchedule>> SchedulesAsync(Guid horizonId, CancellationToken cancellationToken)
    {
        var rows = await schedules.ListAsync(s => s.HorizonId == horizonId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(s => s.CreatedAt).ThenBy(s => s.Id)];
    }

    /// <summary>Lists the buckets of a horizon.</summary>
    /// <param name="horizonId">The horizon.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The buckets grouped by schedule, in period order.</returns>
    public async Task<ILookup<Guid, MpsTimeBucket>> BucketsAsync(Guid horizonId, CancellationToken cancellationToken)
    {
        var rows = await buckets.ListAsync(b => b.HorizonId == horizonId, cancellationToken).ConfigureAwait(false);
        return rows.OrderBy(b => b.BucketIndex).ToLookup(b => b.ScheduleId);
    }
}
