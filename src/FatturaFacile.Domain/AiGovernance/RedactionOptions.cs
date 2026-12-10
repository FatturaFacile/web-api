// <copyright file="RedactionOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiGovernance;

/// <summary>
/// What the detector looks for: the mode, the detectors the company switched off, its own patterns and its dictionary of names
/// (Laravel "RedactionOptions").
/// </summary>
public sealed record RedactionOptions
{
    /// <summary>Gets the redaction mode, one of <see cref="RedactionModes"/>.</summary>
    public string Mode { get; init; } = RedactionModes.Strict;

    /// <summary>Gets the kinds of personal data the policy of the company switched off.</summary>
    public IReadOnlyList<string> DisabledTypes { get; init; } = [];

    /// <summary>Gets the patterns of the company by kind, written like the PHP ones: delimiters and modifiers included ("/AB\d{6}/i").</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> CustomPatterns { get; init; } = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);

    /// <summary>Gets the known person names, in any order.</summary>
    public IReadOnlyList<string> Persons { get; init; } = [];

    /// <summary>Gets the known company names.</summary>
    public IReadOnlyList<string> Organizations { get; init; } = [];

    /// <summary>Determines whether a kind is detected with these options.</summary>
    /// <param name="type">The kind, one of <see cref="PiiEntityTypes"/>.</param>
    /// <returns>True when the kind is not switched off and the mode redacts it.</returns>
    public bool Detects(string type)
    {
        ArgumentNullException.ThrowIfNull(type);
        return !DisabledTypes.Contains(type, StringComparer.Ordinal)
            && (!string.Equals(Mode, RedactionModes.Balanced, StringComparison.Ordinal) || PiiEntityTypes.IsRedactedWhenBalanced(type));
    }
}
