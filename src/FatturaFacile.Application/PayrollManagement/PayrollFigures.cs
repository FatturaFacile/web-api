// <copyright file="PayrollFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Formats the decimal figures of the payroll as the fixed point texts clients receive.</summary>
public static class PayrollFigures
{
    /// <summary>Formats a figure with a fixed number of decimals.</summary>
    /// <param name="value">The figure.</param>
    /// <param name="places">The number of decimals.</param>
    /// <returns>The text, for example "8.0000".</returns>
    public static string Fixed(decimal value, int places) =>
        decimal.Round(value, places, MidpointRounding.AwayFromZero).ToString("F" + places.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
}
