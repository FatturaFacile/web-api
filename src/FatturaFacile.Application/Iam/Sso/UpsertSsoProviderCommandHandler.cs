// <copyright file="UpsertSsoProviderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// Handles <see cref="UpsertSsoProviderCommand"/>: the client secret is protected at rest, the endpoints come from
/// discovery or from the request, and the provider cannot be disabled while the tenant enforces single sign-on only.
/// </summary>
/// <param name="providers">The providers.</param>
/// <param name="tenantProvider">The tenant context.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="policies">The security policy.</param>
/// <param name="protector">The secret protector.</param>
/// <param name="discovery">The discovery client.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpsertSsoProviderCommandHandler(
    IRepository<SsoProvider> providers,
    ITenantProvider tenantProvider,
    ICurrentUserService currentUser,
    ISecurityPolicyProvider policies,
    ISecretProtector protector,
    IOidcDiscoveryClient discovery,
    ISecurityAuditWriter audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<UpsertSsoProviderCommand, SsoProviderDto>
{
    /// <inheritdoc/>
    public Task<SsoProviderDto> Handle(UpsertSsoProviderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Required(Optional<string?> value) => value.Value ?? string.Empty;

    private async Task<SsoProviderDto> HandleCoreAsync(UpsertSsoProviderCommand command, CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw new BadRequestException("missing_tenant_context", "A tenant context is required.");
        _ = currentUser.UserId ?? throw new UnauthenticatedException();
        if (command.Enabled.Value == false && (await policies.ForTenantAsync(tenantId, cancellationToken).ConfigureAwait(false)).SsoOnly)
        {
            throw RequestValidationException.ForField("enabled", "Single sign-on cannot be disabled while password sign-in is refused.");
        }

        var rows = await providers.ListAsync(p => p.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        var isNew = rows.Count == 0;
        var provider = isNew ? new SsoProvider(Required(command.Name), Required(command.Issuer), Required(command.RedirectUri), Required(command.ClientId)) : rows[0];
        provider.Connect(
            Required(command.Name),
            Required(command.Issuer),
            Required(command.RedirectUri),
            Required(command.ClientId),
            command.Scopes.HasValue ? command.Scopes.Value : provider.Scopes,
            command.TokenEndpointAuthMethod.HasValue ? command.TokenEndpointAuthMethod.Value : provider.TokenEndpointAuthMethod);
        if (command.ClientSecret.HasValue)
        {
            provider.SetClientSecret(string.IsNullOrEmpty(command.ClientSecret.Value) ? null : protector.Protect(command.ClientSecret.Value));
        }

        await ApplyEndpointsAsync(provider, command, cancellationToken).ConfigureAwait(false);
        provider.Configure(
            command.AllowedEmailDomains.Value ?? [],
            command.RoleClaim.HasValue ? command.RoleClaim.Value : provider.RoleClaim,
            command.RoleMapping.HasValue ? SsoRoleMapping.Serialize(command.RoleMapping.Value) : provider.RoleMappingJson,
            command.DefaultRole.HasValue ? command.DefaultRole.Value : provider.DefaultRole,
            command.SyncRoleOnLogin.Value ?? provider.SyncRoleOnLogin,
            command.JitProvisioning.Value ?? provider.JitProvisioning,
            command.Enabled.Value ?? provider.Enabled);
        if (isNew)
        {
            provider.AssignTenant(tenantId);
            await providers.AddAsync(provider, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            providers.Update(provider);
        }

        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.SsoConfigured, TenantId = tenantId }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SsoProviderDto.From(provider);
    }

    private async Task ApplyEndpointsAsync(SsoProvider provider, UpsertSsoProviderCommand command, CancellationToken cancellationToken)
    {
        var authorization = command.AuthorizationEndpoint.HasValue ? command.AuthorizationEndpoint.Value : provider.AuthorizationEndpoint;
        var token = command.TokenEndpoint.HasValue ? command.TokenEndpoint.Value : provider.TokenEndpoint;
        var jwks = command.JwksUri.HasValue ? command.JwksUri.Value : provider.JwksUri;
        var endSession = command.EndSessionEndpoint.HasValue ? command.EndSessionEndpoint.Value : provider.EndSessionEndpoint;
        var postLogout = command.PostLogoutRedirectUri.HasValue ? command.PostLogoutRedirectUri.Value : provider.PostLogoutRedirectUri;
        if (command.UseDiscovery.Value == true)
        {
            var document = await discovery.DiscoverAsync(provider.Issuer, cancellationToken).ConfigureAwait(false);
            authorization = command.AuthorizationEndpoint.Value ?? document.AuthorizationEndpoint;
            token = command.TokenEndpoint.Value ?? document.TokenEndpoint;
            jwks = command.JwksUri.Value ?? document.JwksUri;
            endSession = command.EndSessionEndpoint.Value ?? document.EndSessionEndpoint ?? endSession;
            provider.MarkDiscovered(clock.UtcNow);
        }

        provider.SetEndpoints(authorization, token, jwks, endSession, postLogout);
    }
}
