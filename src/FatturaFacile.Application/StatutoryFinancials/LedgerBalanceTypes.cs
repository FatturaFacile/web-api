// <copyright file="LedgerBalanceTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The statement an account type belongs to.</summary>
public static class LedgerBalanceTypes
{
    /// <summary>Tells whether the type is of the income statement.</summary>
    /// <param name="type">The account type.</param>
    /// <returns><see langword="true"/> for revenue, cost of goods and expense.</returns>
    public static bool IsIncome(string type) => LedgerBalanceReader.IncomeTypes.Contains(type, StringComparer.Ordinal);

    /// <summary>Tells whether the type is of the balance sheet.</summary>
    /// <param name="type">The account type.</param>
    /// <returns><see langword="true"/> for asset, liability, equity and work in progress.</returns>
    public static bool IsBalanceSheet(string type) => LedgerBalanceReader.BalanceSheetTypes.Contains(type, StringComparer.Ordinal);
}
