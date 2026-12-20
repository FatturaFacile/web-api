// <copyright file="ItalianPayrollAmounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Rounds and writes the money of the Italian payroll.</summary>
public static class ItalianPayrollAmounts
{
    private const int Decimals = 2;

    /// <summary>Rounds an amount to cents.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The rounded amount.</returns>
    public static decimal Round(decimal value) => decimal.Round(value, Decimals, MidpointRounding.AwayFromZero);

    /// <summary>Writes an amount with two decimals.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The text, like "2500.00".</returns>
    public static string Text(decimal value) => Round(value).ToString("F2", CultureInfo.InvariantCulture);

    /// <summary>Tells whether an amount has at most two decimals.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>True when the amount has no more than cents.</returns>
    public static bool IsCents(decimal value) => decimal.Round(value, Decimals, MidpointRounding.AwayFromZero) == value;
}
