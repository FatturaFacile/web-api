// <copyright file="GenerateAccrualClosingEntriesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// Generates the closing entries of the pending accruals and deferrals at the end of a fiscal year (Laravel
/// "AccrualController@generateClosingEntries").
/// </summary>
public sealed record GenerateAccrualClosingEntriesCommand : ICommand<AccrualClosingResultDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the fiscal year; the year of the code, or the current one, when empty.
    /// </summary>
    public Guid? FiscalYearId { get; init; }

    /// <summary>
    /// Gets the year code to look the fiscal year up by.
    /// </summary>
    public int? Year { get; init; }

    /// <summary>
    /// Gets the items to close; every pending item when empty.
    /// </summary>
    public IReadOnlyList<AccrualItemKey>? ItemKeys { get; init; }

    /// <summary>
    /// Gets the balance sheet account to use for each accrual type, instead of the default posting account.
    /// </summary>
    public IReadOnlyDictionary<string, Guid?>? BalanceSheetAccounts { get; init; }

    /// <summary>
    /// Gets a value indicating whether the reversal entries are posted at once for the entries just closed.
    /// </summary>
    public bool AutoGenerateReversals { get; init; }
}
