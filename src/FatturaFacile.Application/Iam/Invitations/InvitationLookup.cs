// <copyright file="InvitationLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Iam.Invitations;

/// <summary>
/// Finds the pending invitation of an opaque token. The requests are anonymous, so the lookup runs outside any tenant
/// scope (the token is unguessable and only its hash is stored) and then pins the request to the inviting tenant.
/// </summary>
/// <param name="invitations">The invitation repository.</param>
/// <param name="tenants">The tenant repository.</param>
/// <param name="accounts">The account gateway.</param>
/// <param name="tenantProvider">The tenant provider.</param>
/// <param name="clock">The clock.</param>
public sealed class InvitationLookup(
    IRepository<TenantInvitation> invitations,
    IRepository<Tenant> tenants,
    IAccountGateway accounts,
    ITenantProvider tenantProvider,
    IDateTimeProvider clock)
{
    /// <summary>
    /// Finds the invitation that can still be accepted.
    /// </summary>
    /// <param name="token">The opaque token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invitation, its tenant and the existing account of the invited address, if any.</returns>
    /// <exception cref="EntityNotFoundException">The token is unknown, revoked, accepted or expired.</exception>
    public Task<FoundInvitation> RequirePendingAsync(string token, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(token);
        return RequirePendingCoreAsync(token, cancellationToken);
    }

    private async Task<FoundInvitation> RequirePendingCoreAsync(string token, CancellationToken cancellationToken)
    {
        var hash = OpaqueToken.Hash(token);
        IReadOnlyList<TenantInvitation> rows;
        using (tenantProvider.BeginGlobalScope())
        {
            rows = await invitations.ListAsync(i => i.TokenHash == hash, cancellationToken).ConfigureAwait(false);
        }

        var invitation = rows.Count > 0 && rows[0].CanBeAccepted(clock.UtcNow) && rows[0].TenantId is not null ? rows[0] : null;
        var tenant = invitation is null ? null : await tenants.GetByIdAsync(invitation.TenantId!.Value, cancellationToken).ConfigureAwait(false);
        if (invitation is null || tenant is null)
        {
            throw EntityNotFoundException.For(nameof(TenantInvitation), nameof(token));
        }

        tenantProvider.SetTenant(invitation.TenantId);
        var account = await accounts.FindByEmailAsync(invitation.Email, cancellationToken).ConfigureAwait(false);
        return new FoundInvitation(invitation, tenant, account);
    }
}
