// <copyright file="TaxRateResolutions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.TaxEngine;

/// <summary>How the VAT rate of a rule is found.</summary>
public static class TaxRateResolutions
{
    /// <summary>The "fixed" value.</summary>
    public const string Fixed = "fixed";

    /// <summary>The "seller_country" value.</summary>
    public const string SellerCountry = "seller_country";

    /// <summary>The "ship_to_country" value.</summary>
    public const string ShipToCountry = "ship_to_country";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Fixed, SellerCountry, ShipToCountry];
}
