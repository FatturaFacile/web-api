// <copyright file="IntercompanyNumbers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Number formats of the module: amounts have four decimals, rates eight.
/// </summary>
public static class IntercompanyNumbers
{
    /// <summary>Writes an amount.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The text with four decimals.</returns>
    public static string Amount(decimal value) => value.ToString("0.0000", CultureInfo.InvariantCulture);

    /// <summary>Writes a rate.</summary>
    /// <param name="value">The rate.</param>
    /// <returns>The text with eight decimals.</returns>
    public static string Rate(decimal value) => value.ToString("0.00000000", CultureInfo.InvariantCulture);
}
