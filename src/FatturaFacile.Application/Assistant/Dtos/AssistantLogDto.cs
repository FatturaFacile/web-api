// <copyright file="AssistantLogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Assistant.Dtos;

/// <summary>
/// A logged assistant question and optional user feedback.
/// </summary>
public sealed record AssistantLogDto
{
    /// <summary>
    /// Gets the log identifier.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Gets the caller user identifier.
    /// </summary>
    public Guid UserId { get; init; }

    /// <summary>
    /// Gets the caller role in the tenant at the time of the question.
    /// </summary>
    public string? Role { get; init; }

    /// <summary>
    /// Gets the natural-language question asked.
    /// </summary>
    public string Question { get; init; } = string.Empty;

    /// <summary>
    /// Gets the resolver name ("keywords" or "model:...").
    /// </summary>
    public string Resolver { get; init; } = string.Empty;

    /// <summary>
    /// Gets the matched query key, if any.
    /// </summary>
    public string? QueryKey { get; init; }

    /// <summary>
    /// Gets the validated integer parameters.
    /// </summary>
    public IReadOnlyDictionary<string, int> Parameters { get; init; } = new Dictionary<string, int>(StringComparer.Ordinal);

    /// <summary>
    /// Gets the outcome.
    /// </summary>
    public string Outcome { get; init; } = string.Empty;

    /// <summary>
    /// Gets the number of rows returned.
    /// </summary>
    public int RowCount { get; init; }

    /// <summary>
    /// Gets the thread identifier, if any.
    /// </summary>
    public Guid? ThreadId { get; init; }

    /// <summary>
    /// Gets the feedback rating, if any.
    /// </summary>
    public string? Feedback { get; init; }

    /// <summary>
    /// Gets the feedback comment, if any.
    /// </summary>
    public string? FeedbackComment { get; init; }

    /// <summary>
    /// Gets the creation timestamp.
    /// </summary>
    public DateTime? CreatedAt { get; init; }
}
