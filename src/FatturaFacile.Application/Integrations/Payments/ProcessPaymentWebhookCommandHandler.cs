// <copyright file="ProcessPaymentWebhookCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>Handles <see cref="ProcessPaymentWebhookCommand"/>.</summary>
/// <param name="tenantRows">The tenants.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="reader">The gateway settings.</param>
/// <param name="resolver">The drivers.</param>
/// <param name="events">The processed events.</param>
/// <param name="collector">The booking of a payment.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ProcessPaymentWebhookCommandHandler(IRepository<Tenant> tenantRows, ITenantProvider tenants, PaymentGatewaySettingsReader reader, PaymentGatewayResolver resolver, IRepository<PaymentWebhookEvent> events, PaymentLinkCollector collector, IUnitOfWork unitOfWork)
    : IRequestHandler<ProcessPaymentWebhookCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(ProcessPaymentWebhookCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(ProcessPaymentWebhookCommand request, CancellationToken cancellationToken)
    {
        var tenantId = request.TenantId;
        if (!await tenantRows.AnyAsync(t => t.Id == tenantId, cancellationToken).ConfigureAwait(false))
        {
            throw PaymentErrors.TenantNotFound();
        }

        tenants.SetTenant(tenantId);
        var setting = await reader.FindAsync(cancellationToken).ConfigureAwait(false);
        var gateway = resolver.Find(setting?.Provider ?? PaymentProviders.Local)
            ?? throw new PaymentGatewayException("No online payment provider is configured for this company.");
        var header = string.Equals(gateway.Name, PaymentProviders.Local, StringComparison.Ordinal) ? LocalPaymentLinkGateway.SignatureHeader : PaymentSignatureHeaders.Stripe;
        var confirmation = gateway.ReadWebhook(request.Body, request.Signatures.GetValueOrDefault(header), reader.Credentials(setting));
        if (confirmation is not { Paid: true } || confirmation.EventId.Length > PaymentWebhookEvent.EventIdMaxLength)
        {
            return false;
        }

        var provider = gateway.Name;
        var eventId = confirmation.EventId;
        if (await events.AnyAsync(e => e.Provider == provider && e.EventId == eventId, cancellationToken).ConfigureAwait(false))
        {
            return false;
        }

        // The unique index makes two concurrent calls of one event book once: the loser is rolled back and retried by the provider.
        await events.AddAsync(new PaymentWebhookEvent { Provider = provider, EventId = eventId }, cancellationToken).ConfigureAwait(false);
        await collector.CollectAsync(provider, confirmation, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
