// <copyright file="UpdateProfilerSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Changes the profiler thresholds; a missing value is kept.</summary>
public sealed record UpdateProfilerSettingsCommand : IRequest<ProfilerSettings>
{
    /// <summary>Gets the slow statement threshold.</summary>
    public int? SlowQueryThresholdMs { get; init; }

    /// <summary>Gets the N+1 threshold.</summary>
    public int? NPlusOneThreshold { get; init; }

    /// <summary>Gets whether plans are captured.</summary>
    public bool? ExplainEnabled { get; init; }

    /// <summary>Gets the endpoint p95 alert threshold.</summary>
    public int? AlertEndpointP95Ms { get; init; }

    /// <summary>Gets the database share alert threshold.</summary>
    public double? AlertTenantSharePct { get; init; }

    /// <summary>Gets the connector latency threshold.</summary>
    public int? AlertConnectorLatencyMs { get; init; }

    /// <summary>Gets the retention in days.</summary>
    public int? RetentionDays { get; init; }
}
