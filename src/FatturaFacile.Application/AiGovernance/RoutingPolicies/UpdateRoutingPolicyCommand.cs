// <copyright file="UpdateRoutingPolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.RoutingPolicies;

/// <summary>
/// Changes a routing rule; only the fields that are sent change, and an empty key keeps the stored one (Laravel
/// "RoutingPolicyController@update").
/// </summary>
public sealed record UpdateRoutingPolicyCommand : RoutingPolicyFields, ICommand<RoutingPolicyDto>, ITransactionalRequest
{
    /// <summary>Gets the rule.</summary>
    public Guid Id { get; init; }
}
