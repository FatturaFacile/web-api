// <copyright file="MetricSnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Observability;

/// <summary>
/// The traffic of one instance since its previous snapshot, with the gauges of that moment (table
/// "observability_metric_snapshots"). A window is the sum of its snapshots, so restarts and several instances add up.
/// </summary>
public sealed class MetricSnapshot : IEntity
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; } = Guid.CreateVersion7();

    /// <summary>Gets or sets the requests.</summary>
    public long Requests { get; set; }

    /// <summary>Gets or sets the 5xx responses.</summary>
    public long Errors { get; set; }

    /// <summary>Gets or sets the requests of the authentication routes.</summary>
    public long AuthRequests { get; set; }

    /// <summary>Gets or sets the 5xx responses of the authentication routes.</summary>
    public long AuthErrors { get; set; }

    /// <summary>Gets or sets the request counts per duration bucket as a JSON array.</summary>
    public string DurationBucketsJson { get; set; } = "[]";

    /// <summary>Gets or sets the slow database statements.</summary>
    public long SlowQueries { get; set; }

    /// <summary>Gets or sets the seconds covered.</summary>
    public int IntervalSeconds { get; set; }

    /// <summary>Gets or sets the open database connections, when the engine tells.</summary>
    public int? DbConnections { get; set; }

    /// <summary>Gets or sets the maximum database connections, when the engine tells.</summary>
    public int? DbMaxConnections { get; set; }

    /// <summary>Gets or sets a value indicating whether the database answered.</summary>
    public bool DbHealthy { get; set; }

    /// <summary>Gets or sets the institutional connectors in outage.</summary>
    public int ConnectorsDown { get; set; }

    /// <summary>Gets or sets the memory of the process in megabytes.</summary>
    public int MemoryMb { get; set; }

    /// <summary>Gets or sets the instant (UTC).</summary>
    public DateTime RecordedAt { get; set; }

    /// <inheritdoc/>
    public void EnsureIdentity()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.CreateVersion7();
        }
    }
}
