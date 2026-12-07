// <copyright file="BudgetStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The statuses of a ledger budget (Laravel "LedgerBudget" status column).
/// </summary>
public static class BudgetStatuses
{
    /// <summary>
    /// The budget can still be edited.
    /// </summary>
    public const string Draft = "draft";

    /// <summary>
    /// The budget is approved and locked: a change goes through a new version.
    /// </summary>
    public const string Approved = "approved";

    /// <summary>
    /// The maximum length of the status column.
    /// </summary>
    public const int MaxLength = 30;

    /// <summary>
    /// Gets the statuses a budget can have.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Approved];

    /// <summary>
    /// Tells whether a value is a budget status.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for "draft" and "approved".</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
