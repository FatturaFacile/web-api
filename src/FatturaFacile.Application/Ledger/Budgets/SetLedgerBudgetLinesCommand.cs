// <copyright file="SetLedgerBudgetLinesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// Replaces all the lines of a draft budget (Laravel "LedgerBudgetController@setLines").
/// </summary>
public sealed record SetLedgerBudgetLinesCommand : ICommand<LedgerBudgetDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the budget.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Gets the new lines.
    /// </summary>
    public IReadOnlyList<LedgerBudgetLineInput>? Lines { get; init; }
}
