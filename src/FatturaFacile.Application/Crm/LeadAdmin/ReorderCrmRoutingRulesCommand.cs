// <copyright file="ReorderCrmRoutingRulesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Sets the priority of the routing rules from their order.</summary>
public sealed record ReorderCrmRoutingRulesCommand : ICommand<IReadOnlyList<CrmRoutingRuleDto>>, ITransactionalRequest
{
    /// <summary>Gets the rules in order.</summary>
    public IReadOnlyList<Guid>? Ids { get; init; }
}
