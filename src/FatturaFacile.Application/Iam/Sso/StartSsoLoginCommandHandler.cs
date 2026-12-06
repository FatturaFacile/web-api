// <copyright file="StartSsoLoginCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// Handles <see cref="StartSsoLoginCommand"/>: builds the authorization URL with a random state, a nonce and a PKCE
/// challenge; only a hash of the state is stored. A tenant without a ready, enabled provider is a 422.
/// </summary>
/// <param name="providers">The providers.</param>
/// <param name="tenantProvider">The tenant context.</param>
/// <param name="states">The flow store.</param>
public sealed class StartSsoLoginCommandHandler(IRepository<SsoProvider> providers, ITenantProvider tenantProvider, ISsoStateStore states)
    : IRequestHandler<StartSsoLoginCommand, SsoStartDto>
{
    /// <summary>The error code of a tenant without usable single sign-on.</summary>
    public const string NotAvailableCode = "sso_not_available";

    /// <inheritdoc/>
    public Task<SsoStartDto> Handle(StartSsoLoginCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.TenantId!.Value, cancellationToken);
    }

    [SuppressMessage("Major Code Smell", "S3995:URI return values should not be strings", Justification = "The authorization endpoint may be configured as text and the value is stored and returned as a string in the DTO.")]
    private static string Url(SsoProvider provider, string state, string nonce, string challenge)
    {
        var separator = provider.AuthorizationEndpoint!.Contains('?', StringComparison.Ordinal) ? '&' : '?';
        return provider.AuthorizationEndpoint
            + separator
            + "response_type=code"
            + "&client_id=" + Uri.EscapeDataString(provider.ClientId)
            + "&redirect_uri=" + Uri.EscapeDataString(provider.RedirectUri)
            + "&scope=" + Uri.EscapeDataString(provider.Scopes)
            + "&state=" + Uri.EscapeDataString(state)
            + "&nonce=" + Uri.EscapeDataString(nonce)
            + "&code_challenge=" + Uri.EscapeDataString(challenge)
            + "&code_challenge_method=S256";
    }

    private async Task<SsoStartDto> HandleCoreAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        tenantProvider.SetTenant(tenantId);
        var rows = await providers.ListAsync(p => p.TenantId == tenantId && p.Enabled, cancellationToken).ConfigureAwait(false);
        if (rows.Count == 0 || !SsoProviderDto.IsReady(rows[0], hasSecret: !string.IsNullOrEmpty(rows[0].ClientSecretProtected)))
        {
            throw new BusinessRuleViolationException(NotAvailableCode, "Single sign-on is not available for this tenant.");
        }

        var state = OpaqueToken.Generate();
        var nonce = OpaqueToken.Generate();
        var verifier = SsoPkce.CreateVerifier();
        await states.SaveAsync(OpaqueToken.Hash(state), new SsoLoginState(SsoLoginState.OidcKind, tenantId, nonce, verifier), SsoLoginState.Lifetime, cancellationToken).ConfigureAwait(false);
        return new SsoStartDto(Url(rows[0], state, nonce, SsoPkce.Challenge(verifier)));
    }
}
