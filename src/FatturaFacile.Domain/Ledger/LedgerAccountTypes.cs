// <copyright file="LedgerAccountTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The types of a general ledger account (Laravel "in:asset,liability,equity,revenue,expense,cogs,wip,memo,statistical").
/// </summary>
public static class LedgerAccountTypes
{
    /// <summary>
    /// The type of an asset account.
    /// </summary>
    public const string Asset = "asset";

    /// <summary>
    /// The type of a liability account.
    /// </summary>
    public const string Liability = "liability";

    /// <summary>
    /// The type of an equity account.
    /// </summary>
    public const string Equity = "equity";

    /// <summary>
    /// The type of a revenue account.
    /// </summary>
    public const string Revenue = "revenue";

    /// <summary>
    /// The type of an expense account.
    /// </summary>
    public const string Expense = "expense";

    /// <summary>
    /// The type of a cost of goods sold account.
    /// </summary>
    public const string Cogs = "cogs";

    /// <summary>
    /// The type of a work in progress account.
    /// </summary>
    public const string Wip = "wip";

    /// <summary>
    /// The type of a memo account.
    /// </summary>
    public const string Memo = "memo";

    /// <summary>
    /// The type of a statistical account.
    /// </summary>
    public const string Statistical = "statistical";

    /// <summary>
    /// Gets every accepted account type.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Asset, Liability, Equity, Revenue, Expense, Cogs, Wip, Memo, Statistical];

    /// <summary>
    /// Determines whether a value is an account type.
    /// </summary>
    /// <param name="value">The candidate.</param>
    /// <returns><see langword="true"/> when the value is an account type.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
