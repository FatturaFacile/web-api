// <copyright file="PlatformAdminDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Platform.Admin;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Identity;

/// <summary>
/// The platform administration reads over the Identity accounts and the invitations of every tenant.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class PlatformAdminDirectory(ApplicationDbContext context) : IPlatformAdminDirectory
{
    /// <inheritdoc/>
    public async Task<GridPagedResult<AdminUserDto>> SearchUsersAsync(string? search, int page, int perPage, CancellationToken cancellationToken)
    {
        var query = context.Users.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(u => u.Name.Contains(term) || (u.Email != null && u.Email.Contains(term)));
        }

        var total = await query.CountAsync(cancellationToken).ConfigureAwait(false);
        var rows = await query
            .OrderBy(u => u.Name)
            .ThenBy(u => u.Id)
            .Skip((page - 1) * perPage)
            .Take(perPage)
            .Select(u => new AdminUserDto { Id = u.Id, Name = u.Name, Email = u.Email ?? string.Empty, IsActive = u.IsActive })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        return new GridPagedResult<AdminUserDto>(rows, total, page, perPage);
    }

    /// <inheritdoc/>
    public async Task<AdminAccount?> FindUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        var rows = await ListUsersAsync([userId], cancellationToken).ConfigureAwait(false);
        return rows.Count == 0 ? null : rows[0];
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<AdminAccount>> ListUsersAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(userIds);
        return ReadUsersAsync(userIds, cancellationToken);
    }

    /// <inheritdoc/>
    public IQueryable<Guid> VerifiedUserIds() => context.Users.Where(u => u.EmailConfirmed).Select(u => u.Id);

    /// <inheritdoc/>
    public Task<int> CountPendingInvitationsAsync(Guid tenantId, DateTime now, CancellationToken cancellationToken) =>
        context.TenantInvitations
            .IgnoreQueryFilters()
            .Where(i => i.DeletedAt == null && i.TenantId == tenantId && i.Status == TenantInvitation.Pending && i.ExpiresAt > now)
            .CountAsync(cancellationToken);

    private async Task<IReadOnlyList<AdminAccount>> ReadUsersAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken)
    {
        var users = await context.Users
            .AsNoTracking()
            .Where(u => userIds.Contains(u.Id))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        return
        [
            .. users.Select(u => new AdminAccount(
                u.Id,
                u.Name,
                u.Email ?? string.Empty,
                u.IsActive,
                u.EmailConfirmed ? u.UpdatedAt ?? u.CreatedAt ?? DateTime.UnixEpoch : null,
                u.Locale)),
        ];
    }
}
