// <copyright file="VerifyOmniWebhookQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="VerifyOmniWebhookQuery"/>.</summary>
/// <param name="accounts">The accounts of every company.</param>
/// <param name="rules">The account rules.</param>
public sealed class VerifyOmniWebhookQueryHandler(ICrossTenantReader<OmniMessagingAccount> accounts, OmniAccounts rules)
    : IRequestHandler<VerifyOmniWebhookQuery, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(VerifyOmniWebhookQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(VerifyOmniWebhookQuery request, CancellationToken cancellationToken)
    {
        var id = request.AccountId;
        var account = (await accounts.ListAsync(a => a.Id == id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return account is { IsDeleted: false }
            && string.Equals(account.ChannelType, OmniChannelTypes.WhatsApp, StringComparison.Ordinal)
            && string.Equals(request.Mode, "subscribe", StringComparison.Ordinal)
            && OmniWebhookSignature.Same(request.Token, rules.Credentials(account).GetValueOrDefault(OmniCredentialKeys.VerifyToken));
    }
}
