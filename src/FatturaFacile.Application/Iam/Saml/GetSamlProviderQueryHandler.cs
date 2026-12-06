// <copyright file="GetSamlProviderQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// Handles <see cref="GetSamlProviderQuery"/>.
/// </summary>
/// <param name="providers">The providers.</param>
/// <param name="tenantProvider">The tenant context.</param>
/// <param name="urls">The service provider endpoints.</param>
public sealed class GetSamlProviderQueryHandler(IRepository<SamlProvider> providers, ITenantProvider tenantProvider, ISamlServiceProviderUrls urls)
    : IRequestHandler<GetSamlProviderQuery, SamlProviderDto?>
{
    /// <inheritdoc/>
    public Task<SamlProviderDto?> Handle(GetSamlProviderQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<SamlProviderDto?> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw new BadRequestException("missing_tenant_context", "A tenant context is required.");
        var rows = await providers.ListAsync(p => p.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        return rows.Count > 0 ? SamlProviderDto.From(rows[0], urls.For(tenantId)) : null;
    }
}
