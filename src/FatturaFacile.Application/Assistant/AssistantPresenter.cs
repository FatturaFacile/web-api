// <copyright file="AssistantPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Frozen;
using System.Text.Json;
using FatturaFacile.Application.Assistant.Dtos;
using FatturaFacile.Domain.Assistant;

namespace FatturaFacile.Application.Assistant;

/// <summary>
/// Maps assistant entities to response DTOs.
/// </summary>
public static class AssistantPresenter
{
    /// <summary>
    /// Converts an <see cref="AssistantQuestionLog"/> to <see cref="AssistantLogDto"/>.
    /// </summary>
    /// <param name="log">The question log entity.</param>
    /// <returns>The DTO.</returns>
    public static AssistantLogDto PresentLog(AssistantQuestionLog log)
    {
        ArgumentNullException.ThrowIfNull(log);
        return new AssistantLogDto
        {
            Id = log.Id,
            UserId = log.UserId,
            Role = log.Role,
            Question = log.Question,
            Resolver = log.Resolver,
            QueryKey = log.QueryKey,
            Parameters = ParseParameters(log.ParametersJson),
            Outcome = log.Outcome,
            RowCount = log.RowCount,
            ThreadId = log.ThreadId,
            Feedback = log.Feedback,
            FeedbackComment = log.FeedbackComment,
            CreatedAt = log.CreatedAt,
        };
    }

    /// <summary>
    /// Converts an <see cref="AssistantThread"/> to <see cref="AssistantThreadDto"/>.
    /// </summary>
    /// <param name="thread">The thread entity.</param>
    /// <param name="messages">The loaded messages, or <see langword="null"/> when not loaded.</param>
    /// <returns>The DTO.</returns>
    public static AssistantThreadDto PresentThread(AssistantThread thread, IReadOnlyList<AssistantQuestionLog>? messages = null)
    {
        ArgumentNullException.ThrowIfNull(thread);
        return new AssistantThreadDto
        {
            Id = thread.Id,
            Title = thread.Title,
            LastMessageAt = thread.LastMessageAt,
            CreatedAt = thread.CreatedAt,
            Messages = messages is null ? null : [.. messages.Select(PresentLog)],
        };
    }

    private static IReadOnlyDictionary<string, int> ParseParameters(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return FrozenDictionary<string, int>.Empty;
        }

        try
        {
            var parsed = JsonSerializer.Deserialize<Dictionary<string, int>>(json);
            return parsed is null
                ? FrozenDictionary<string, int>.Empty
                : new Dictionary<string, int>(parsed, StringComparer.Ordinal);
        }
        catch (JsonException)
        {
            return FrozenDictionary<string, int>.Empty;
        }
    }
}
