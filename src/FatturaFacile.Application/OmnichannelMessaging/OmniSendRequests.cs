// <copyright file="OmniSendRequests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OmnichannelMessaging;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Builds the provider request of a message to the recipient of a conversation.</summary>
/// <param name="accounts">The account rules.</param>
public sealed class OmniSendRequests(OmniAccounts accounts)
{
    /// <summary>Builds the request.</summary>
    /// <param name="thread">The conversation.</param>
    /// <param name="account">The sending account.</param>
    /// <param name="body">The text.</param>
    /// <param name="senderOverride">The sender the telecom rules impose.</param>
    /// <param name="publicBase">The public address of the API; null leaves SMS delivery reports out.</param>
    /// <returns>The request and the sender shown on the message.</returns>
    public (OmniSendRequest Send, string? From) Create(OmniConversationThread thread, OmniMessagingAccount account, string body, string? senderOverride, Uri? publicBase)
    {
        ArgumentNullException.ThrowIfNull(thread);
        ArgumentNullException.ThrowIfNull(account);
        ArgumentNullException.ThrowIfNull(body);
        var credentials = accounts.Credentials(account);
        var telegram = OmniChannelTypes.IsTelegram(account.ChannelType);
        var sms = OmniChannelTypes.IsSms(account.ChannelType);
        var sender = senderOverride ?? (sms ? account.AlphanumericSenderId ?? credentials.GetValueOrDefault(OmniCredentialKeys.NumericSender) : null);
        var send = new OmniSendRequest(
            new OmniProbeAccount(account.ChannelType, credentials, account.WabaPhoneNumberId),
            (telegram ? thread.RecipientTelegramChatId : thread.RecipientPhoneE164) ?? string.Empty,
            body)
        {
            Sender = sender,
            StatusCallbackUrl = sms && publicBase is not null ? new Uri(OmniWebhookAddress.For(publicBase, account.ChannelType, account.Id)) : null,
        };
        return (send, sender ?? (telegram ? account.TelegramBotUsername : account.WabaPhoneNumberId));
    }
}
