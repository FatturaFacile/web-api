// <copyright file="MpsRccpReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MasterSchedule.Queries;
using FatturaFacile.Domain.MasterSchedule;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MasterSchedule.Common;

/// <summary>Reads the stored capacity series of a horizon.</summary>
/// <param name="loads">The loads.</param>
public sealed class MpsRccpReader(IRepository<MpsRccpLoad> loads)
{
    /// <summary>Summarizes the loads per work centre.</summary>
    /// <param name="horizon">The horizon.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The summary.</returns>
    public Task<MpsRccpDto> ReadAsync(MpsPlanningHorizon horizon, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(horizon);
        return ReadAsyncCoreAsync(horizon, cancellationToken);
    }

    private async Task<MpsRccpDto> ReadAsyncCoreAsync(MpsPlanningHorizon horizon, CancellationToken cancellationToken)
    {
        var horizonId = horizon.Id;
        var rows = await loads.ListAsync(l => l.HorizonId == horizonId, cancellationToken).ConfigureAwait(false);
        var centers = rows.OrderBy(l => l.WorkCenterName, StringComparer.Ordinal).ThenBy(l => l.PeriodStart)
            .GroupBy(l => l.WorkCenterId)
            .Select(g => new MpsRccpCenterDto(
                g.Key,
                g.First().WorkCenterName,
                g.Max(l => l.LoadPct),
                g.Count(l => l.IsOverloaded),
                [.. g.Select(l => new MpsRccpBucketDto(l.PeriodStart, l.PeriodEnd, l.AvailableHours, l.RequiredHours, l.LoadPct, l.IsOverloaded))]))
            .ToList();
        return new(centers, centers.Sum(c => c.OverloadedBuckets), horizon.LastRecalculatedAt);
    }
}
