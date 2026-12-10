// <copyright file="ResolvedRoute.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;

namespace FatturaFacile.Application.AiGovernance.Routing;

/// <summary>
/// The route the sovereign router chose: provider, model, endpoint, region and the guarantees that make it compliant (Laravel
/// "ResolvedRoute"). The key of the provider is not part of it.
/// </summary>
/// <param name="RoutingPolicyId">The rule the route comes from.</param>
/// <param name="Provider">The provider.</param>
/// <param name="Model">The model.</param>
/// <param name="Endpoint">The endpoint.</param>
/// <param name="Region">The region.</param>
/// <param name="SovereignLocal">Whether the model runs on the infrastructure of the company.</param>
/// <param name="ZeroDataRetention">Whether the provider keeps nothing.</param>
/// <param name="MaxTokens">The most tokens of a request.</param>
/// <param name="TemperatureCap">The highest temperature of a request.</param>
/// <param name="IsFallback">Whether the route is the fallback of the rule.</param>
public sealed record ResolvedRoute(
    Guid RoutingPolicyId,
    string Provider,
    string Model,
    string? Endpoint,
    string Region,
    bool SovereignLocal,
    bool ZeroDataRetention,
    int MaxTokens,
    decimal TemperatureCap,
    bool IsFallback = false)
{
    /// <summary>Gets a value indicating whether the route is sovereign: on the infrastructure of the company, or in a Swiss or EU region with zero data retention.</summary>
    public bool IsSovereign => SovereignLocal || (ZeroDataRetention && RegionCodes.IsSovereign(Region));

    /// <summary>Describes the route for the screens.</summary>
    /// <returns>The description.</returns>
    public RouteDescriptionDto Describe() => new(RoutingPolicyId, Provider, Model, Region, SovereignLocal, ZeroDataRetention, IsSovereign, IsFallback);
}
