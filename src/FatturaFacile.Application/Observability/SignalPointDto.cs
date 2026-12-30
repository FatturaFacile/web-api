// <copyright file="SignalPointDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Observability;

/// <summary>One step of the golden signals series.</summary>
public sealed record SignalPointDto
{
    /// <summary>Gets the end of the step (UTC).</summary>
    public DateTime At { get; init; }

    /// <summary>Gets the requests per second.</summary>
    public double RequestsPerSecond { get; init; }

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

    /// <summary>Gets the database saturation in percent.</summary>
    public double? DbSaturationPercent { get; init; }
}
