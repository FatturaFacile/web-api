// <copyright file="NumberText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Observability;

/// <summary>Whole numbers received as query text.</summary>
public static class NumberText
{
    /// <summary>Tells whether a missing text or a number in the range was received.</summary>
    /// <param name="value">The text.</param>
    /// <param name="min">The smallest value.</param>
    /// <param name="max">The largest value.</param>
    /// <returns><see langword="true"/> when acceptable.</returns>
    public static bool Within(string? value, int min, int max) =>
        value is null || (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) && number >= min && number <= max);

    /// <summary>The number, or a default.</summary>
    /// <param name="value">The text.</param>
    /// <param name="fallback">The default.</param>
    /// <returns>The number.</returns>
    public static int Or(string? value, int fallback) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) ? number : fallback;
}
