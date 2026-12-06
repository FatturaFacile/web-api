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
    /// Gets every accepted reporting class.
    /// </summary>
    public static IReadOnlyList<string> All { get; } =
    [
        "cash",
        "receivable",
        "inventory",
        "other_current_asset",
        "non_current_asset",
        "current_liability",
        "non_current_liability",
        "equity",
        "non_cash_expense",
    ];

    /// <summary>
    /// Determines whether a value is a reporting class.
    /// </summary>
    /// <param name="value">The candidate.</param>
    /// <returns><see langword="true"/> when the value is a reporting class.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
