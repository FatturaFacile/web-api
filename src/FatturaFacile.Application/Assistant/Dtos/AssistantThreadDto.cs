// <copyright file="AssistantThreadDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Assistant.Dtos;

/// <summary>
/// A conversation thread of the caller with the assistant.
/// </summary>
public sealed record AssistantThreadDto
{
    /// <summary>
    /// Gets the thread identifier.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Gets the conversation title.
    /// </summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>
    /// Gets the timestamp of the latest message.
    /// </summary>
    public DateTime? LastMessageAt { get; init; }

    /// <summary>
    /// Gets the creation timestamp.
    /// </summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>
    /// Gets the questions in the thread, oldest first (only populated when loaded on detail view).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<AssistantLogDto>? Messages { get; init; }
}
