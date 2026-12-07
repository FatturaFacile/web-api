// <copyright file="CreateLedgerBudgetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// Creates the first version of a budget (Laravel "LedgerBudgetController@store").
/// </summary>
public sealed record CreateLedgerBudgetCommand : ICommand<LedgerBudgetDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the fiscal year.
    /// </summary>
    public Guid? FiscalYearId { get; init; }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; init; }
}
