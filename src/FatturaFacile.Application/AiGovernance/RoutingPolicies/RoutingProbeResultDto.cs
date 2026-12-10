// <copyright file="RoutingProbeResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.RoutingPolicies;

/// <summary>
/// The result of the connection test of one route.
/// </summary>
/// <param name="Which">"primary" or "fallback".</param>
/// <param name="Ok">Whether the provider answered.</param>
/// <param name="Provider">The provider.</param>
/// <param name="Model">The model.</param>
/// <param name="LatencyMs">The latency of the answer.</param>
/// <param name="Error">The reason the provider did not answer.</param>
public sealed record RoutingProbeResultDto(string Which, bool Ok, string Provider, string Model, int? LatencyMs, string? Error);
