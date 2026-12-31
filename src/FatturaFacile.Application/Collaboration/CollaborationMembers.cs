// <copyright file="CollaborationMembers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Settings.TenantUsers;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Collaboration;

/// <summary>The members of the active company.</summary>
/// <param name="memberships">The memberships.</param>
/// <param name="directory">The member accounts.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenant">The active tenant.</param>
public sealed class CollaborationMembers(
    IRepository<TenantMembership> memberships,
    IMemberDirectory directory,
    ICurrentUserService currentUser,
    ITenantProvider tenant)
{
    /// <summary>Gets the signed-in member.</summary>
    /// <returns>The user.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">Nobody is signed in.</exception>
    public Guid CurrentUserId() => currentUser.UserId ?? throw CollaborationErrors.RecordForbidden();

    /// <summary>Lists the accounts of the members that are not suspended.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accounts.</returns>
    public async Task<IReadOnlyList<MemberAccount>> ActiveAsync(CancellationToken cancellationToken)
    {
        var rows = await RowsAsync(cancellationToken).ConfigureAwait(false);
        return await directory.ListAsync([.. rows.Where(m => !m.IsSuspended).Select(m => m.UserId).Distinct()], cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Determines whether every user is a member of the company.</summary>
    /// <param name="userIds">The users.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when all are members.</returns>
    public Task<bool> AreMembersAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(userIds);
        return AreMembersCoreAsync(userIds, cancellationToken);
    }

    /// <summary>Determines whether the signed-in member is an owner or an administrator of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True for owners and administrators.</returns>
    public async Task<bool> IsManagerAsync(CancellationToken cancellationToken)
    {
        var userId = CurrentUserId();
        var rows = await RowsAsync(cancellationToken).ConfigureAwait(false);
        return rows.Any(m => m.UserId == userId
            && !m.IsSuspended
            && (string.Equals(m.Role, TenantRoles.Owner, StringComparison.Ordinal) || string.Equals(m.Role, TenantRoles.Admin, StringComparison.Ordinal)));
    }

    /// <summary>Gets the display names of users.</summary>
    /// <param name="userIds">The users.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The names by user; deleted accounts are absent.</returns>
    public Task<IReadOnlyDictionary<Guid, string>> NamesAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(userIds);
        return NamesCoreAsync(userIds, cancellationToken);
    }

    private async Task<bool> AreMembersCoreAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken)
    {
        if (userIds.Count == 0)
        {
            return true;
        }

        var rows = await RowsAsync(cancellationToken).ConfigureAwait(false);
        var members = rows.Select(m => m.UserId).ToHashSet();
        return userIds.All(members.Contains);
    }

    private async Task<IReadOnlyDictionary<Guid, string>> NamesCoreAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken)
    {
        if (userIds.Count == 0)
        {
            return new Dictionary<Guid, string>();
        }

        var accounts = await directory.ListAsync(userIds, cancellationToken).ConfigureAwait(false);
        return accounts.ToDictionary(a => a.Id, a => a.Name);
    }

    private Task<IReadOnlyList<TenantMembership>> RowsAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenant.TenantId ?? throw CollaborationErrors.RecordForbidden();
        return memberships.ListAsync(m => m.TenantId == tenantId, cancellationToken);
    }
}
