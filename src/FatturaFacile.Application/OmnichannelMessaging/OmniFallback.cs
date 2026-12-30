// <copyright file="OmniFallback.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>
/// The cascade fallback: a transactional WhatsApp or Telegram message that failed, or is still not delivered after the delay of the account, is
/// repeated once as an SMS through the active SMS gateway, within the telecom rules of the destination.
/// </summary>
/// <param name="messages">The messages.</param>
/// <param name="threads">The conversations.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="compliance">The compliance rules.</param>
/// <param name="requests">The provider requests.</param>
/// <param name="outbox">The outgoing messages.</param>
/// <param name="media">The download tokens.</param>
/// <param name="options">The deployment settings.</param>
/// <param name="logger">The log.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107", Justification = "One collaborator per concern.")]
public sealed partial class OmniFallback(
    IRepository<OmniMessage> messages,
    IRepository<OmniConversationThread> threads,
    IRepository<OmniMessagingAccount> accounts,
    OmniCompliance compliance,
    OmniSendRequests requests,
    OmniOutbox outbox,
    OmniMediaToken media,
    IOptions<OmnichannelOptions> options,
    ILogger<OmniFallback> logger)
{
    private static readonly TimeSpan DocumentLifetime = TimeSpan.FromDays(7);

    /// <summary>Whether a message may ever be repeated as SMS.</summary>
    /// <param name="message">The message.</param>
    /// <returns>True for a transactional outbound WhatsApp or Telegram message.</returns>
    public static bool IsEligible(OmniMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);
        return message is { IsSystem: false, IsFallbackAttempt: false }
            && string.Equals(message.Direction, OmniMessageDirections.Outbound, StringComparison.Ordinal)
            && !OmniChannelTypes.IsSms(message.ChannelType)
            && !string.Equals(message.Category, OmniMessageCategories.Marketing, StringComparison.Ordinal);
    }

    /// <summary>Sends the SMS when a message needs it.</summary>
    /// <param name="messageId">The message.</param>
    /// <param name="publicBase">The public address of the API; null leaves document link and delivery reports out.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The SMS, or null when none was sent.</returns>
    public async Task<OmniMessage?> EvaluateAsync(Guid messageId, Uri? publicBase, CancellationToken cancellationToken)
    {
        var primary = await messages.GetByIdAsync(messageId, cancellationToken).ConfigureAwait(false);
        if (primary is null || !NeedsFallback(primary)
            || await messages.AnyAsync(m => m.ParentMessageId == messageId && m.IsFallbackAttempt, cancellationToken).ConfigureAwait(false))
        {
            return null;
        }

        var thread = await threads.GetByIdAsync(primary.ThreadId, cancellationToken).ConfigureAwait(false);
        if (thread?.RecipientPhoneE164 is null)
        {
            return null;
        }

        var sms = (await accounts.ListAsync(a => a.IsActive, cancellationToken).ConfigureAwait(false))
            .Where(a => OmniChannelTypes.IsSms(a.ChannelType))
            .OrderByDescending(a => a.IsDefaultForChannel)
            .ThenBy(a => a.CreatedAt)
            .FirstOrDefault();
        if (sms is null)
        {
            return null;
        }

        var report = await compliance.CheckAsync(thread, sms, isTransactional: true, hasRelationship: true, cancellationToken).ConfigureAwait(false);
        if (report.Decision.Reason is { } reason)
        {
            LogBlocked(logger, primary.Id, reason);
            return null;
        }

        var draft = new OmniMessage
        {
            Body = string.Empty,
            Category = primary.Category,
            AttachmentDocumentType = primary.AttachmentDocumentType,
            AttachmentStoragePath = primary.AttachmentStoragePath,
            PaymentLinkUrl = primary.PaymentLinkUrl,
            IsFallbackAttempt = true,
            ParentMessageId = primary.Id,
        };
        draft.Body = Body(primary, draft, publicBase ?? options.Value.PublicBaseUrl);

        // Marked before the SMS leaves, so that a concurrent evaluation does not send a second one.
        primary.DeliveryStatus = OmniDeliveryStatuses.FallbackTriggered;
        messages.Update(primary);
        var channel = thread.PreferredChannel;
        var (send, from) = requests.Create(thread, sms, draft.Body, report.Decision.SenderOverride, publicBase ?? options.Value.PublicBaseUrl);
        var sent = await outbox.SendAsync(thread, draft, sms, send, from, cancellationToken).ConfigureAwait(false);
        LogSent(logger, primary.Id, channel);
        return sent;
    }

    private static bool NeedsFallback(OmniMessage message) =>
        IsEligible(message)
        && !OmniDeliveryProgress.IsDeliveredOrBeyond(message.DeliveryStatus)
        && !string.Equals(message.DeliveryStatus, OmniDeliveryStatuses.FallbackTriggered, StringComparison.Ordinal);

    [LoggerMessage(Level = LogLevel.Warning, Message = "SMS fallback of message {MessageId} blocked: {Reason}.")]
    private static partial void LogBlocked(ILogger logger, Guid messageId, string reason);

    [LoggerMessage(Level = LogLevel.Information, Message = "SMS fallback sent for message {MessageId} of channel {Channel}.")]
    private static partial void LogSent(ILogger logger, Guid messageId, string channel);

    private string Body(OmniMessage primary, OmniMessage fallback, Uri? publicBase)
    {
        // An SMS carries neither documents nor buttons: the PDF and the payment link travel as links.
        List<string> lines = [primary.Body];
        if (fallback.AttachmentStoragePath is not null && publicBase is not null)
        {
            lines.Add(media.Address(publicBase, fallback.Id, DocumentLifetime).AbsoluteUri);
        }

        if (primary.PaymentLinkUrl is { } link && !primary.Body.Contains(link, StringComparison.Ordinal))
        {
            lines.Add(link);
        }

        return string.Join('\n', lines);
    }
}
