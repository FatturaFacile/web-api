// <copyright file="SemanticRows.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>Builds the rows of the sources.</summary>
internal static class SemanticRows
{
    /// <summary>The period predicate bounds of a window, open when there is none.</summary>
    /// <param name="window">The window.</param>
    /// <returns>The first and last day.</returns>
    public static (DateOnly From, DateOnly To) Bounds(PeriodWindow? window) =>
        window is null ? (DateOnly.MinValue, DateOnly.MaxValue) : (window.From, window.To);

    /// <summary>Builds one row.</summary>
    /// <param name="values">The dimension and measure values.</param>
    /// <returns>The row.</returns>
    public static IReadOnlyDictionary<string, object?> Row(params (string Key, object? Value)[] values) =>
        values.ToDictionary(v => v.Key, v => v.Value, StringComparer.Ordinal);
}
