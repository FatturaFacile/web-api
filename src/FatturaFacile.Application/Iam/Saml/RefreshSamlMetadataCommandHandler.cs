// <copyright file="RefreshSamlMetadataCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// Handles <see cref="RefreshSamlMetadataCommand"/>: 404 without a provider, 422 without a metadata URL or with an
/// unusable document, 502 when the download fails.
/// </summary>
/// <param name="providers">The providers.</param>
/// <param name="tenantProvider">The tenant context.</param>
/// <param name="metadataClient">The metadata downloader.</param>
/// <param name="urls">The service provider endpoints.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RefreshSamlMetadataCommandHandler(
    IRepository<SamlProvider> providers,
    ITenantProvider tenantProvider,
    ISamlMetadataClient metadataClient,
    ISamlServiceProviderUrls urls,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<RefreshSamlMetadataCommand, SamlProviderDto>
{
    /// <inheritdoc/>
    public Task<SamlProviderDto> Handle(RefreshSamlMetadataCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<SamlProviderDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw new BadRequestException("missing_tenant_context", "A tenant context is required.");
        var rows = await providers.ListAsync(p => p.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        var provider = rows.Count > 0 ? rows[0] : throw EntityNotFoundException.For(nameof(SamlProvider), tenantId);
        if (string.IsNullOrWhiteSpace(provider.IdpMetadataUrl))
        {
            throw RequestValidationException.ForField("idp_metadata_url", "The provider has no metadata URL to refresh from.");
        }

        var xml = await metadataClient.FetchAsync(provider.IdpMetadataUrl, cancellationToken).ConfigureAwait(false);
        var metadata = SamlMetadataParser.Parse(xml)
            ?? throw RequestValidationException.ForField("idp_metadata_url", "The metadata document is not a valid identity provider descriptor.");
        provider.Connect(
            provider.Name,
            metadata.EntityId,
            metadata.SsoUrl,
            metadata.SloUrl ?? provider.IdpSloUrl,
            provider.IdpMetadataUrl,
            metadata.Certificates.Count > 0 ? metadata.Certificates : provider.IdpCertificates);
        provider.MarkMetadataRefreshed(clock.UtcNow);
        providers.Update(provider);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SamlProviderDto.From(provider, urls.For(tenantId));
    }
}
