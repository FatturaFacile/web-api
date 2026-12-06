// <copyright file="CompleteSamlLoginCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Sso;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// Handles <see cref="CompleteSamlLoginCommand"/>: the relay state is single-use and bound to the tenant of the route
/// (otherwise 422), the response is validated by <see cref="ISamlResponseValidator"/> and the account resolved by
/// <see cref="SsoSignInProcessor"/>.
/// </summary>
/// <param name="providers">The providers.</param>
/// <param name="tenantProvider">The tenant context.</param>
/// <param name="states">The flow store.</param>
/// <param name="urls">The service provider endpoints.</param>
/// <param name="validator">The response validator.</param>
/// <param name="processor">The shared sign-in processor.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CompleteSamlLoginCommandHandler(
    IRepository<SamlProvider> providers,
    ITenantProvider tenantProvider,
    ISsoStateStore states,
    ISamlServiceProviderUrls urls,
    ISamlResponseValidator validator,
    SsoSignInProcessor processor,
    IUnitOfWork unitOfWork) : IRequestHandler<CompleteSamlLoginCommand, SsoLoginResult>
{
    /// <inheritdoc/>
    public Task<SsoLoginResult> Handle(CompleteSamlLoginCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Major Code Smell", "S2302:\"nameof\" should be used", Justification = "The literal is a user-facing message that merely mentions the word request, not a parameter name.")]
    private async Task<SsoLoginResult> HandleCoreAsync(CompleteSamlLoginCommand request, CancellationToken cancellationToken)
    {
        tenantProvider.SetTenant(request.TenantId);
        var rows = await providers.ListAsync(p => p.TenantId == request.TenantId && p.Enabled, cancellationToken).ConfigureAwait(false);
        var provider = rows.Count > 0 ? rows[0] : throw EntityNotFoundException.For(nameof(SamlProvider), request.TenantId);
        var flow = await states.TakeAsync(OpaqueToken.Hash(request.RelayState!), cancellationToken).ConfigureAwait(false);
        if (flow is not { Kind: SsoLoginState.SamlKind } || flow.TenantId != request.TenantId)
        {
            throw RequestValidationException.ForField("RelayState", "The sign-in request is unknown or has expired.");
        }

        var identity = await validator.ValidateAsync(
            new SamlResponseContext(
                request.SamlResponse!,
                provider.IdpEntityId,
                provider.IdpCertificates,
                urls.For(request.TenantId),
                flow.Nonce,
                provider.EmailAttribute,
                provider.NameAttribute,
                provider.RoleAttribute),
            cancellationToken).ConfigureAwait(false);
        var policy = new SsoSignInPolicy(provider.AllowedEmailDomains, SsoRoleMapping.Parse(provider.RoleMappingJson), provider.DefaultRole, provider.SyncRoleOnLogin, provider.JitProvisioning);
        var result = await processor.CompleteAsync(request.TenantId, identity, policy, "sso_saml", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result;
    }
}
