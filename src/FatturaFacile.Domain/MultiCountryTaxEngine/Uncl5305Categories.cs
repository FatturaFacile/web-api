// <copyright file="Uncl5305Categories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.MultiCountryTaxEngine;

/// <summary>The UNCL5305 tax categories.</summary>
public static class Uncl5305Categories
{
    /// <summary>Standard rate.</summary>
    public const string Standard = "S";

    /// <summary>Zero rated.</summary>
    public const string ZeroRated = "Z";

    /// <summary>Exempt.</summary>
    public const string Exempt = "E";

    /// <summary>Reverse charge.</summary>
    public const string ReverseCharge = "AE";

    /// <summary>Intra-Community supply.</summary>
    public const string IntraCommunity = "K";

    /// <summary>Export.</summary>
    public const string Export = "G";

    /// <summary>Out of scope.</summary>
    public const string OutOfScope = "O";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Standard, ZeroRated, Exempt, ReverseCharge, IntraCommunity, Export, OutOfScope];
}
