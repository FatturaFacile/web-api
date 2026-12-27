// <copyright file="CommunicationCollaborationMentionNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Communication;
using FatturaFacile.Application.Platform.Notifications;
using FatturaFacile.Application.Settings.TenantUsers;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Platform;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.Collaboration;

/// <summary>
/// Puts the mention in the inbox of each member and e-mails them through the e-mail channel of the company, so every attempt is in the delivery log. A
/// failure is logged and never reaches the writer of the comment.
/// </summary>
/// <param name="dispatcher">The communication dispatcher.</param>
/// <param name="directory">The member accounts.</param>
/// <param name="translator">The translator.</param>
/// <param name="inbox">The in-app inbox.</param>
/// <param name="logger">The logger.</param>
public sealed partial class CommunicationCollaborationMentionNotifier(
    CommunicationDispatcher dispatcher,
    IMemberDirectory directory,
    ITranslator translator,
    UserNotificationInbox inbox,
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

    private static string Truncate(string value, int length) => value.Length > length ? value[..length] : value;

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
            var setting = await dispatcher.SettingAsync(CommunicationChannelCodes.Email, cancellationToken).ConfigureAwait(false);
            var accounts = await directory.ListAsync([.. notice.RecipientIds, notice.AuthorId], cancellationToken).ConfigureAwait(false);
            var author = SingleLine(accounts.FirstOrDefault(a => a.Id == notice.AuthorId)?.Name ?? string.Empty);
            var record = SingleLine(notice.RecordTitle);
            var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["author"] = author, ["record"] = record };
            var subject = await TextAsync("collaboration.mention.subject", $"{author} mentioned you on {record}", parameters, cancellationToken).ConfigureAwait(false);
            var line = await TextAsync("collaboration.mention.body", $"{author} mentioned you in a comment on {record}.", parameters, cancellationToken).ConfigureAwait(false);
            var body = line + "\n\n" + Excerpt(notice.Body);
            foreach (var recipientId in notice.RecipientIds)
            {
                var entry = new UserNotification { UserId = recipientId, Type = TemplateCode, Category = "general", Title = Truncate(subject, 200), Body = Truncate(line, 2000), Url = Truncate(notice.Path, 500) };
                await inbox.AddAsync(entry, cancellationToken).ConfigureAwait(false);
            }

            foreach (var account in accounts.Where(a => notice.RecipientIds.Contains(a.Id) && !string.IsNullOrWhiteSpace(a.Email)))
            {
                var message = new OutboundMessage(CommunicationChannelCodes.Email, account.Email, subject, body, TemplateCode);
                _ = await dispatcher.DispatchAsync(message, setting, cancellationToken).ConfigureAwait(false);
            }
        }
        catch (Exception exception)
        {
            NotNotified(logger, exception, notice.CommentId);
        }
    }
}
