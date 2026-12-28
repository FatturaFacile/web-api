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
/// <param name="requests">The provider requests.</param>
/// <param name="fallback">The SMS fallback.</param>
/// <param name="outbox">The outgoing messages.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ReplyOmniThreadCommandHandler(OmniThreads threads, OmniCompliance compliance, OmniSendRequests requests, OmniFallback fallback, OmniOutbox outbox, IRepository<OmniMessagingAccount> accounts, IDateTimeProvider clock, IMapper mapper)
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

        var draft = new OmniMessage { Body = request.Body!, Category = OmniMessageCategories.Utility };
        var (send, from) = requests.Create(thread, account, draft.Body, report.Decision.SenderOverride, request.CallbackBase);
        var message = await outbox.SendAsync(thread, draft, account, send, from, cancellationToken).ConfigureAwait(false);
        if (string.Equals(message.DeliveryStatus, OmniDeliveryStatuses.Failed, StringComparison.Ordinal))
        {
            _ = await fallback.EvaluateAsync(message.Id, request.CallbackBase, cancellationToken).ConfigureAwait(false);
        }

        return mapper.Map<OmniMessageDto>(message);
    }
}
