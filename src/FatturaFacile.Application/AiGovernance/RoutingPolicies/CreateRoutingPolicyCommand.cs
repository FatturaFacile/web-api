// <copyright file="CreateRoutingPolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.RoutingPolicies;

/// <summary>
/// Adds a routing rule; it is refused when it would send confidential data to a model that is not sovereign (Laravel
/// "RoutingPolicyController@store").
/// </summary>
public sealed record CreateRoutingPolicyCommand : RoutingPolicyFields, ICommand<RoutingPolicyDto>, ITransactionalRequest;
