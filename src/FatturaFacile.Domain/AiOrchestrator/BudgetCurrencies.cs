// <copyright file="BudgetCurrencies.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiOrchestrator;

/// <summary>
/// The currencies of the monthly AI budget (Laravel "BudgetCurrency").
/// </summary>
public static class BudgetCurrencies
{
    /// <summary>The length of a currency code.</summary>
    public const int Length = 3;

    /// <summary>Swiss franc, the default.</summary>
    public const string Chf = "CHF";

    /// <summary>Euro.</summary>
    public const string Eur = "EUR";

    /// <summary>US dollar.</summary>
    public const string Usd = "USD";

    /// <summary>Gets every currency, in the order of the Laravel enum.</summary>
    public static IReadOnlyList<string> All { get; } = [Chf, Eur, Usd];

    /// <summary>Determines whether a value is a budget currency.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for a currency.</returns>
    public static bool IsKnown(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
