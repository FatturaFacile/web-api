// <copyright file="ListRoutingPoliciesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AiOrchestrator.Policies;

/// <summary>
/// Lists the routing policies of the company and the provider catalogue.
/// </summary>
public sealed record ListRoutingPoliciesQuery : IRequest<RoutingPoliciesOverviewDto>;
