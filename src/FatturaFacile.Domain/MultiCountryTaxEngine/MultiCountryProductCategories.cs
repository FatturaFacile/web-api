// <copyright file="MultiCountryProductCategories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.MultiCountryTaxEngine;

/// <summary>The product categories of the rule matrix.</summary>
public static class MultiCountryProductCategories
{
    /// <summary>Goods.</summary>
    public const string Goods = "GOODS";

    /// <summary>Digital services.</summary>
    public const string DigitalServices = "DIGITAL_SERVICES";

    /// <summary>Physical services.</summary>
    public const string PhysicalServices = "PHYSICAL_SERVICES";

    /// <summary>A triangular transaction.</summary>
    public const string Triangulation = "TRIANGULATION";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Goods, DigitalServices, PhysicalServices, Triangulation];
}
