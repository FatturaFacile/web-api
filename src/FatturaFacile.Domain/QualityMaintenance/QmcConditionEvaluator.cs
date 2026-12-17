// <copyright file="QmcConditionEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.QualityMaintenance;

/// <summary>Evaluates condition monitoring readings against warning and critical thresholds.</summary>
public static class QmcConditionEvaluator
{
    /// <summary>A value within the limits.</summary>
    public const string Normal = "normal";

    /// <summary>A value at or past the warning threshold.</summary>
    public const string Warning = "warning";

    /// <summary>A value at or past the critical threshold.</summary>
    public const string Critical = "critical";

    /// <summary>Alarms when the value rises.</summary>
    public const string Above = "above";

    /// <summary>Alarms when the value falls.</summary>
    public const string Below = "below";

    /// <summary>Gets the directions.</summary>
    public static IReadOnlyList<string> Directions { get; } = [Above, Below];

    /// <summary>Evaluates a value.</summary>
    /// <param name="value">The measured value.</param>
    /// <param name="direction">The direction of the rule.</param>
    /// <param name="warning">The warning threshold.</param>
    /// <param name="critical">The critical threshold.</param>
    /// <returns>The status of the reading.</returns>
    public static string Evaluate(decimal value, string direction, decimal warning, decimal critical)
    {
        var below = string.Equals(direction, Below, StringComparison.Ordinal);
        return (Reaches(value, critical, below), Reaches(value, warning, below)) switch
        {
            (true, _) => Critical,
            (_, true) => Warning,
            _ => Normal,
        };
    }

    /// <summary>Tells whether the warning threshold is reached before the critical one.</summary>
    /// <param name="direction">The direction of the rule.</param>
    /// <param name="warning">The warning threshold.</param>
    /// <param name="critical">The critical threshold.</param>
    /// <returns>Whether the thresholds are coherent.</returns>
    public static bool AreCoherent(string direction, decimal warning, decimal critical) =>
        string.Equals(direction, Below, StringComparison.Ordinal) ? warning >= critical : warning <= critical;

    private static bool Reaches(decimal value, decimal threshold, bool below) => below ? value <= threshold : value >= threshold;
}
