// <copyright file="BreachSeverities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// The severity levels of a data breach.
/// </summary>
public static class BreachSeverities
{
    /// <summary>
    /// A low severity.
    /// </summary>
    public const string Low = "low";

    /// <summary>
    /// A medium severity.
    /// </summary>
    public const string Medium = "medium";

    /// <summary>
    /// A high severity.
    /// </summary>
    public const string High = "high";

    /// <summary>
    /// A critical severity.
    /// </summary>
    public const string Critical = "critical";

    /// <summary>
    /// Gets every value.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Low, Medium, High, Critical];

    /// <summary>
    /// Determines whether a value is one of the known values.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when the value is known.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
