// <copyright file="BankAccountGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Banking;

namespace FatturaFacile.Application.Treasury.BankAccounts;

/// <summary>
/// The columns of the bank accounts a grid may filter, sort and list.
/// </summary>
public static class BankAccountGridColumns
{
    /// <summary>Gets the column map.</summary>
    public static GridColumnMap<BankAccount> Map { get; } = new GridColumnMap<BankAccount>()
        .Add("id", a => a.Id)
        .Add("bank_name", a => a.BankName)
        .Add("branch_name", a => a.BranchName)
        .Add("iban", a => a.Iban)
        .Add("bic_swift", a => a.BicSwift)
        .Add("currency", a => a.Currency)
        .Add("account_type", a => a.AccountType)
        .Add("current_balance", a => a.CurrentBalance)
        .Add("available_balance", a => a.AvailableBalance)
        .Add("is_default", a => a.IsDefault)
        .Add("is_active", a => a.IsActive)
        .Add("created_at", a => a.CreatedAt);
}
