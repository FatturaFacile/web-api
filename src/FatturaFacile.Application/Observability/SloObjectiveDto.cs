// <copyright file="SloObjectiveDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>A service level objective.</summary>
public sealed record SloObjectiveDto
{
    /// <summary>Gets the component.</summary>
    public string Component { get; init; } = string.Empty;

    /// <summary>Gets the availability target in percent.</summary>
    public double AvailabilityTarget { get; init; }

    /// <summary>Gets the latency target in milliseconds.</summary>
    public int LatencyTargetMs { get; init; }

    /// <summary>Gets the share of requests that must meet the latency, in percent.</summary>
    public double LatencyComplianceTarget { get; init; }

    /// <summary>Gets the window in days.</summary>
    public int WindowDays { get; init; }
}
