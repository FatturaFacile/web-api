// <copyright file="RefreshSsoDiscoveryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// Handles <see cref="RefreshSsoDiscoveryCommand"/>: 404 without a provider, 502 when the issuer cannot be read.
/// </summary>
/// <param name="providers">The providers.</param>
/// <param name="tenantProvider">The tenant context.</param>
/// <param name="discovery">The discovery client.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RefreshSsoDiscoveryCommandHandler(
    IRepository<SsoProvider> providers,
    ITenantProvider tenantProvider,
    IOidcDiscoveryClient discovery,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<RefreshSsoDiscoveryCommand, SsoProviderDto>
{
    /// <inheritdoc/>
    public Task<SsoProviderDto> Handle(RefreshSsoDiscoveryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<SsoProviderDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw new BadRequestException("missing_tenant_context", "A tenant context is required.");
        var rows = await providers.ListAsync(p => p.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        var provider = rows.Count > 0 ? rows[0] : throw EntityNotFoundException.For(nameof(SsoProvider), tenantId);
        var document = await discovery.DiscoverAsync(provider.Issuer, cancellationToken).ConfigureAwait(false);
        provider.SetEndpoints(document.AuthorizationEndpoint, document.TokenEndpoint, document.JwksUri, document.EndSessionEndpoint ?? provider.EndSessionEndpoint, provider.PostLogoutRedirectUri);
        provider.MarkDiscovered(clock.UtcNow);
        providers.Update(provider);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SsoProviderDto.From(provider);
    }
}
