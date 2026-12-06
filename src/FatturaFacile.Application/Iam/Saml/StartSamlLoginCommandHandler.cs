// <copyright file="StartSamlLoginCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Sso;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// Handles <see cref="StartSamlLoginCommand"/>: builds the authentication request, remembers its identifier under a
/// hashed relay state and answers the redirect URL. A tenant without an enabled, complete provider is a 422.
/// </summary>
/// <param name="providers">The providers.</param>
/// <param name="tenantProvider">The tenant context.</param>
/// <param name="states">The flow store.</param>
/// <param name="urls">The service provider endpoints.</param>
/// <param name="clock">The clock.</param>
public sealed class StartSamlLoginCommandHandler(
    IRepository<SamlProvider> providers,
    ITenantProvider tenantProvider,
    ISsoStateStore states,
    ISamlServiceProviderUrls urls,
    IDateTimeProvider clock) : IRequestHandler<StartSamlLoginCommand, SamlStartDto>
{
    /// <summary>The error code of a tenant without usable SAML sign-in.</summary>
    public const string NotAvailableCode = "saml_not_available";

    /// <inheritdoc/>
    public Task<SamlStartDto> Handle(StartSamlLoginCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.TenantId!.Value, cancellationToken);
    }

    private async Task<SamlStartDto> HandleCoreAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        tenantProvider.SetTenant(tenantId);
        var rows = await providers.ListAsync(p => p.TenantId == tenantId && p.Enabled, cancellationToken).ConfigureAwait(false);
        if (rows.Count == 0 || rows[0].IdpCertificates.Count == 0)
        {
            throw new BusinessRuleViolationException(NotAvailableCode, "SAML sign-in is not available for this tenant.");
        }

        var requestId = "_" + Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(16));
        var relay = OpaqueToken.Generate();
        await states.SaveAsync(OpaqueToken.Hash(relay), new SsoLoginState(SsoLoginState.SamlKind, tenantId, requestId, CodeVerifier: null), SsoLoginState.Lifetime, cancellationToken).ConfigureAwait(false);
        var xml = SamlAuthnRequestBuilder.BuildXml(requestId, clock.UtcNow, rows[0].IdpSsoUrl, urls.For(tenantId));
        return new SamlStartDto(SamlAuthnRequestBuilder.BuildRedirectUrl(rows[0].IdpSsoUrl, xml, relay));
    }
}
