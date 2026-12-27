// <copyright file="AlertOperators.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Observability;

/// <summary>The comparisons of an alert rule.</summary>
public static class AlertOperators
{
    /// <summary>The longest operator.</summary>
    public const int MaxLength = 4;

    /// <summary>Gets every operator.</summary>
    public static IReadOnlyList<string> All { get; } = [">", ">=", "<", "<=", "="];

    /// <summary>Compares an observed value with a threshold.</summary>
    /// <param name="value">The observed value.</param>
    /// <param name="comparison">The operator.</param>
    /// <param name="threshold">The threshold.</param>
    /// <returns><see langword="true"/> when the rule is breached.</returns>
    public static bool Breaches(double value, string comparison, double threshold) => comparison switch
    {
        ">" => value > threshold,
        ">=" => value >= threshold,
        "<" => value < threshold,
        "<=" => value <= threshold,
        "=" => Math.Abs(value - threshold) < 0.0001,
        _ => false,
    };
}
