// <copyright file="GetSsoProviderQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// Handles <see cref="GetSsoProviderQuery"/>.
/// </summary>
/// <param name="providers">The providers.</param>
/// <param name="tenantProvider">The tenant context.</param>
public sealed class GetSsoProviderQueryHandler(IRepository<SsoProvider> providers, ITenantProvider tenantProvider)
    : IRequestHandler<GetSsoProviderQuery, SsoProviderDto?>
{
    /// <inheritdoc/>
    public Task<SsoProviderDto?> Handle(GetSsoProviderQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<SsoProviderDto?> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw new BadRequestException("missing_tenant_context", "A tenant context is required.");
        var rows = await providers.ListAsync(p => p.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        return rows.Count > 0 ? SsoProviderDto.From(rows[0]) : null;
    }
}
