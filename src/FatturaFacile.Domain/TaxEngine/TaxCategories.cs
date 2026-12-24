// <copyright file="TaxCategories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.TaxEngine;

/// <summary>Tax categories of a VAT / MWST code.</summary>
public static class TaxCategories
{
    /// <summary>The "standard" value.</summary>
    public const string Standard = "standard";

    /// <summary>The "reduced" value.</summary>
    public const string Reduced = "reduced";

    /// <summary>The "super_reduced" value.</summary>
    public const string SuperReduced = "super_reduced";

    /// <summary>The "hotel_special" value.</summary>
    public const string HotelSpecial = "hotel_special";

    /// <summary>The "exempt" value.</summary>
    public const string Exempt = "exempt";

    /// <summary>The "reverse_charge" value.</summary>
    public const string ReverseCharge = "reverse_charge";

    /// <summary>The "out_of_scope" value.</summary>
    public const string OutOfScope = "out_of_scope";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Standard, Reduced, SuperReduced, HotelSpecial, Exempt, ReverseCharge, OutOfScope];
}
