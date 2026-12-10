// <copyright file="RedactionResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiGovernance;

/// <summary>
/// The pseudonymised text, the token mapping (the content of the vault: never persisted) and what was found, by kind (Laravel
/// "RedactionResult").
/// </summary>
/// <param name="Original">The text as it was.</param>
/// <param name="RedactedText">The text with placeholders.</param>
/// <param name="Mapping">The placeholder ("[IBAN_1]") and its original value, in order of appearance.</param>
/// <param name="Counts">The occurrences by kind.</param>
/// <param name="Entities">What was found, by position.</param>
public sealed record RedactionResult(
    string Original,
    string RedactedText,
    IReadOnlyDictionary<string, string> Mapping,
    IReadOnlyDictionary<string, int> Counts,
    IReadOnlyList<DetectedEntity> Entities)
{
    /// <summary>Gets the number of pieces of personal data found.</summary>
    public int EntityCount => Counts.Values.Sum();

    /// <summary>Gets a value indicating whether anything was found.</summary>
    public bool HasEntities => Entities.Count > 0;
}
