// <copyright file="PaymentAccounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DownPayments;

/// <summary>
/// The accounts where the money of a deposit moves.
/// </summary>
public static class PaymentAccounts
{
    /// <summary>The bank account.</summary>
    public const string Bank = "bank";

    /// <summary>The cash account.</summary>
    public const string Cash = "cash";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Bank, Cash];
}
