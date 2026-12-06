// <copyright file="LedgerAccountingAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Settings;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger;

/// <summary>
/// The accounting access of a member of the tenant (Laravel "VatSettlementPolicy"): the owner, the admin and the accountant, or a
/// member with the "*", "gl.*" or "gl.journals.post" grant. The read-only accountant has none.
/// </summary>
/// <param name="memberships">The membership repository.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class LedgerAccountingAccess(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenants)
{
    private static readonly string[] AccountingRoles = [TenantRoles.Owner, TenantRoles.Admin, TenantRoles.Accountant];
    private static readonly string[] AccountingGrants = ["*", "gl.*", "gl.journals.post"];

    /// <summary>
    /// Checks the accounting access of the signed-in user in the active tenant.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the user has the access.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ForbiddenAccessException">The user has no accounting access in the tenant.</exception>
    public async Task EnsureAsync(CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId || tenants.TenantId is not { } tenantId)
        {
            throw LedgerSettingsErrors.AccountingRoleMissing();
        }

        var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        var membership = rows.FirstOrDefault();
        if (membership is null || !(AccountingRoles.Contains(membership.Role, StringComparer.Ordinal) || membership.Permissions.Any(p => AccountingGrants.Contains(p, StringComparer.Ordinal))))
        {
            throw LedgerSettingsErrors.AccountingRoleMissing();
        }
    }
}
