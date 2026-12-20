// <copyright file="AssistantOutcomes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Assistant;

/// <summary>
/// Allowed values of an assistant answer outcome.
/// </summary>
public static class AssistantOutcomes
{
    /// <summary>
    /// A catalogue query matched and ran successfully.
    /// </summary>
    public const string Answered = "answered";

    /// <summary>
    /// No catalogue query matched the question.
    /// </summary>
    public const string Unmatched = "unmatched";

    /// <summary>
    /// The caller does not have read permission on the matched query's module.
    /// </summary>
    public const string Forbidden = "forbidden";

    /// <summary>
    /// The matched query failed during execution.
    /// </summary>
    public const string Failed = "failed";

    /// <summary>
    /// Gets all valid outcome values.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Answered, Unmatched, Forbidden, Failed];

    /// <summary>
    /// Determines whether an outcome value is valid.
    /// </summary>
    /// <param name="outcome">The outcome value.</param>
    /// <returns><see langword="true"/> when valid; otherwise <see langword="false"/>.</returns>
    public static bool IsValid(string? outcome) =>
        outcome is not null && All.Contains(outcome, StringComparer.Ordinal);
}
