// <copyright file="GetRoutingPolicyQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.RoutingPolicies;

/// <summary>
/// Reads a routing rule (Laravel "RoutingPolicyController@show").
/// </summary>
/// <param name="Id">The rule.</param>
public sealed record GetRoutingPolicyQuery(Guid Id) : IQuery<RoutingPolicyDto>;
