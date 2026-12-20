// <copyright file="AssistantAnswerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Assistant.Dtos;

/// <summary>
/// Answer returned by POST /api/v1/assistant/ask.
/// </summary>
public sealed record AssistantAnswerDto
{
    /// <summary>
    /// Gets the outcome ("answered", "unmatched", "forbidden", "failed").
    /// </summary>
    public string Outcome { get; init; } = string.Empty;

    /// <summary>
    /// Gets the matched catalogue query key, or <see langword="null"/> when unmatched.
    /// </summary>
    public string? Query { get; init; }

    /// <summary>
    /// Gets the description of the matched catalogue query, or <see langword="null"/> when unmatched.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets the validated integer parameters used to run the query.
    /// </summary>
    public IReadOnlyDictionary<string, int> Parameters { get; init; } = new Dictionary<string, int>(StringComparer.Ordinal);

    /// <summary>
    /// Gets the result rows returned by the query.
    /// </summary>
    public IReadOnlyList<IReadOnlyDictionary<string, object?>> Rows { get; init; } = [];

    /// <summary>
    /// Gets the conversation thread identifier.
    /// </summary>
    public Guid ThreadId { get; init; }

    /// <summary>
    /// Gets the question log identifier (used to submit feedback).
    /// </summary>
    public Guid LogId { get; init; }
}
