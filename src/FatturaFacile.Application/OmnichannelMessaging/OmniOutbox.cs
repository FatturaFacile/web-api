// <copyright file="OmniOutbox.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Stores an outgoing message, hands it to the provider once and records the answer.</summary>
/// <param name="messages">The messages.</param>
/// <param name="provider">The providers.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
/// <param name="options">The deployment settings.</param>
public sealed class OmniOutbox(
    IRepository<OmniMessage> messages,
    IOmniMessageSender provider,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock,
    IOptions<OmnichannelOptions> options)
{
    /// <summary>Sends a message in a conversation.</summary>
    /// <param name="thread">The tracked or new conversation.</param>
    /// <param name="message">The new message; its conversation, account, direction and state are filled in.</param>
    /// <param name="account">The sending account.</param>
    /// <param name="send">The provider request.</param>
    /// <param name="from">The sender shown on the message.</param>
    /// <param name="cancellationToken">The cancellation token; once the message is stored the send is not cancelled.</param>
    /// <returns>The message with its delivery state.</returns>
    public Task<OmniMessage> SendAsync(OmniConversationThread thread, OmniMessage message, OmniMessagingAccount account, OmniSendRequest send, string? from, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(thread);
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(account);
        ArgumentNullException.ThrowIfNull(send);
        return SendCoreAsync(thread, message, account, send, from, cancellationToken);
    }

    private async Task<OmniMessage> SendCoreAsync(OmniConversationThread thread, OmniMessage message, OmniMessagingAccount account, OmniSendRequest send, string? from, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        message.ThreadId = thread.Id;
        message.AccountId = account.Id;
        message.ChannelType = account.ChannelType;
        message.Direction = OmniMessageDirections.Outbound;
        message.RecipientIdentifier = send.Recipient.Length == 0 ? null : send.Recipient;
        message.DeliveryStatus = OmniDeliveryStatuses.Queued;
        message.QueuedAt = now;
        await messages.AddAsync(message, cancellationToken).ConfigureAwait(false);
        thread.LastMessageAt = now;
        thread.PreferredChannel = account.ChannelType;
        thread.Status = OmniThreadStatuses.PendingCustomer;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var result = send.Recipient.Length == 0
            ? new OmniSendResult(Ok: false, Error: "no_recipient")
            : await provider.SendAsync(send, CancellationToken.None).ConfigureAwait(false);
        Record(message, account, result, from);
        messages.Update(message);
        _ = await unitOfWork.SaveChangesAsync(CancellationToken.None).ConfigureAwait(false);
        return message;
    }

    private void Record(OmniMessage message, OmniMessagingAccount account, OmniSendResult result, string? from)
    {
        if (!result.Ok)
        {
            message.DeliveryStatus = OmniDeliveryStatuses.Failed;
            message.FailureReason = result.Error;
            return;
        }

        var now = clock.UtcNow;
        message.ExternalMessageId = result.ExternalMessageId;
        message.SenderIdentifier = from;
        message.SentAt = now;
        message.DeliveryStatus = OmniDeliveryStatuses.Sent;
        if (OmniChannelTypes.IsTelegram(account.ChannelType))
        {
            // Telegram reports no receipts: an accepted message is in the chat.
            message.DeliveryStatus = OmniDeliveryStatuses.Delivered;
            message.DeliveredAt = now;
        }
        else if (OmniChannelTypes.IsSms(account.ChannelType))
        {
            message.CostCreditsUsed = OmniSmsSegments.Count(message.Body) * options.Value.CreditsPerSegment;
        }
    }
}
