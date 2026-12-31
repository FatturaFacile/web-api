// <copyright file="ProfilerSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>The effective profiler thresholds.</summary>
public sealed record ProfilerSettings
{
    /// <summary>Gets the slow statement threshold in milliseconds.</summary>
    public int SlowQueryThresholdMs { get; init; }

    /// <summary>Gets the number of equal reads that make an N+1 pattern.</summary>
    public int NPlusOneThreshold { get; init; }

    /// <summary>Gets a value indicating whether execution plans are captured.</summary>
    public bool ExplainEnabled { get; init; }

    /// <summary>Gets the endpoint p95 alert threshold in milliseconds.</summary>
    public int AlertEndpointP95Ms { get; init; }

    /// <summary>Gets the database time share that flags a company, percent.</summary>
    public double AlertTenantSharePct { get; init; }

    /// <summary>Gets the connector latency that means degraded, in milliseconds.</summary>
    public int AlertConnectorLatencyMs { get; init; }

    /// <summary>Gets the retention of the diagnostics in days.</summary>
    public int RetentionDays { get; init; }

    /// <summary>The configured defaults.</summary>
    /// <param name="options">The settings.</param>
    /// <returns>The thresholds.</returns>
    public static ProfilerSettings From(ObservabilityOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        return new()
        {
            SlowQueryThresholdMs = options.SlowQueryThresholdMs,
            NPlusOneThreshold = options.NPlusOneThreshold,
            ExplainEnabled = options.ExplainEnabled,
            AlertEndpointP95Ms = options.AlertEndpointP95Ms,
            AlertTenantSharePct = options.AlertTenantSharePct,
            AlertConnectorLatencyMs = options.AlertConnectorLatencyMs,
            RetentionDays = options.RetentionDays,
        };
    }
}
