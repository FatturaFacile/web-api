// <copyright file="HandleSamlLogoutQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// Handles <see cref="HandleSamlLogoutQuery"/>. Sessions are revoked by the signed-in user through the session
/// endpoints; the logout call only needs to be acknowledged.
/// </summary>
/// <param name="providers">The providers.</param>
/// <param name="tenantProvider">The tenant context.</param>
public sealed class HandleSamlLogoutQueryHandler(IRepository<SamlProvider> providers, ITenantProvider tenantProvider)
    : IRequestHandler<HandleSamlLogoutQuery, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(HandleSamlLogoutQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.TenantId, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        tenantProvider.SetTenant(tenantId);
        return await providers.AnyAsync(p => p.TenantId == tenantId && p.Enabled, cancellationToken).ConfigureAwait(false)
            ? true
            : throw EntityNotFoundException.For(nameof(SamlProvider), tenantId);
    }
}
