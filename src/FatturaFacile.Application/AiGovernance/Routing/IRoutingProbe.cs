// <copyright file="IRoutingProbe.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.Routing;

/// <summary>
/// The connection test of a route: a one word prompt that carries no business data (Laravel "RoutingPolicyService::probe"). The
/// adapters of the model providers implement it.
/// </summary>
public interface IRoutingProbe
{
    /// <summary>Sends the test prompt to a route.</summary>
    /// <param name="route">The route.</param>
    /// <param name="apiKey">The key of the provider, when the rule stores one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether the provider answered.</returns>
    public Task<RouteProbeOutcome> ProbeAsync(ResolvedRoute route, string? apiKey, CancellationToken cancellationToken);
}
