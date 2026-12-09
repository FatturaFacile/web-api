// <copyright file="SuggestionPriorities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiCognitive;

/// <summary>
/// The priorities of a suggestion in the review queue.
/// </summary>
public static class SuggestionPriorities
{
    /// <summary>The longest priority code.</summary>
    public const int MaxLength = 12;

    /// <summary>Not urgent: the model was unsure.</summary>
    public const string Low = "low";

    /// <summary>The usual priority.</summary>
    public const string Normal = "normal";

    /// <summary>Urgent.</summary>
    public const string High = "high";

    /// <summary>Gets every priority.</summary>
    public static IReadOnlyList<string> All { get; } = [Low, Normal, High];

    /// <summary>Determines whether a value is a priority.</summary>
    /// <param name="priority">The value.</param>
    /// <returns>True for a priority.</returns>
    public static bool IsKnown(string? priority) => priority is not null && All.Contains(priority, StringComparer.Ordinal);
}
