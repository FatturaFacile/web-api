// <copyright file="ReportingClasses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The class of an account for the cash flow statement and the ratios (Laravel enum "ReportingClass").
/// </summary>
public static class ReportingClasses
{
    /// <summary>
    /// Cash and bank accounts.
    /// </summary>
    public const string Cash = "cash";

    /// <summary>
    /// Trade receivables.
    /// </summary>
    public const string Receivable = "receivable";

    /// <summary>
    /// Inventory.
    /// </summary>
    public const string Inventory = "inventory";

    /// <summary>
    /// Other current assets.
    /// </summary>
    public const string OtherCurrentAsset = "other_current_asset";

    /// <summary>
    /// Non-current assets.
    /// </summary>
    public const string NonCurrentAsset = "non_current_asset";

    /// <summary>
    /// Current liabilities.
    /// </summary>
    public const string CurrentLiability = "current_liability";

    /// <summary>
    /// Non-current liabilities.
    /// </summary>
    public const string NonCurrentLiability = "non_current_liability";

    /// <summary>
    /// Equity.
    /// </summary>
    public const string Equity = "equity";

    /// <summary>
    /// Expenses that do not move cash (depreciation, provisions).
    /// </summary>
    public const string NonCashExpense = "non_cash_expense";

    /// <summary>
    /// Gets every accepted reporting class.
    /// </summary>
    public static IReadOnlyList<string> All { get; } =
    [
        Cash,
        Receivable,
        Inventory,
        OtherCurrentAsset,
        NonCurrentAsset,
        CurrentLiability,
        NonCurrentLiability,
        Equity,
        NonCashExpense,
    ];

    /// <summary>
    /// Determines whether a value is a reporting class.
    /// </summary>
    /// <param name="value">The candidate.</param>
    /// <returns><see langword="true"/> when the value is a reporting class.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
