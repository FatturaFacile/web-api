// <copyright file="SsoSignInProcessor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// The part of a single sign-on flow shared by OIDC and SAML once the identity is validated: e-mail domain check,
/// role resolution, account resolution (with just-in-time provisioning) and the audit entry.
/// </summary>
/// <param name="accounts">The account gateway.</param>
/// <param name="audit">The audit trail.</param>
public sealed class SsoSignInProcessor(ISsoAccountGateway accounts, ISecurityAuditWriter audit)
{
    /// <summary>
    /// Completes the sign-in of a validated identity.
    /// </summary>
    /// <param name="tenantId">The tenant that owns the provider.</param>
    /// <param name="identity">The validated identity.</param>
    /// <param name="policy">The provider settings.</param>
    /// <param name="authMethod">The audit method ("sso_oidc" or "sso_saml").</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The authenticated account.</returns>
    public Task<SsoLoginResult> CompleteAsync(Guid tenantId, SsoIdentity identity, SsoSignInPolicy policy, string authMethod, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(identity);
        ArgumentNullException.ThrowIfNull(policy);
        ArgumentException.ThrowIfNullOrWhiteSpace(authMethod);
        return CompleteCoreAsync(tenantId, identity, policy, authMethod, cancellationToken);
    }

    private async Task<SsoLoginResult> CompleteCoreAsync(Guid tenantId, SsoIdentity identity, SsoSignInPolicy policy, string authMethod, CancellationToken cancellationToken)
    {
        var at = identity.Email.AsSpan().LastIndexOf('@');
        var domain = at > 0 ? identity.Email[(at + 1)..].ToLowerInvariant() : string.Empty;
        if (!policy.AllowedDomains.Contains(domain, StringComparer.OrdinalIgnoreCase))
        {
            throw new BadRequestException("sso_email_domain_not_allowed", "The e-mail domain is not allowed to sign in with this provider.");
        }

        var role = SsoRoleMapping.Resolve(identity.Roles, policy.RoleMapping) ?? policy.DefaultRole;
        var userId = await accounts.ResolveAsync(tenantId, identity, role, policy.JitProvisioning, policy.SyncRoleOnLogin, cancellationToken).ConfigureAwait(false);
        await audit.RecordAsync(
            new SecurityAuditRecord { EventType = SecurityAuditEvents.SsoLogin, SubjectUserId = userId, TenantId = tenantId, AuthMethod = authMethod },
            cancellationToken).ConfigureAwait(false);
        return new SsoLoginResult(userId, tenantId);
    }
}
