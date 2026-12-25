// <copyright file="BiAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>
/// Who reaches a dashboard or a saved query of the company: the owner, the members it is shared with and, when it is
/// open to the company, everyone. Only the owner or an owner or administrator of the company deletes or shares it.
/// </summary>
/// <param name="shares">The shares.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="users">The accounts.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="tenants">The company.</param>
public sealed class BiAccess(
    IRepository<BiShare> shares,
    IRepository<TenantMembership> memberships,
    IUserDirectory users,
    ICurrentUserService currentUser,
    ITenantProvider tenants)
{
    /// <summary>Gets the caller.</summary>
    public Guid UserId => currentUser.UserId ?? Guid.Empty;

    /// <summary>Narrows a query to the records the caller can open.</summary>
    /// <typeparam name="T">The record type.</typeparam>
    /// <param name="source">The records of the company.</param>
    /// <param name="resourceType">The resource type of the records.</param>
    /// <returns>The visible records.</returns>
    public IQueryable<T> Visible<T>(IQueryable<T> source, string resourceType)
        where T : BaseEnterpriseEntity, IBiShareable
    {
        var userId = UserId;
        var mine = shares.Query().Where(s => s.ResourceType == resourceType && s.UserId == userId).Select(s => s.ResourceId);
        return source.Where(r => r.Visibility == BiVocabulary.Company || r.OwnerId == userId || mine.Contains(r.Id));
    }

    /// <summary>The shares the caller holds on some records.</summary>
    /// <param name="resourceType">The resource type.</param>
    /// <param name="ids">The records.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The permission per record.</returns>
    public async Task<IReadOnlyDictionary<Guid, string>> PermissionsAsync(string resourceType, IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        var userId = UserId;
        var rows = await shares
            .ListAsync(s => s.ResourceType == resourceType && s.UserId == userId && ids.Contains(s.ResourceId), cancellationToken)
            .ConfigureAwait(false);
        return rows
            .GroupBy(s => s.ResourceId)
            .ToDictionary(g => g.Key, g => g.Any(s => string.Equals(s.Permission, BiVocabulary.Edit, StringComparison.Ordinal)) ? BiVocabulary.Edit : BiVocabulary.View);
    }

    /// <summary>How the caller reaches a record.</summary>
    /// <param name="record">The record.</param>
    /// <param name="permissions">The shares of the caller.</param>
    /// <returns>"owner", "edit", "view" or <see langword="null"/> when it is closed to the caller.</returns>
    public string? Level(IBiShareable record, IReadOnlyDictionary<Guid, string> permissions)
    {
        ArgumentNullException.ThrowIfNull(record);
        ArgumentNullException.ThrowIfNull(permissions);
        return record.OwnerId == UserId ? BiVocabulary.Owner : GrantedLevel(record, permissions);
    }

    /// <summary>Refuses a caller who cannot open the record.</summary>
    /// <param name="record">The record.</param>
    /// <param name="resourceType">The resource type.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The level of the caller.</returns>
    /// <exception cref="ForbiddenAccessException">The record is closed to the caller.</exception>
    public Task<string> RequireViewAsync(IBiShareable record, string resourceType, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        return ViewLevelAsync(record, resourceType, cancellationToken);
    }

    /// <summary>Refuses a caller who cannot change the record.</summary>
    /// <param name="record">The record.</param>
    /// <param name="resourceType">The resource type.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="ForbiddenAccessException">The record is closed to the caller.</exception>
    public async Task RequireEditAsync(IBiShareable record, string resourceType, CancellationToken cancellationToken)
    {
        var level = await RequireViewAsync(record, resourceType, cancellationToken).ConfigureAwait(false);
        if (string.Equals(level, BiVocabulary.View, StringComparison.Ordinal))
        {
            throw BiErrors.AccessDenied();
        }
    }

    /// <summary>Refuses a caller who can neither delete nor share the record.</summary>
    /// <param name="record">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="ForbiddenAccessException">The record is closed to the caller.</exception>
    public Task RequireControlAsync(IBiShareable record, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        return ControlAsync(record, cancellationToken);
    }

    /// <summary>The active members of the company with their names, by name.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The members.</returns>
    public async Task<IReadOnlyList<BiMemberDto>> MembersAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenants.TenantId;
        var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.SuspendedAt == null, cancellationToken).ConfigureAwait(false);
        List<BiMemberDto> members = [];
        foreach (var id in rows.Select(m => m.UserId).Distinct())
        {
            if (await users.FindAsync(id, cancellationToken).ConfigureAwait(false) is { } info)
            {
                members.Add(new BiMemberDto(id, info.Name));
            }
        }

        return [.. members.OrderBy(m => m.Name, StringComparer.OrdinalIgnoreCase).ThenBy(m => m.Id)];
    }

    /// <summary>Whether a user is an active member of the company.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when they are.</returns>
    public Task<bool> IsMemberAsync(Guid userId, CancellationToken cancellationToken)
    {
        var tenantId = tenants.TenantId;
        return memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == userId && m.SuspendedAt == null, cancellationToken);
    }

    /// <summary>The names of some users.</summary>
    /// <param name="ids">The users.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The name per user that exists.</returns>
    public async Task<IReadOnlyDictionary<Guid, string>> NamesAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken)
    {
        var names = new Dictionary<Guid, string>();
        foreach (var id in ids.Distinct())
        {
            if (await users.FindAsync(id, cancellationToken).ConfigureAwait(false) is { } info)
            {
                names[id] = info.Name;
            }
        }

        return names;
    }

    /// <summary>A share wins over the visibility, which only ever grants viewing.</summary>
    /// <param name="record">The record.</param>
    /// <param name="permissions">The shares of the caller.</param>
    /// <returns>The level, or <see langword="null"/>.</returns>
    private static string? GrantedLevel(IBiShareable record, IReadOnlyDictionary<Guid, string> permissions)
    {
        var open = string.Equals(record.Visibility, BiVocabulary.Company, StringComparison.Ordinal) ? BiVocabulary.View : null;
        return permissions.TryGetValue(record.Id, out var permission) ? permission : open;
    }

    private async Task<string> ViewLevelAsync(IBiShareable record, string resourceType, CancellationToken cancellationToken)
    {
        var permissions = await PermissionsAsync(resourceType, [record.Id], cancellationToken).ConfigureAwait(false);
        return Level(record, permissions) ?? throw BiErrors.AccessDenied();
    }

    private async Task ControlAsync(IBiShareable record, CancellationToken cancellationToken)
    {
        if (record.OwnerId != UserId && !await IsManagerAsync(cancellationToken).ConfigureAwait(false))
        {
            throw BiErrors.AccessDenied();
        }
    }

    private Task<bool> IsManagerAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenants.TenantId;
        var userId = UserId;
        string[] managers = [TenantRoles.Owner, TenantRoles.Admin];
        return memberships.AnyAsync(
            m => m.TenantId == tenantId && m.UserId == userId && m.SuspendedAt == null && managers.Contains(m.Role),
            cancellationToken);
    }
}
