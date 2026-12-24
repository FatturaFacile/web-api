// <copyright file="TaxSupplyDefaults.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>The defaults of the optional invoice facts of a supply.</summary>
public static class TaxSupplyDefaults
{
    /// <summary>Gets the currency of a supply.</summary>
    /// <param name="supply">The supply.</param>
    /// <returns>The upper-case currency; euro when not given.</returns>
    public static string Currency(TaxSupplyCommand supply)
    {
        ArgumentNullException.ThrowIfNull(supply);
        return string.IsNullOrEmpty(supply.CurrencyCode) ? "EUR" : supply.CurrencyCode.ToUpperInvariant();
    }

    /// <summary>Gets the invoice number of a supply.</summary>
    /// <param name="supply">The supply.</param>
    /// <param name="now">The current UTC time.</param>
    /// <returns>The given number, or one built from the time.</returns>
    public static string InvoiceNumber(TaxSupplyCommand supply, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(supply);
        return string.IsNullOrEmpty(supply.InvoiceNumber)
            ? "INV-" + new DateTimeOffset(DateTime.SpecifyKind(now, DateTimeKind.Utc)).ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture)
            : supply.InvoiceNumber;
    }
}
