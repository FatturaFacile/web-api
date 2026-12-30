// <copyright file="MultiCountryBuyerTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.MultiCountryTaxEngine;

/// <summary>The buyer types of the rule matrix.</summary>
public static class MultiCountryBuyerTypes
{
    /// <summary>A business.</summary>
    public const string Business = "B2B";

    /// <summary>A consumer.</summary>
    public const string Consumer = "B2C";

    /// <summary>A public administration.</summary>
    public const string PublicAdministration = "PA";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Business, Consumer, PublicAdministration];
}
