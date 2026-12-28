// <copyright file="ConnectorEvaluation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Observability;

namespace FatturaFacile.Application.Observability;

/// <summary>Derives the state of a connector from its latest probes.</summary>
public static class ConnectorEvaluation
{
    /// <summary>Evaluates a connector.</summary>
    /// <param name="recent">The latest probes, newest first.</param>
    /// <param name="uptime24H">The availability of the last 24 hours, percent.</param>
    /// <param name="degradedLatencyMs">The latency above which the connector is degraded.</param>
    /// <param name="maintenance">Whether maintenance is declared.</param>
    /// <param name="options">The settings.</param>
    /// <returns>The state, one of <see cref="ConnectorStates"/>.</returns>
    public static string Evaluate(IReadOnlyList<ConnectorCheck> recent, double uptime24H, int degradedLatencyMs, bool maintenance, ObservabilityOptions options)
    {
        ArgumentNullException.ThrowIfNull(recent);
        ArgumentNullException.ThrowIfNull(options);
        if (maintenance)
        {
            return ConnectorStates.Maintenance;
        }

        if (recent.Count == 0)
        {
            return ConnectorStates.Operational;
        }

        var last = recent[0];
        if (!last.Ok)
        {
            var needed = Math.Max(1, options.OutageAfterFailures);
            var allFailed = recent.Count >= needed && recent.Take(needed).All(c => !c.Ok);
            return allFailed ? ConnectorStates.Outage : ConnectorStates.Degraded;
        }

        var degraded = last.LatencyMs > degradedLatencyMs
            || uptime24H < options.DegradedUptimePct
            || last.TlsDaysRemaining < options.TlsWarningDays;
        return degraded ? ConnectorStates.Degraded : ConnectorStates.Operational;
    }
}
