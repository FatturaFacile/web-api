// <copyright file="PurchaseOrderExchangeSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Purchases;

/// <summary>
/// The sources of the exchange rate of a purchase order (Laravel "in:manual,ecb,snb,bank").
/// </summary>
public static class PurchaseOrderExchangeSources
{
    /// <summary>
    /// The rate was typed in.
    /// </summary>
    public const string Manual = "manual";

    /// <summary>
    /// The rate comes from the European Central Bank.
    /// </summary>
    public const string Ecb = "ecb";

    /// <summary>
    /// The rate comes from the Swiss National Bank.
    /// </summary>
    public const string Snb = "snb";

    /// <summary>
    /// The rate comes from the bank of the company.
    /// </summary>
    public const string Bank = "bank";

    /// <summary>
    /// Gets every known source.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Manual, Ecb, Snb, Bank];

    /// <summary>
    /// Determines whether a value is a known source.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when the value is a known source.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
