// <copyright file="WelfareFiscalRegimes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales.BoundedContext;

/// <summary>
/// The accepted codes of the Laravel enum behind "WelfareFiscalRegimes".
/// </summary>
public static class WelfareFiscalRegimes
{
    /// <summary>
    /// The code "it_art51_tuir".
    /// </summary>
    public const string ItArt51Tuir = "it_art51_tuir";

    /// <summary>
    /// The code "ch_reka_rail_lunch".
    /// </summary>
    public const string ChRekaRailLunch = "ch_reka_rail_lunch";

    /// <summary>
    /// The code "b2b_cral_discount".
    /// </summary>
    public const string B2bCralDiscount = "b2b_cral_discount";

    /// <summary>
    /// Gets every accepted code.
    /// </summary>
    public static IReadOnlyList<string> Values { get; } = [ItArt51Tuir, ChRekaRailLunch, B2bCralDiscount];
}
