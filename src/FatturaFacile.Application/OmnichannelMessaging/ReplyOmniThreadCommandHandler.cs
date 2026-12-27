// <copyright file="ReplyOmniThreadCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="ReplyOmniThreadCommand"/>.</summary>
/// <param name="threads">The conversation rules.</param>
/// <param name="compliance">The compliance rules.</param>
/// <param name="accountRules">The account rules.</param>
/// <param name="outbox">The outgoing messages.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ReplyOmniThreadCommandHandler(OmniThreads threads, OmniCompliance compliance, OmniAccounts accountRules, OmniOutbox outbox, IRepository<OmniMessagingAccount> accounts, IDateTimeProvider clock, IMapper mapper)
    : IRequestHandler<ReplyOmniThreadCommand, OmniMessageDto>
{
    /// <summary>Meta accepts free text for 24 hours after the last message of the customer.</summary>
    private static readonly TimeSpan ServiceWindow = TimeSpan.FromHours(24);

    /// <inheritdoc/>
    public Task<OmniMessageDto> Handle(ReplyOmniThreadCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OmniMessageDto> HandleCoreAsync(ReplyOmniThreadCommand request, CancellationToken cancellationToken)
    {
        var thread = await threads.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var account = thread.AccountId is { } accountId ? await accounts.GetByIdAsync(accountId, cancellationToken).ConfigureAwait(false) : null;
        if (account is not { IsDeleted: false, IsActive: true })
        {
            throw OmniErrors.AccountInactive();
        }

        if (string.Equals(account.ChannelType, OmniChannelTypes.WhatsApp, StringComparison.Ordinal) && !(thread.LastInboundAt >= clock.UtcNow - ServiceWindow))
        {
            throw OmniErrors.WindowClosed();
        }

        // A reply answers the customer: the relationship exists.
        var report = await compliance.CheckAsync(thread, account, isTransactional: true, hasRelationship: true, cancellationToken).ConfigureAwait(false);
        if (report.Decision.Reason is { } reason)
        {
            throw OmniErrors.Blocked(reason);
        }

        var credentials = accountRules.Credentials(account);
        var telegram = OmniChannelTypes.IsTelegram(account.ChannelType);
        var sms = OmniChannelTypes.IsSms(account.ChannelType);
        var sender = report.Decision.SenderOverride ?? (sms ? account.AlphanumericSenderId ?? credentials.GetValueOrDefault(OmniCredentialKeys.NumericSender) : null);
        var send = new OmniSendRequest(
            new OmniProbeAccount(account.ChannelType, credentials, account.WabaPhoneNumberId),
            (telegram ? thread.RecipientTelegramChatId : thread.RecipientPhoneE164) ?? string.Empty,
            request.Body!)
        {
            Sender = sender,
            StatusCallbackUrl = sms ? new Uri(OmniWebhookAddress.For(request.CallbackBase, account.ChannelType, account.Id)) : null,
        };
        var from = sender ?? (telegram ? account.TelegramBotUsername : account.WabaPhoneNumberId);
        var message = await outbox.SendAsync(thread, account, send, from, cancellationToken).ConfigureAwait(false);
        return mapper.Map<OmniMessageDto>(message);
    }
}
