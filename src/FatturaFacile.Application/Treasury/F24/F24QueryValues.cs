// <copyright file="F24QueryValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Reads the numbers of a query string.</summary>
public static class F24QueryValues
{
    /// <summary>Reads an integer in a range.</summary>
    /// <param name="text">The text.</param>
    /// <param name="min">The smallest value.</param>
    /// <param name="max">The largest value.</param>
    /// <param name="value">The number.</param>
    /// <returns><see langword="true"/> when the text is a number in the range.</returns>
    public static bool TryInt(string? text, int min, int max, out int value) =>
        int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out value) && value >= min && value <= max;
}
