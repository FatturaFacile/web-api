// <copyright file="CollaborationText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Builds the titles of the search results.</summary>
public static class CollaborationText
{
    /// <summary>Joins the parts that have a value.</summary>
    /// <param name="separator">The separator.</param>
    /// <param name="parts">The parts.</param>
    /// <returns>The text, or null when every part is empty.</returns>
    public static string? Join(string separator, params string?[] parts)
    {
        ArgumentNullException.ThrowIfNull(parts);
        var text = string.Join(separator, parts.Select(p => p?.Trim()).Where(p => !string.IsNullOrEmpty(p)));
        return text.Length == 0 ? null : text;
    }

    /// <summary>Formats a date as yyyy-MM-dd.</summary>
    /// <param name="value">The date.</param>
    /// <returns>The text.</returns>
    public static string Day(DateOnly value) => value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>Formats an amount with two decimals.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The text.</returns>
    public static string Amount(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    /// <summary>Trims a text, turning a blank one into null.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The trimmed text, or null.</returns>
    public static string? NullIfBlank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
