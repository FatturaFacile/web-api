// <copyright file="ChildcareDateRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Childcare;

/// <summary>Reads calendar dates of query strings.</summary>
public static class ChildcareDateRules
{
    /// <summary>Reads a date written as yyyy-MM-dd.</summary>
    /// <param name="value">The text.</param>
    /// <param name="date">The date read.</param>
    /// <returns>Whether the text is a date.</returns>
    public static bool TryParse(string? value, out DateOnly date) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
}
