// <copyright file="DssAccountClassifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Classifies an account by its type, reconciliation type and code prefix; the first match wins.</summary>
public static class DssAccountClassifier
{
    private static readonly (DssCategory Category, string[] Prefixes)[] ExpensePrefixes =
    [
        (DssCategory.Cogs, ["3", "4", "60"]),
        (DssCategory.Depreciation, ["68", "69"]),
        (DssCategory.Interest, ["78", "79"]),
        (DssCategory.Tax, ["89", "98"]),
    ];

    private static readonly (DssCategory Category, string[] Prefixes)[] BalancePrefixes =
    [
        (DssCategory.Cash, ["10"]),
        (DssCategory.Receivable, ["110", "111"]),
        (DssCategory.Payable, ["200", "201"]),
        (DssCategory.Inventory, ["12", "13"]),
    ];

    /// <summary>Classifies an account.</summary>
    /// <param name="code">The account code.</param>
    /// <param name="type">The account type.</param>
    /// <param name="reconciliationType">The reconciliation type.</param>
    /// <returns>The category.</returns>
    public static DssCategory Classify(string code, string type, string? reconciliationType)
    {
        ArgumentNullException.ThrowIfNull(code);
        return type switch
        {
            LedgerAccountTypes.Revenue => DssCategory.Revenue,
            _ => ByReconciliation(reconciliationType) ?? ByType(code, type, reconciliationType),
        };
    }

    /// <summary>Tells whether a category belongs to the income statement.</summary>
    /// <param name="category">The category.</param>
    /// <returns><see langword="true"/> for income statement categories.</returns>
    public static bool IsProfitAndLoss(DssCategory category) => category is >= DssCategory.Revenue and <= DssCategory.Tax;

    private static DssCategory ByType(string code, string type, string? reconciliationType) => type switch
    {
        LedgerAccountTypes.Cogs => DssCategory.Cogs,
        LedgerAccountTypes.Expense => Match(code, ExpensePrefixes) ?? DssCategory.Opex,
        _ when string.Equals(reconciliationType, ReconciliationTypes.Inventory, StringComparison.Ordinal) => DssCategory.Inventory,
        LedgerAccountTypes.Memo or LedgerAccountTypes.Statistical => DssCategory.Balance,
        _ => Match(code, BalancePrefixes) ?? DssCategory.Balance,
    };

    private static DssCategory? ByReconciliation(string? reconciliationType) => reconciliationType switch
    {
        ReconciliationTypes.SubledgerAr => DssCategory.Receivable,
        ReconciliationTypes.SubledgerAp => DssCategory.Payable,
        _ => null,
    };

    private static DssCategory? Match(string code, (DssCategory Category, string[] Prefixes)[] table) =>
        table
            .Where(row => row.Prefixes.Any(prefix => code.StartsWith(prefix, StringComparison.Ordinal)))
            .Select(row => (DssCategory?)row.Category)
            .FirstOrDefault();
}
