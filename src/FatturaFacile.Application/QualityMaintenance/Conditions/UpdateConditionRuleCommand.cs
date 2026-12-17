// <copyright file="UpdateConditionRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.Conditions;

/// <summary>Changes a condition rule; the asset cannot change.</summary>
public sealed record UpdateConditionRuleCommand : ConditionRuleFields, ICommand<ConditionRuleDto>, ITransactionalRequest
{
    /// <summary>Gets the rule.</summary>
    public Guid Id { get; init; }
}
