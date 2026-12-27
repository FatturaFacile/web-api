// <copyright file="TestOmniAccountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="TestOmniAccountCommand"/>.</summary>
/// <param name="accounts">The accounts.</param>
/// <param name="rules">The account rules.</param>
/// <param name="probe">The provider check.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TestOmniAccountCommandHandler(IRepository<OmniMessagingAccount> accounts, OmniAccounts rules, IOmniProviderProbe probe, IUnitOfWork unitOfWork)
    : IRequestHandler<TestOmniAccountCommand, OmniProbeResult>
{
    /// <inheritdoc/>
    public Task<OmniProbeResult> Handle(TestOmniAccountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OmniProbeResult> HandleCoreAsync(TestOmniAccountCommand request, CancellationToken cancellationToken)
    {
        var account = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var target = new OmniProbeAccount(account.ChannelType, rules.Credentials(account), account.WabaPhoneNumberId);
        var result = await probe.TestAsync(target, cancellationToken).ConfigureAwait(false);
        if (!result.Ok || !request.RegisterWebhook || !string.Equals(account.ChannelType, OmniChannelTypes.Telegram, StringComparison.Ordinal))
        {
            return result;
        }

        var callback = new Uri(OmniWebhookAddress.For(request.CallbackBase, account.ChannelType, account.Id));
        var registered = await probe.RegisterTelegramWebhookAsync(target, callback, rules.WebhookSecret(account), cancellationToken).ConfigureAwait(false);
        if (registered.Ok && !string.IsNullOrWhiteSpace(result.Username))
        {
            account.TelegramBotUsername = result.Username;
            accounts.Update(account);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return registered.Ok ? result : registered;
    }
}
