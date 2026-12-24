// <copyright file="MultiCountryBuyerGroups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.MultiCountryTaxEngine;

/// <summary>The buyer country groups.</summary>
public static class MultiCountryBuyerGroups
{
    /// <summary>Same country as the seller.</summary>
    public const string Domestic = "DOMESTIC";

    /// <summary>An EU Member State.</summary>
    public const string Eu = "EU";

    /// <summary>Outside the EU.</summary>
    public const string ExtraEu = "EXTRA_EU";

    /// <summary>Switzerland.</summary>
    public const string Switzerland = "CH";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Domestic, Eu, ExtraEu, Switzerland];
}
