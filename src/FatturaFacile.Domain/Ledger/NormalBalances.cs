// <copyright file="NormalBalances.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The normal balance of an account (Laravel "in:debit,credit").
/// </summary>
public static class NormalBalances
{
    /// <summary>
    /// The account grows with debits ("dare").
    /// </summary>
    public const string Debit = "debit";

    /// <summary>
    /// The account grows with credits ("avere").
    /// </summary>
    public const string Credit = "credit";

    /// <summary>
    /// Determines whether a value is a normal balance.
    /// </summary>
    /// <param name="value">The candidate.</param>
    /// <returns><see langword="true"/> for "debit" and "credit".</returns>
    public static bool IsValid(string? value) =>
        string.Equals(value, Debit, StringComparison.Ordinal) || string.Equals(value, Credit, StringComparison.Ordinal);
}
