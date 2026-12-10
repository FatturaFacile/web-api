// <copyright file="UpdateBudgetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.Budgets;

/// <summary>
/// Changes a budget (Laravel "BudgetController@update").
/// </summary>
public sealed record UpdateBudgetCommand : BudgetFields, ICommand<BudgetDto>, ITransactionalRequest
{
    /// <summary>Gets the budget.</summary>
    public Guid Id { get; init; }
}
