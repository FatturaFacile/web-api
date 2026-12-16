// <copyright file="UpdateBudgetPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Changes a draft plan.</summary>
public sealed record UpdateBudgetPlanCommand : BudgetPlanFields, ICommand<BudgetPlanDto>, ITransactionalRequest
{
    /// <summary>Gets the plan.</summary>
    public Guid Id { get; init; }
}
