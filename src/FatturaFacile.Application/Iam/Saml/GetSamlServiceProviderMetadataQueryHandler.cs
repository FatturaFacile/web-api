// <copyright file="GetSamlServiceProviderMetadataQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// Handles <see cref="GetSamlServiceProviderMetadataQuery"/>: 404 when the tenant has no enabled SAML provider.
/// </summary>
/// <param name="providers">The providers.</param>
/// <param name="tenantProvider">The tenant context.</param>
/// <param name="urls">The service provider endpoints.</param>
public sealed class GetSamlServiceProviderMetadataQueryHandler(IRepository<SamlProvider> providers, ITenantProvider tenantProvider, ISamlServiceProviderUrls urls)
    : IRequestHandler<GetSamlServiceProviderMetadataQuery, string>
{
    /// <inheritdoc/>
    public Task<string> Handle(GetSamlServiceProviderMetadataQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.TenantId, cancellationToken);
    }

    private async Task<string> HandleCoreAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        tenantProvider.SetTenant(tenantId);
        var rows = await providers.ListAsync(p => p.TenantId == tenantId && p.Enabled, cancellationToken).ConfigureAwait(false);
        var provider = rows.Count > 0 ? rows[0] : throw EntityNotFoundException.For(nameof(SamlProvider), tenantId);
        return SamlServiceProviderMetadataBuilder.Build(urls.For(tenantId), provider.SpCertificate);
    }
}
