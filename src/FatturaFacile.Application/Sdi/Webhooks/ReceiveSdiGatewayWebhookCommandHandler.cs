// <copyright file="ReceiveSdiGatewayWebhookCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Sdi.Channels;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sdi;
using MediatR;

namespace FatturaFacile.Application.Sdi.Webhooks;

/// <summary>
/// Handles <see cref="ReceiveSdiGatewayWebhookCommand"/>: 404 for an unknown tenant or one without an API provider, 401
/// for a call that cannot be verified.
/// </summary>
/// <param name="tenants">The tenants.</param>
/// <param name="gateway">Tells the channel of the tenant.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="poller">Reads the channel.</param>
/// <param name="clock">The clock.</param>
public sealed class ReceiveSdiGatewayWebhookCommandHandler(
    IRepository<Tenant> tenants,
    ISdiGateway gateway,
    ISecretProtector secrets,
    SdiChannelPoller poller,
    IDateTimeProvider clock)
    : IRequestHandler<ReceiveSdiGatewayWebhookCommand, Unit>
{
    /// <inheritdoc />
    public Task<Unit> Handle(ReceiveSdiGatewayWebhookCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(ReceiveSdiGatewayWebhookCommand request, CancellationToken cancellationToken)
    {
        var tenant = await tenants.GetByIdAsync(request.TenantId, cancellationToken).ConfigureAwait(false);
        var channel = tenant is null ? null : gateway.ChannelFor(tenant);
        if (tenant is null || !SdiChannels.IsApiProvider(channel))
        {
            throw EntityNotFoundException.For(nameof(Tenant), request.TenantId);
        }

        if (!SdiWebhookVerifier.IsGenuine(channel!, SdiSecrets.Reveal(secrets, tenant.SdiWebhookSecret), request.Call, clock.UtcNow))
        {
            throw new UnauthenticatedException("Invalid webhook credentials.");
        }

        poller.Poll(tenant);
        return Unit.Value;
    }
}
