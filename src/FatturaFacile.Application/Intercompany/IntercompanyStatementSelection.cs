// <copyright file="IntercompanyStatementSelection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The statements a request can ask for.
/// </summary>
public static class IntercompanyStatementSelection
{
    /// <summary>All the statements.</summary>
    public const string All = "all";

    /// <summary>The balance sheet.</summary>
    public const string BalanceSheet = "balance_sheet";

    /// <summary>The income statement.</summary>
    public const string IncomeStatement = "income_statement";

    /// <summary>The cash flow statement.</summary>
    public const string CashFlow = "cash_flow";

    /// <summary>Gets the accepted values.</summary>
    public static IReadOnlyList<string> Values { get; } = [All, BalanceSheet, IncomeStatement, CashFlow];
}
