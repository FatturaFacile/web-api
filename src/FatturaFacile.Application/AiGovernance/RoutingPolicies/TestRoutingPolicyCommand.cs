// <copyright file="TestRoutingPolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.RoutingPolicies;

/// <summary>
/// Tests the connection of the primary route of a rule, and of its fallback when there is one, with a one word prompt (Laravel
/// "RoutingPolicyController@test"). The prompt carries no business data.
/// </summary>
/// <param name="Id">The rule.</param>
public sealed record TestRoutingPolicyCommand(Guid Id) : ICommand<RoutingTestDto>;
