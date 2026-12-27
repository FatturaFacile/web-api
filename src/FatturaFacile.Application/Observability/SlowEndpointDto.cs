// <copyright file="SlowEndpointDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Observability;

/// <summary>The latency of a route.</summary>
public sealed record SlowEndpointDto
{
    /// <summary>Gets the method.</summary>
    public required string Method { get; init; }

    /// <summary>Gets the route template.</summary>
    public required string Route { get; init; }

    /// <summary>Gets the sampled requests.</summary>
    public int Requests { get; init; }

    /// <summary>Gets the average duration.</summary>
    public double AvgMs { get; init; }

    /// <summary>Gets the median.</summary>
    [JsonPropertyName("p50_ms")]
    public double P50Ms { get; init; }

    /// <summary>Gets the 95th percentile.</summary>
    [JsonPropertyName("p95_ms")]
    public double P95Ms { get; init; }

    /// <summary>Gets the 99th percentile.</summary>
    [JsonPropertyName("p99_ms")]
    public double P99Ms { get; init; }

    /// <summary>Gets the average database commands.</summary>
    public double AvgDbQueries { get; init; }

    /// <summary>Gets the average database time.</summary>
    public double AvgDbMs { get; init; }

    /// <summary>Gets the share of server errors, percent.</summary>
    public double ErrorRate { get; init; }

    /// <summary>Gets the trace of the slowest request.</summary>
    public string? LastTraceId { get; init; }
}
