// <copyright file="ExpenseMoney.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The rounding and formatting rules of the amounts of expense management.</summary>
public static class ExpenseMoney
{
    /// <summary>Rounds an amount half away from zero.</summary>
    /// <param name="value">The amount.</param>
    /// <param name="scale">The number of decimals.</param>
    /// <returns>The rounded amount.</returns>
    public static decimal Round(decimal value, int scale = 2) => Math.Round(value, scale, MidpointRounding.AwayFromZero);

    /// <summary>Writes an amount with a fixed number of decimals, as the violation parameters carry it.</summary>
    /// <param name="value">The amount.</param>
    /// <param name="scale">The number of decimals.</param>
    /// <returns>The text.</returns>
    public static string Text(decimal value, int scale = 2) =>
        Round(value, scale).ToString("F" + scale.ToString(System.Globalization.CultureInfo.InvariantCulture), System.Globalization.CultureInfo.InvariantCulture);
}
