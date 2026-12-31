// <copyright file="RoleAccessPeriodPermissions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Roles;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// The period permissions of the signed-in user in the active tenant and company.
/// </summary>
/// <param name="access">The role and attribute based access control.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenant">The active tenant.</param>
public sealed class RoleAccessPeriodPermissions(RoleAccess access, ICurrentUserService currentUser, ITenantProvider tenant) : IPeriodPermissions
{
    /// <inheritdoc/>
    public Task<bool> HasAsync(string permission, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(permission);
        return HasCoreAsync(permission, cancellationToken);
    }

    /// <inheritdoc/>
    public Task RequireAsync(string permission, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(permission);
        return access.RequireAsync(permission, cancellationToken);
    }

    private async Task<bool> HasCoreAsync(string permission, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null || tenant.TenantId is null)
        {
            return false;
        }

        try
        {
            _ = await access.RequireAsync(permission, cancellationToken).ConfigureAwait(false);
            return true;
        }
        catch (ForbiddenAccessException)
        {
            return false;
        }
    }
}
