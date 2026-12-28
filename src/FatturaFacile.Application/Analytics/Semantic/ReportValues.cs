// <copyright file="ReportValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>Writes the values of a report as they are returned.</summary>
public static class ReportValues
{
    /// <summary>The value of a grouping.</summary>
    /// <param name="value">The raw value.</param>
    /// <returns>A text, a yes or no, or <see langword="null"/>.</returns>
    public static object? Dimension(object? value) => value switch
    {
        null => null,
        bool flag => flag,
        DateOnly day => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        decimal number => number.ToString("0.00##", CultureInfo.InvariantCulture),
        _ => value,
    };

    /// <summary>The value of a measure: a whole number for counts, a decimal text otherwise.</summary>
    /// <param name="value">The raw value.</param>
    /// <param name="unit">The unit.</param>
    /// <returns>The value.</returns>
    public static object? Measure(decimal? value, string unit)
    {
        if (value is not { } number)
        {
            return null;
        }

        var scale = MeasureUnits.Scale(unit);
        return scale == 0 ? (long)number : KpiAmounts.Text(number, scale);
    }
}
