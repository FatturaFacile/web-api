// <copyright file="BulkBudgetLinesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Creates and changes lines of a draft plan in one batch.</summary>
public sealed record BulkBudgetLinesCommand : ICommand<BudgetPlanDto>, ITransactionalRequest
{
    /// <summary>Gets the plan.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the lines (1 to 500).</summary>
    public IReadOnlyList<BudgetLineInput> Lines { get; init; } = [];
}
