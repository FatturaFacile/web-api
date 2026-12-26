// <copyright file="ReceiveOaiWebhookCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>
/// Handles <see cref="ReceiveOaiWebhookCommand"/>. The slug is looked up in every company, the secret is checked and the
/// delivery is stored once inside that company. The progress of a French formal agreement is applied at once; invoice and
/// receipt callbacks stay "received" until their records are mirrored.
/// </summary>
/// <param name="settings">The settings of every company.</param>
/// <param name="events">The callbacks.</param>
/// <param name="store">The rows of the company.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="tenants">The active tenant.</param>
/// <param name="companies">The active company.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReceiveOaiWebhookCommandHandler(
    ICrossTenantReader<OaiSetting> settings,
    IRepository<OaiWebhookEvent> events,
    OaiStore store,
    ISecretProtector secrets,
    ITenantProvider tenants,
    ICompanyBranchProvider companies,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<ReceiveOaiWebhookCommand, OaiWebhookReceiptDto>
{
    /// <inheritdoc/>
    public Task<OaiWebhookReceiptDto> Handle(ReceiveOaiWebhookCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool SameSecret(string? presented, string expected) =>
        !string.IsNullOrEmpty(presented) && expected.Length > 0
        && CryptographicOperations.FixedTimeEquals(SHA256.HashData(Encoding.UTF8.GetBytes(presented)), SHA256.HashData(Encoding.UTF8.GetBytes(expected)));

    private async Task<OaiWebhookReceiptDto> HandleCoreAsync(ReceiveOaiWebhookCommand request, CancellationToken cancellationToken)
    {
        var slug = request.Slug;
        var setting = (await settings.ListAsync(s => s.WebhookSlug == slug, cancellationToken).ConfigureAwait(false)).FirstOrDefault();

        // The same answer for an unknown slug and a disabled company: the address reveals nothing.
        if (setting is not { IsDeleted: false, IsEnabled: true, TenantId: { } tenantId })
        {
            throw OaiErrors.UnknownWebhook();
        }

        if (!SameSecret(request.Secret, secrets.Unprotect(setting.WebhookSecret)))
        {
            throw OaiErrors.InvalidSignature();
        }

        tenants.SetTenant(tenantId);
        companies.SetCompanyScope(setting.CompanyId, allowedCompanyIds: null);

        var delivery = OaiWebhookDelivery.Parse(OaiWebhookDelivery.Read(request.Body.Span) ?? throw OaiErrors.InvalidPayload(), request.HeaderEvent);
        var key = delivery.Fingerprint(setting.Id);
        if (await FindAsync(key, cancellationToken).ConfigureAwait(false) is { } known)
        {
            return new OaiWebhookReceiptDto(known.Id, known.Event, Duplicate: true);
        }

        var row = new OaiWebhookEvent
        {
            DedupKey = key,
            Event = delivery.Event,
            Resource = delivery.Resource,
            RemoteId = delivery.RemoteId,
            PayloadJson = delivery.StoredPayload(),
            ReceivedAt = clock.UtcNow,
        };
        await events.AddAsync(row, cancellationToken).ConfigureAwait(false);
        await ApplyAsync(row, delivery, cancellationToken).ConfigureAwait(false);
        try
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (UniqueConstraintViolationException)
        {
            // The same delivery arrived twice at once: the other call stored it.
            if (await FindAsync(key, cancellationToken).ConfigureAwait(false) is not { } stored)
            {
                throw;
            }

            return new OaiWebhookReceiptDto(stored.Id, stored.Event, Duplicate: true);
        }

        return new OaiWebhookReceiptDto(row.Id, row.Event, Duplicate: false);
    }

    private async Task<OaiWebhookEvent?> FindAsync(string key, CancellationToken cancellationToken) =>
        (await events.ListAsync(e => e.DedupKey == key, cancellationToken).ConfigureAwait(false)).FirstOrDefault();

    private async Task ApplyAsync(OaiWebhookEvent row, OaiWebhookDelivery delivery, CancellationToken cancellationToken)
    {
        if (string.Equals(row.Resource, OaiWebhookDelivery.InvoiceResource, StringComparison.Ordinal)
            || string.Equals(row.Resource, OaiWebhookDelivery.ReceiptResource, StringComparison.Ordinal))
        {
            return;
        }

        row.Status = OaiWebhookStatuses.Ignored;
        row.ProcessedAt = row.ReceivedAt;
        if (!string.Equals(row.Resource, OaiWebhookDelivery.ConfigurationResource, StringComparison.Ordinal)
            || OaiText.Read(delivery.Data, "fiscal_id") is not { Length: > 0 } fiscalId)
        {
            return;
        }

        var french = await store.ConfigurationsAsync(OaiCountries.France, cancellationToken).ConfigureAwait(false);
        if (french.FirstOrDefault(c => string.Equals(c.FiscalId, fiscalId, StringComparison.Ordinal)) is not { } configuration)
        {
            return;
        }

        configuration.AnnuaireJson = delivery.MergeFormalAgreement(configuration.AnnuaireJson);
        configuration.LastSyncedAt = row.ReceivedAt;
        row.Status = OaiWebhookStatuses.Processed;
    }
}
