// <copyright file="OmniOutbox.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Stores an outgoing text, hands it to the provider once and records the answer.</summary>
/// <param name="messages">The messages.</param>
/// <param name="threads">The conversations.</param>
/// <param name="provider">The providers.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
/// <param name="options">The deployment settings.</param>
public sealed class OmniOutbox(
    IRepository<OmniMessage> messages,
    IRepository<OmniConversationThread> threads,
    IOmniMessageSender provider,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock,
    IOptions<OmnichannelOptions> options)
{
    /// <summary>Sends a text in a conversation.</summary>
    /// <param name="thread">The tracked conversation.</param>
    /// <param name="account">The sending account.</param>
    /// <param name="send">The provider request.</param>
    /// <param name="from">The sender shown on the message.</param>
    /// <param name="cancellationToken">The cancellation token; once the message is stored the send is not cancelled.</param>
    /// <returns>The message with its delivery state.</returns>
    public Task<OmniMessage> SendAsync(OmniConversationThread thread, OmniMessagingAccount account, OmniSendRequest send, string? from, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(thread);
        ArgumentNullException.ThrowIfNull(account);
        ArgumentNullException.ThrowIfNull(send);
        return SendCoreAsync(thread, account, send, from, cancellationToken);
    }

    private async Task<OmniMessage> SendCoreAsync(OmniConversationThread thread, OmniMessagingAccount account, OmniSendRequest send, string? from, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var message = new OmniMessage
        {
            ThreadId = thread.Id,
            AccountId = account.Id,
            ChannelType = account.ChannelType,
            Direction = OmniMessageDirections.Outbound,
            RecipientIdentifier = send.Recipient.Length == 0 ? null : send.Recipient,
            Body = send.Body,
            Category = OmniMessageCategories.Utility,
            DeliveryStatus = OmniDeliveryStatuses.Queued,
            QueuedAt = now,
        };
        await messages.AddAsync(message, cancellationToken).ConfigureAwait(false);
        thread.LastMessageAt = now;
        thread.PreferredChannel = account.ChannelType;
        thread.Status = OmniThreadStatuses.PendingCustomer;
        threads.Update(thread);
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
