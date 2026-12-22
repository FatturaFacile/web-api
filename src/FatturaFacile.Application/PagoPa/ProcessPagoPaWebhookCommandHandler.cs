// <copyright file="ProcessPagoPaWebhookCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>
/// Handles <see cref="ProcessPagoPaWebhookCommand"/>. The address finds the configuration (404 for an unknown or switched off one, the same
/// answer for both), the signature of the body is checked before anything is read (401), and the receipt is taken in inside the company.
/// </summary>
/// <param name="crossTenant">The configurations of every company, found only by their unguessable slug.</param>
/// <param name="ingestor">The ingestor of the receipts.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ProcessPagoPaWebhookCommandHandler(
    ICrossTenantReader<PagoPaIntermediaryConfig> crossTenant,
    PagoPaReceiptIngestor ingestor,
    ISecretProtector secrets,
    ITenantProvider tenants,
    IMapper mapper)
    : IRequestHandler<ProcessPagoPaWebhookCommand, PagoPaRtReceiptDto>
{
    /// <inheritdoc/>
    public Task<PagoPaRtReceiptDto> Handle(ProcessPagoPaWebhookCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PagoPaRtReceiptDto> HandleCoreAsync(ProcessPagoPaWebhookCommand request, CancellationToken cancellationToken)
    {
        var slug = request.Slug;
        var rows = await crossTenant.ListAsync(c => c.WebhookSlug == slug, cancellationToken).ConfigureAwait(false);
        var config = rows.Count == 1 ? rows[0] : null;
        if (config is not { IsDeleted: false, IsActive: true, TenantId: not null })
        {
            throw PagoPaErrors.WebhookNotFound();
        }

        if (!PagoPaWebhookSignature.IsGenuine(SdiSecrets.Reveal(secrets, config.WebhookSecret), request.Body, request.Signature))
        {
            throw PagoPaErrors.InvalidSignature();
        }

        tenants.SetTenant(config.TenantId);
        var taken = await ingestor.IngestAsync(config, request.Body, format: null, cancellationToken).ConfigureAwait(false);
        return mapper.Map<PagoPaRtReceiptDto>(taken.Receipt);
    }
}
