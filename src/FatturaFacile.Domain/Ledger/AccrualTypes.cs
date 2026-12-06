// <copyright file="AccrualTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The types of an accrual or deferral (Laravel "Accrual::Types").
/// </summary>
public static class AccrualTypes
{
    /// <summary>
    /// Rateo attivo: the share up to the cut-off of a revenue collected later.
    /// </summary>
    public const string AccruedRevenue = "accrued_revenue";

    /// <summary>
    /// Rateo passivo: the share up to the cut-off of a cost paid later.
    /// </summary>
    public const string AccruedExpense = "accrued_expense";

    /// <summary>
    /// Risconto attivo: the share after the cut-off of a cost already booked.
    /// </summary>
    public const string PrepaidExpense = "prepaid_expense";

    /// <summary>
    /// Risconto passivo: the share after the cut-off of a revenue already booked.
    /// </summary>
    public const string DeferredRevenue = "deferred_revenue";

    /// <summary>
    /// Gets every type.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [AccruedRevenue, AccruedExpense, PrepaidExpense, DeferredRevenue];

    /// <summary>
    /// Tells whether a value is an accrual type.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for one of the four types.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);

    /// <summary>
    /// Tells whether the type is a rateo, whose share is the part of the coverage up to the cut-off.
    /// </summary>
    /// <param name="value">The type.</param>
    /// <returns><see langword="true"/> for a rateo.</returns>
    public static bool IsAccrual(string? value) =>
        string.Equals(value, AccruedRevenue, StringComparison.Ordinal) || string.Equals(value, AccruedExpense, StringComparison.Ordinal);

    /// <summary>
    /// Tells whether the type is a risconto, whose share is the part of the coverage after the cut-off.
    /// </summary>
    /// <param name="value">The type.</param>
    /// <returns><see langword="true"/> for a risconto.</returns>
    public static bool IsDeferral(string? value) =>
        string.Equals(value, PrepaidExpense, StringComparison.Ordinal) || string.Equals(value, DeferredRevenue, StringComparison.Ordinal);

    /// <summary>
    /// Tells whether the income statement side of the entry is debited (accrued expense, deferred revenue).
    /// </summary>
    /// <param name="value">The type.</param>
    /// <returns><see langword="true"/> when the income statement account takes the debit.</returns>
    public static bool DebitsIncomeStatement(string? value) =>
        string.Equals(value, AccruedExpense, StringComparison.Ordinal) || string.Equals(value, DeferredRevenue, StringComparison.Ordinal);

    /// <summary>
    /// Gets the account types the income statement account must have: revenue for the revenue types, expense or cogs otherwise.
    /// </summary>
    /// <param name="value">The type.</param>
    /// <returns>The account types.</returns>
    public static IReadOnlyList<string> IncomeAccountTypes(string? value) =>
        value?.EndsWith("_revenue", StringComparison.Ordinal) == true
            ? [LedgerAccountTypes.Revenue]
            : [LedgerAccountTypes.Expense, LedgerAccountTypes.Cogs];

    /// <summary>
    /// Gets the account type the balance sheet account must have: an asset for rateo attivo and risconto attivo, a liability otherwise.
    /// </summary>
    /// <param name="value">The type.</param>
    /// <returns>The account types.</returns>
    public static IReadOnlyList<string> BalanceAccountTypes(string? value) =>
        string.Equals(value, AccruedRevenue, StringComparison.Ordinal) || string.Equals(value, PrepaidExpense, StringComparison.Ordinal)
            ? [LedgerAccountTypes.Asset]
            : [LedgerAccountTypes.Liability];
}
