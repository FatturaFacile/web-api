// <copyright file="WindowStats.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Domain.Observability;

namespace FatturaFacile.Application.Observability;

/// <summary>Latency, traffic, errors and saturation of a time window.</summary>
public sealed record WindowStats
{
    /// <summary>Gets a value indicating whether anything was measured.</summary>
    [JsonIgnore]
    public bool HasData { get; init; }

    /// <summary>Gets the requests.</summary>
    public long Requests { get; init; }

    /// <summary>Gets the requests per second.</summary>
    public double RequestsPerSecond { get; init; }

    /// <summary>Gets the 5xx responses.</summary>
    public long Errors { get; init; }

    /// <summary>Gets the share of 5xx responses in percent.</summary>
    public double ErrorRatePercent { get; init; }

    /// <summary>Gets the median duration.</summary>
    [JsonPropertyName("p50_ms")]
    public double? P50Ms { get; init; }

    /// <summary>Gets the 95th percentile.</summary>
    [JsonPropertyName("p95_ms")]
    public double? P95Ms { get; init; }

    /// <summary>Gets the 99th percentile.</summary>
    [JsonPropertyName("p99_ms")]
    public double? P99Ms { get; init; }

    /// <summary>Gets the slow database statements.</summary>
    public long SlowQueries { get; init; }

    /// <summary>Gets the database connections in use in percent; <see langword="null"/> when the engine does not tell.</summary>
    public double? DbSaturationPercent { get; init; }

    /// <summary>Gets the failing health checks.</summary>
    public int HealthFailures { get; init; }

    /// <summary>Gets the connectors in outage.</summary>
    public int ConnectorsDown { get; init; }

    /// <summary>Gets the memory in megabytes.</summary>
    public int MemoryMb { get; init; }

    /// <summary>Gets the seconds covered.</summary>
    public int WindowSeconds { get; init; }

    /// <summary>The value an alert metric has in this window.</summary>
    /// <param name="metric">One of <see cref="AlertMetrics"/>.</param>
    /// <returns>The value, or <see langword="null"/> for an unknown metric.</returns>
    public double? ValueOf(string metric) => metric switch
    {
        AlertMetrics.HttpP95Ms => P95Ms ?? 0,
        AlertMetrics.HttpP99Ms => P99Ms ?? 0,
        AlertMetrics.HttpErrorRate => ErrorRatePercent,
        AlertMetrics.DbSlowQueries => SlowQueries,
        AlertMetrics.DbConnectionSaturation => DbSaturationPercent ?? 0,
        AlertMetrics.ConnectorsDown => ConnectorsDown,
        AlertMetrics.HealthCheckFailures => HealthFailures,
        _ => null,
    };
}
