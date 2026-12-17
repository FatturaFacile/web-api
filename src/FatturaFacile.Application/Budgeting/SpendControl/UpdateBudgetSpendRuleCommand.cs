// <copyright file="UpdateBudgetSpendRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Changes the sent fields of a spend rule.</summary>
public sealed record UpdateBudgetSpendRuleCommand : BudgetSpendRuleFields, ICommand<BudgetSpendRuleDto>, ITransactionalRequest
{
    /// <summary>Gets the rule.</summary>
    public required Guid Id { get; init; }
}
