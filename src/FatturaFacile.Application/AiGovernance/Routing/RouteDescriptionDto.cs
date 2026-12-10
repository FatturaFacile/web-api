// <copyright file="RouteDescriptionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.Routing;

/// <summary>
/// The public description of a route (Laravel "ResolvedRoute::describe"): never the key.
/// </summary>
/// <param name="RoutingPolicyId">The rule the route comes from.</param>
/// <param name="Provider">The provider.</param>
/// <param name="Model">The model.</param>
/// <param name="RegionCode">The region.</param>
/// <param name="IsSovereignLocal">Whether the model runs on the infrastructure of the company.</param>
/// <param name="ZeroDataRetention">Whether the provider keeps nothing.</param>
/// <param name="IsSovereign">Whether the route is sovereign.</param>
/// <param name="IsFallback">Whether the route is the fallback of the rule.</param>
public sealed record RouteDescriptionDto(
    Guid RoutingPolicyId,
    string Provider,
    string Model,
    string RegionCode,
    bool IsSovereignLocal,
    bool ZeroDataRetention,
    bool IsSovereign,
    bool IsFallback);
