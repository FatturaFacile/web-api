// <copyright file="UpdateOvertimeRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Changes an overtime rule; the values that are not sent stay as they are.</summary>
public sealed record UpdateOvertimeRuleCommand : OvertimeRuleFields, ICommand<OvertimeRuleDto>, ITransactionalRequest
{
    /// <summary>Gets the rule.</summary>
    public Guid Id { get; init; }
}
