// <copyright file="BankReconciliationRuleListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Banking;

namespace FatturaFacile.Application.Banking.Rules;

/// <summary>
/// Listing rules of the bank reconciliation rules: the grid columns.
/// </summary>
public static class BankReconciliationRuleListing
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<BankReconciliationRule> Columns { get; } = new GridColumnMap<BankReconciliationRule>()
        .Add("id", r => r.Id)
        .Add("name", r => r.Name)
        .Add("priority", r => r.Priority)
        .Add("is_active", r => r.IsActive)
        .Add("direction", r => r.Direction)
        .Add("category", r => r.Category)
        .Add("ledger_account_code", r => r.LedgerAccountCode)
        .Add("created_at", r => r.CreatedAt);
}
