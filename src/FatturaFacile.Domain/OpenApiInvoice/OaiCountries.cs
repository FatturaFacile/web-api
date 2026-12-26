// <copyright file="OaiCountries.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OpenApiInvoice;

/// <summary>The invoicing domains of the API. "WW" only transmits invoices: it has no company configuration.</summary>
public static class OaiCountries
{
    /// <summary>Italy.</summary>
    public const string Italy = "IT";

    /// <summary>France.</summary>
    public const string France = "FR";

    /// <summary>Germany.</summary>
    public const string Germany = "DE";

    /// <summary>Belgium.</summary>
    public const string Belgium = "BE";

    /// <summary>Worldwide.</summary>
    public const string Worldwide = "WW";

    /// <summary>Gets all countries.</summary>
    public static IReadOnlyList<string> All { get; } = [Italy, France, Germany, Belgium, Worldwide];

    /// <summary>Gets the countries with company configurations.</summary>
    public static IReadOnlyList<string> Configurable { get; } = [Italy, France, Germany, Belgium];

    /// <summary>Gets the callback events a configuration of a country can bind.</summary>
    /// <param name="country">The country.</param>
    /// <returns>The events, empty for a country without configurations.</returns>
    public static IReadOnlyList<string> CallbackEvents(string? country) => country switch
    {
        Italy => ["receipt", "receipt-credentials", "receipt-retry", "receipt-error", "customer-invoice", "supplier-invoice"],
        France => ["customer-invoice", "supplier-invoice", "formal-agreement"],
        Germany or Belgium => ["customer-invoice", "supplier-invoice"],
        _ => [],
    };
}
