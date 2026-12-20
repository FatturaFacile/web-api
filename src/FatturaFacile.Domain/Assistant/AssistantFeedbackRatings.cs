// <copyright file="AssistantFeedbackRatings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Assistant;

/// <summary>
/// Allowed feedback rating values for an assistant answer.
/// </summary>
public static class AssistantFeedbackRatings
{
    /// <summary>
    /// The answer was helpful.
    /// </summary>
    public const string Helpful = "helpful";

    /// <summary>
    /// The answer was not helpful.
    /// </summary>
    public const string NotHelpful = "not_helpful";

    /// <summary>
    /// Gets all valid rating values.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Helpful, NotHelpful];

    /// <summary>
    /// Determines whether a rating value is valid.
    /// </summary>
    /// <param name="rating">The rating value.</param>
    /// <returns><see langword="true"/> when valid; otherwise <see langword="false"/>.</returns>
    public static bool IsValid(string? rating) =>
        rating is not null && All.Contains(rating, StringComparer.Ordinal);
}
