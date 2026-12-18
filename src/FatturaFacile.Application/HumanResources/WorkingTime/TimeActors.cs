// <copyright file="TimeActors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>
/// Decides who may reach which working time records: everyone their own, the owners and administrators of the
/// company all of them. The employee of a record is the user.
/// </summary>
/// <param name="memberships">The memberships.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenant">The tenant.</param>
public sealed class TimeActors(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenant)
{
    private static readonly string[] ManagerRoles = [TenantRoles.Owner, TenantRoles.Admin];

    private bool? _manager;

    /// <summary>Gets the name written in the history for the current user.</summary>
    public string ActorName => currentUser.Email ?? currentUser.UserId?.ToString("D") ?? string.Empty;

    /// <summary>Gets the current user.</summary>
    /// <returns>The identifier of the user.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">Nobody is signed in.</exception>
    public Guid RequireUserId() => currentUser.UserId ?? throw HrErrors.TimeForbidden();

    /// <summary>Tells whether the current user manages the working time of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True for an owner or an administrator.</returns>
    public async Task<bool> IsManagerAsync(CancellationToken cancellationToken)
    {
        if (_manager is { } known)
        {
            return known;
        }

        var user = currentUser.UserId;
        var company = tenant.TenantId;
        var found = user is { } userId && company is { } tenantId
            && (await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false))
                .Any(m => !m.IsSuspended && ManagerRoles.Contains(m.Role, StringComparer.Ordinal));
        _manager = found;
        return found;
    }

    /// <summary>Requires the current user to manage the working time.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The user does not manage the working time.</exception>
    public async Task EnsureManagerAsync(CancellationToken cancellationToken)
    {
        if (!await IsManagerAsync(cancellationToken).ConfigureAwait(false))
        {
            throw HrErrors.TimeForbidden();
        }
    }

    /// <summary>Requires the records of a user to be the own ones, or the current user to manage the working time.</summary>
    /// <param name="employeeId">The user of the records.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The records belong to somebody else.</exception>
    public async Task EnsureCanReachAsync(Guid employeeId, CancellationToken cancellationToken)
    {
        if (employeeId != RequireUserId())
        {
            await EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>Requires a user to be an active member of the company.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The user is not a member.</exception>
    public async Task EnsureMemberAsync(Guid userId, CancellationToken cancellationToken)
    {
        var company = tenant.TenantId;
        var found = company is { } tenantId
            && (await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false)).Count > 0;
        if (!found)
        {
            throw HrErrors.TimeUserNotFound();
        }
    }
}
