// <copyright file="CompleteSsoLoginCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// Handles <see cref="CompleteSsoLoginCommand"/>: the state is single-use (an unknown, used or expired one is a 422),
/// the ID token is validated by <see cref="IOidcTokenClient"/> and the account is resolved by
/// <see cref="SsoSignInProcessor"/>.
/// </summary>
/// <param name="providers">The providers.</param>
/// <param name="tenantProvider">The tenant context.</param>
/// <param name="states">The flow store.</param>
/// <param name="protector">The secret protector.</param>
/// <param name="tokens">The token client.</param>
/// <param name="processor">The shared sign-in processor.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CompleteSsoLoginCommandHandler(
    IRepository<SsoProvider> providers,
    ITenantProvider tenantProvider,
    ISsoStateStore states,
    ISecretProtector protector,
    IOidcTokenClient tokens,
    SsoSignInProcessor processor,
    IUnitOfWork unitOfWork) : IRequestHandler<CompleteSsoLoginCommand, SsoLoginResult>
{
    /// <inheritdoc/>
    public Task<SsoLoginResult> Handle(CompleteSsoLoginCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Major Code Smell", "S2302:\"nameof\" should be used", Justification = "The literal is a user-facing message that merely mentions the word request, not a parameter name.")]
    private async Task<SsoLoginResult> HandleCoreAsync(CompleteSsoLoginCommand request, CancellationToken cancellationToken)
    {
        var flow = await states.TakeAsync(OpaqueToken.Hash(request.State!), cancellationToken).ConfigureAwait(false);
        if (flow is not { Kind: SsoLoginState.OidcKind })
        {
            throw RequestValidationException.ForField("state", "The sign-in request is unknown or has expired.");
        }

        tenantProvider.SetTenant(flow.TenantId);
        var rows = await providers.ListAsync(p => p.TenantId == flow.TenantId && p.Enabled, cancellationToken).ConfigureAwait(false);
        var provider = rows.Count > 0 ? rows[0] : throw EntityNotFoundException.For(nameof(SsoProvider), flow.TenantId);
        if (!SsoProviderDto.IsReady(provider, hasSecret: !string.IsNullOrEmpty(provider.ClientSecretProtected)))
        {
            throw new BusinessRuleViolationException(StartSsoLoginCommandHandler.NotAvailableCode, "Single sign-on is not available for this tenant.");
        }

        var identity = await tokens.ExchangeAsync(
            new OidcExchangeRequest(
                provider.Issuer,
                provider.TokenEndpoint!,
                provider.JwksUri!,
                provider.ClientId,
                protector.Unprotect(provider.ClientSecretProtected!),
                provider.TokenEndpointAuthMethod,
                provider.RedirectUri,
                request.Code!,
                flow.CodeVerifier,
                flow.Nonce,
                provider.RoleClaim),
            cancellationToken).ConfigureAwait(false);
        var policy = new SsoSignInPolicy(provider.AllowedEmailDomains, SsoRoleMapping.Parse(provider.RoleMappingJson), provider.DefaultRole, provider.SyncRoleOnLogin, provider.JitProvisioning);
        var result = await processor.CompleteAsync(flow.TenantId, identity, policy, "sso_oidc", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result;
    }
}
