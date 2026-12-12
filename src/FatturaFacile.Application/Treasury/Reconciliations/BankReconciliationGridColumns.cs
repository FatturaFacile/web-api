// <copyright file="BankReconciliationGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.Reconciliations;

/// <summary>
/// The columns of the bank reconciliations a grid may filter, sort and list.
/// </summary>
public static class BankReconciliationGridColumns
{
    /// <summary>Gets the column map.</summary>
    public static GridColumnMap<BankReconciliation> Map { get; } = new GridColumnMap<BankReconciliation>()
        .Add("id", r => r.Id)
        .Add("bank_account_id", r => r.BankAccountId)
        .Add("reconciliation_number", r => r.ReconciliationNumber)
        .Add("period_start_date", r => r.PeriodStartDate)
        .Add("period_end_date", r => r.PeriodEndDate)
        .Add("bank_statement_balance", r => r.BankStatementBalance)
        .Add("gl_book_balance", r => r.GlBookBalance)
        .Add("difference_amount", r => r.DifferenceAmount)
        .Add("status", r => r.Status)
        .Add("created_at", r => r.CreatedAt);
}
