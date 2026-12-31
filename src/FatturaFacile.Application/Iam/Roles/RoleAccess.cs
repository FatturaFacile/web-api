// <copyright file="RoleAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>
/// The caller of role management: the active company, the user and what the user may do.
/// </summary>
/// <param name="currentUser">The acting user.</param>
/// <param name="tenant">The active tenant.</param>
/// <param name="scope">The active company.</param>
/// <param name="client">The request origin.</param>
/// <param name="clock">The clock.</param>
/// <param name="reader">The effective access.</param>
public sealed class RoleAccess(
    ICurrentUserService currentUser,
    ITenantProvider tenant,
    ICompanyBranchProvider scope,
    IClientInfo client,
    IDateTimeProvider clock,
    EffectiveAccessReader reader)
{
    /// <summary>Gets the active company.</summary>
    public Guid? CompanyId => scope.ActiveCompanyId;

    /// <summary>Gets the acting user.</summary>
    /// <returns>The user.</returns>
    /// <exception cref="UnauthenticatedException">Nobody is signed in.</exception>
    public Guid GetUserId() => currentUser.UserId ?? throw new UnauthenticatedException();

    /// <summary>Gets the active tenant.</summary>
    /// <returns>The tenant.</returns>
    /// <exception cref="BadRequestException">No tenant is active.</exception>
    public Guid GetTenantId() => tenant.TenantId ?? throw new BadRequestException("missing_tenant_context", "A tenant context is required.");

    /// <summary>Reads what the acting user holds.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The access.</returns>
    public Task<EffectiveAccess> ReadAsync(CancellationToken cancellationToken) => reader.ReadAsync(GetUserId(), GetTenantId(), CompanyId, cancellationToken);

    /// <summary>
    /// Refuses the request unless the acting user holds the permission and no rule of theirs refuses it.
    /// </summary>
    /// <param name="permission">The permission key.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What the acting user holds.</returns>
    /// <exception cref="ForbiddenAccessException">The permission is missing.</exception>
    public Task<EffectiveAccess> RequireAsync(string permission, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(permission);
        return RequireCoreAsync(permission, cancellationToken);
    }

    private async Task<EffectiveAccess> RequireCoreAsync(string permission, CancellationToken cancellationToken)
    {
        var access = await ReadAsync(cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var context = new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["company_id"] = CompanyId?.ToString(),
            ["context.ip"] = client.IpAddress,
            ["context.hour"] = now.Hour.ToString(CultureInfo.InvariantCulture),
            ["context.weekday"] = ((int)now.DayOfWeek).ToString(CultureInfo.InvariantCulture),
        };
        return PermissionCatalog.Grants(access.Permissions, permission) && AbacEvaluator.Allows(permission, access.AbacRules, context)
            ? access
            : throw new ForbiddenAccessException();
    }
}
