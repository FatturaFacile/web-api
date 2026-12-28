// <copyright file="CommunicationCollaborationMentionNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Platform.Notifications;
using FatturaFacile.Application.Settings.TenantUsers;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.Collaboration;

/// <summary>
/// Tells each mentioned member through the notification centre, which applies their channels and preferences. A failure is
/// logged and never reaches the writer of the comment.
/// </summary>
/// <param name="dispatcher">The notification dispatcher.</param>
/// <param name="directory">The member accounts.</param>
/// <param name="translator">The translator.</param>
/// <param name="logger">The logger.</param>
public sealed partial class CommunicationCollaborationMentionNotifier(
    NotificationDispatcher dispatcher,
    IMemberDirectory directory,
    ITranslator translator,
    ILogger<CommunicationCollaborationMentionNotifier> logger) : ICollaborationMentionNotifier
{
    private const string TemplateCode = "collaboration_mention";

    private const int MaxExcerptLength = 300;

    /// <inheritdoc/>
    public Task NotifyAsync(CollaborationMentionNotice notice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notice);
        return NotifyCoreAsync(notice, cancellationToken);
    }

    private static string SingleLine(string value) => string.Join(' ', value.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)).Trim();

    private static string Excerpt(string body) => body.Length > MaxExcerptLength ? body[..MaxExcerptLength] + "..." : body;

    [LoggerMessage(EventId = 2300, Level = LogLevel.Warning, Message = "The mention of comment {CommentId} could not be notified")]
    private static partial void NotNotified(ILogger logger, Exception exception, Guid commentId);

    private async Task<string> TextAsync(string key, string fallback, IReadOnlyDictionary<string, object?> parameters, CancellationToken cancellationToken) =>
        await translator.TranslateAsync(key, locale: null, parameters, cancellationToken).ConfigureAwait(false) ?? fallback;

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "The comment is already saved: no notification failure may fail the request.")]
    private async Task NotifyCoreAsync(CollaborationMentionNotice notice, CancellationToken cancellationToken)
    {
        try
        {
            var accounts = await directory.ListAsync([.. notice.RecipientIds, notice.AuthorId], cancellationToken).ConfigureAwait(false);
            var author = SingleLine(accounts.FirstOrDefault(a => a.Id == notice.AuthorId)?.Name ?? string.Empty);
            var record = SingleLine(notice.RecordTitle);
            var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["author"] = author, ["record"] = record };
            var subject = await TextAsync("collaboration.mention.subject", $"{author} mentioned you on {record}", parameters, cancellationToken).ConfigureAwait(false);
            var line = await TextAsync("collaboration.mention.body", $"{author} mentioned you in a comment on {record}.", parameters, cancellationToken).ConfigureAwait(false);
            var body = line + "\n\n" + Excerpt(notice.Body);
            foreach (var recipientId in notice.RecipientIds)
            {
                var dispatch = new NotificationDispatch(recipientId, TemplateCode, "general", subject, line, notice.Path) { Detail = body };
                await dispatcher.DispatchAsync(dispatch, cancellationToken).ConfigureAwait(false);
            }
        }
        catch (Exception exception)
        {
            NotNotified(logger, exception, notice.CommentId);
        }
    }
}
