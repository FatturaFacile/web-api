// <copyright file="SsoAccountGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Sso;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Identity;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Iam.Sso;

/// <summary>
/// <see cref="ISsoAccountGateway"/> over ASP.NET Core Identity and the tenant memberships. A provisioned account has
/// no password (it can only sign in through its provider or after a password reset) and a confirmed e-mail address,
/// because the provider verified it.
/// </summary>
/// <param name="users">The user manager.</param>
/// <param name="context">The database context.</param>
public sealed class SsoAccountGateway(UserManager<ApplicationUser> users, ApplicationDbContext context) : ISsoAccountGateway
{
    /// <summary>The error code of an account that may not sign in through the provider.</summary>
    public const string NotProvisionedCode = "sso_not_provisioned";

    /// <inheritdoc/>
    public Task<Guid> ResolveAsync(Guid tenantId, SsoIdentity identity, string? role, bool provision, bool syncRole, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(identity);
        return ResolveCoreAsync(tenantId, identity, role, provision, syncRole, cancellationToken);
    }

    private static string DisplayName(SsoIdentity identity)
    {
        if (!string.IsNullOrWhiteSpace(identity.Name))
        {
            return identity.Name.Trim();
        }

        var at = identity.Email.IndexOf('@', StringComparison.Ordinal);
        return at > 0 ? identity.Email[..at] : identity.Email;
    }

    private async Task<Guid> ResolveCoreAsync(Guid tenantId, SsoIdentity identity, string? role, bool provision, bool syncRole, CancellationToken cancellationToken)
    {
        var user = await users.FindByEmailAsync(identity.Email).ConfigureAwait(false)
            ?? await ProvisionAsync(tenantId, identity, provision).ConfigureAwait(false);

        if (!user.IsActive || user.IsDeleted)
        {
            throw new ForbiddenAccessException("sso_account_inactive", "The account is not active.");
        }

        var membership = await context.TenantMemberships
            .FirstOrDefaultAsync(m => m.UserId == user.Id && m.TenantId == tenantId, cancellationToken)
            .ConfigureAwait(false);
        if (membership is null)
        {
            if (!provision)
            {
                throw new ForbiddenAccessException(NotProvisionedCode, "The account is not a member of this tenant.");
            }

            _ = context.TenantMemberships.Add(new TenantMembership(tenantId, user.Id, role ?? TenantRoles.Member));
        }
        else
        {
            if (membership.IsSuspended)
            {
                throw new ForbiddenAccessException("sso_account_suspended", "The membership is suspended.");
            }

            if (syncRole && role is not null && !membership.IsOwner && !string.Equals(membership.Role, role, StringComparison.Ordinal))
            {
                membership.ChangeRole(role);
            }
        }

        if (user.ActiveTenantId is null)
        {
            user.ActiveTenantId = tenantId;
            _ = await users.UpdateAsync(user).ConfigureAwait(false);
        }

        return user.Id;
    }

    private async Task<ApplicationUser> ProvisionAsync(Guid tenantId, SsoIdentity identity, bool provision)
    {
        if (!provision)
        {
            throw new ForbiddenAccessException(NotProvisionedCode, "The account is not registered for this tenant.");
        }

        var user = new ApplicationUser
        {
            UserName = identity.Email,
            Email = identity.Email,
            EmailConfirmed = true,
            Name = DisplayName(identity),
            ActiveTenantId = tenantId,
        };
        var created = await users.CreateAsync(user).ConfigureAwait(false);
        return created.Succeeded
            ? user
            : throw new ForbiddenAccessException("sso_provisioning_failed", "The account could not be created.");
    }
}
