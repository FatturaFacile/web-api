// <copyright file="LoggingCollaborationMentionNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Collaboration;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Infrastructure.Collaboration;

/// <summary>
/// The mention notifier used until a delivery channel exists: it records that a notice was due, and never the text.
/// </summary>
/// <param name="logger">The logger.</param>
public sealed partial class LoggingCollaborationMentionNotifier(ILogger<LoggingCollaborationMentionNotifier> logger) : ICollaborationMentionNotifier
{
    /// <inheritdoc/>
    public Task NotifyAsync(CollaborationMentionNotice notice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notice);
        Mentioned(logger, notice.CommentId, notice.RecipientIds.Count);
        return Task.CompletedTask;
    }

    [LoggerMessage(EventId = 2300, Level = LogLevel.Information, Message = "Comment {CommentId} mentions {Count} members; no notification channel is configured")]
    private static partial void Mentioned(ILogger logger, Guid commentId, int count);
}
