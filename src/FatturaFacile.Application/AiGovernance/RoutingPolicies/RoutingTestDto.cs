// <copyright file="RoutingTestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.RoutingPolicies;

/// <summary>
/// The result of the connection test of a rule.
/// </summary>
/// <param name="Ok">Whether every route answered.</param>
/// <param name="Results">The result of the primary route and of the fallback.</param>
public sealed record RoutingTestDto(bool Ok, IReadOnlyList<RoutingProbeResultDto> Results);
