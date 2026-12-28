// <copyright file="SnapshotRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Observability;

/// <summary>Stores the traffic since the previous snapshot with the gauges of this moment.</summary>
/// <param name="counters">The counters.</param>
/// <param name="gauges">The database gauges.</param>
/// <param name="snapshots">The snapshots.</param>
/// <param name="connectors">The connector states.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class SnapshotRecorder(
    TrafficCounters counters,
    IDatabaseGaugeReader gauges,
    IRepository<MetricSnapshot> snapshots,
    IRepository<ConnectorStatus> connectors,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
{
    /// <summary>Records one snapshot.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task RecordAsync(CancellationToken cancellationToken)
    {
        var database = await gauges.ReadAsync(cancellationToken).ConfigureAwait(false);
        var down = await connectors.CountAsync(c => c.Status == ConnectorStates.Outage, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var totals = counters.Drain();
        await snapshots.AddAsync(
            new MetricSnapshot
            {
                Requests = totals.Requests,
                Errors = totals.Errors,
                AuthRequests = totals.AuthRequests,
                AuthErrors = totals.AuthErrors,
                DurationBucketsJson = JsonSerializer.Serialize(totals.Buckets),
                SlowQueries = totals.SlowQueries,
                IntervalSeconds = Math.Max(1, (int)(now - totals.Since).TotalSeconds),
                DbConnections = database.Connections,
                DbMaxConnections = database.MaxConnections,
                DbHealthy = database.Healthy,
                ConnectorsDown = down,
                MemoryMb = (int)(Environment.WorkingSet / 1_048_576),
                RecordedAt = now,
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
