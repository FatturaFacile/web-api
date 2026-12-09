// <copyright file="UpdateRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AgentCommissions.Rules;

/// <summary>
/// Changes a commission rule; sending the tiers replaces them.
/// </summary>
public sealed record UpdateRuleCommand : RuleFields, ICommand<RuleDto>, ITransactionalRequest
{
    /// <summary>Gets the rule.</summary>
    public Guid Id { get; init; }
}
