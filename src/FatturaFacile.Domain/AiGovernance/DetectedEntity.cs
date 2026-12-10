// <copyright file="DetectedEntity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiGovernance;

/// <summary>
/// A piece of personal data found in a text: kind, original value and span (Laravel "DetectedEntity").
/// </summary>
/// <param name="Type">The kind, one of <see cref="PiiEntityTypes"/>.</param>
/// <param name="Value">The original value.</param>
/// <param name="Start">The index of the first character.</param>
/// <param name="End">The index after the last character.</param>
public sealed record DetectedEntity(string Type, string Value, int Start, int End)
{
    /// <summary>Gets the length of the span.</summary>
    public int Length => End - Start;

    /// <summary>Determines whether the span overlaps the span of another entity.</summary>
    /// <param name="other">The other entity.</param>
    /// <returns>True when the spans share at least one character.</returns>
    public bool Overlaps(DetectedEntity other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return Start < other.End && other.Start < End;
    }
}
