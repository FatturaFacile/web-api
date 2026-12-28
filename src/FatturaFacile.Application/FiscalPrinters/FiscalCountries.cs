// <copyright file="FiscalCountries.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>The countries with fiscal rules.</summary>
public static class FiscalCountries
{
    /// <summary>Gets the country codes.</summary>
    public static IReadOnlyList<string> All { get; } = ["IT", "CH"];
}
