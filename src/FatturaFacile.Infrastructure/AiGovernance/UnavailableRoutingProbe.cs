// <copyright file="UnavailableRoutingProbe.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiGovernance.Routing;

namespace FatturaFacile.Infrastructure.AiGovernance;

/// <summary>
/// The connection test of the routing rules until the adapters of the model providers are ported: no provider is reachable, the
/// test reports <see cref="ErrorCode"/> instead of pretending to succeed.
/// </summary>
public sealed class UnavailableRoutingProbe : IRoutingProbe
{
    /// <summary>The reason reported for every route.</summary>
    public const string ErrorCode = "probe_unavailable";

    /// <inheritdoc/>
    public Task<RouteProbeOutcome> ProbeAsync(ResolvedRoute route, string? apiKey, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(route);
        return Task.FromResult(new RouteProbeOutcome(Ok: false, LatencyMs: null, ErrorCode));
    }
}
