// <copyright file="ProcessEcommerceWebhookCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ecommerce.Channels;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Application.Ecommerce.Sync;
using FatturaFacile.Domain.Ecommerce;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ecommerce.Webhooks;

/// <summary>
/// Handles <see cref="ProcessEcommerceWebhookCommand"/>. The channel is found by its identifier in every company, the
/// delivery is checked (signature, age, replay) and then processed inside the company of the channel. Order events
/// are imported idempotently, so retries and duplicate deliveries of the platform are harmless.
/// </summary>
/// <param name="channels">The channels of every company.</param>
/// <param name="secrets">The secrets of the channels.</param>
/// <param name="drivers">The drivers.</param>
/// <param name="guard">The replay protection.</param>
/// <param name="importer">The importer of the orders.</param>
/// <param name="tenants">The active company.</param>
public sealed class ProcessEcommerceWebhookCommandHandler(
    ICrossTenantReader<EcommerceChannel> channels,
    EcommerceChannelSecrets secrets,
    IEcommerceDriverFactory drivers,
    WebhookReplayGuard guard,
    EcommerceOrderImporter importer,
    ITenantProvider tenants) : IRequestHandler<ProcessEcommerceWebhookCommand, WebhookResultDto>
{
    /// <inheritdoc/>
    public Task<WebhookResultDto> Handle(ProcessEcommerceWebhookCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WebhookResultDto> HandleCoreAsync(ProcessEcommerceWebhookCommand request, CancellationToken cancellationToken)
    {
        var channel = (await channels.ListAsync(c => c.Id == request.ChannelId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (channel is not { IsDeleted: false, IsActive: true, TenantId: { } tenantId })
        {
            throw EcommerceErrors.Unknown();
        }

        IEcommerceDriver driver;
        try
        {
            driver = drivers.Create(secrets.ContextOf(channel));
        }
        catch (EcommerceException exception)
        {
            throw exception.ToUpstreamFailure();
        }

        if (!driver.VerifyWebhookSignature(request.Call))
        {
            throw EcommerceErrors.BadSignature();
        }

        var claim = guard.Claim(channel.Id, driver, request.Call);
        if (string.Equals(claim.Status, WebhookClaimStatuses.Expired, StringComparison.Ordinal))
        {
            throw EcommerceErrors.Expired();
        }

        // Acknowledged without processing, so the platform stops retrying a delivery that was already handled.
        if (string.Equals(claim.Status, WebhookClaimStatuses.Replayed, StringComparison.Ordinal))
        {
            return WebhookResultDto.Replay;
        }

        tenants.SetTenant(tenantId);
        try
        {
            return await ProcessAsync(channel, driver, request.Call, cancellationToken).ConfigureAwait(false);
        }
        catch (EcommerceException exception)
        {
            guard.Release(claim.Keys);
            throw exception.ToUpstreamFailure();
        }
        catch
        {
            guard.Release(claim.Keys);
            throw;
        }
    }

    private async Task<WebhookResultDto> ProcessAsync(EcommerceChannel channel, IEcommerceDriver driver, EcommerceWebhookCall call, CancellationToken cancellationToken)
    {
        var events = 0;
        var imported = 0;
        var updated = 0;
        var duplicates = 0;
        foreach (var order in await driver.HandleWebhookAsync(call, cancellationToken).ConfigureAwait(false))
        {
            events++;
            switch ((await importer.ImportAsync(channel, order, cancellationToken).ConfigureAwait(false)).Status)
            {
                case EcommerceImportStatuses.Imported:
                    imported++;
                    break;
                case EcommerceImportStatuses.Updated:
                    updated++;
                    break;
                default:
                    duplicates++;
                    break;
            }
        }

        return new WebhookResultDto { Events = events, Imported = imported, Updated = updated, Duplicates = duplicates };
    }
}
