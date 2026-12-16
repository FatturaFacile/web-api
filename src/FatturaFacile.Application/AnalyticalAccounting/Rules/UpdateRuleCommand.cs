// <copyright file="UpdateRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Rules;

/// <summary>Changes a derivation rule: the name and the priority are always sent, the other fields only when they change.</summary>
public sealed record UpdateRuleCommand : RuleFields, ICommand<DerivationRuleDto>, ITransactionalRequest
{
    /// <summary>Gets the rule.</summary>
    public Guid Id { get; init; }
}
