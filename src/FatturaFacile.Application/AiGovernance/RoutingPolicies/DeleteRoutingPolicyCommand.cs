// <copyright file="DeleteRoutingPolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.RoutingPolicies;

/// <summary>
/// Removes a routing rule (Laravel "RoutingPolicyController@destroy").
/// </summary>
/// <param name="Id">The rule.</param>
public sealed record DeleteRoutingPolicyCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
