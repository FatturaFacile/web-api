// <copyright file="MemberDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Settings.TenantUsers;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Identity;

/// <summary>
/// Reads the account data of tenant members from the Identity store.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class MemberDirectory(ApplicationDbContext context) : IMemberDirectory
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<MemberAccount>> ListAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(userIds);
        return ReadAsync(userIds, cancellationToken);
    }

    private async Task<IReadOnlyList<MemberAccount>> ReadAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken)
    {
        var users = await context.Users
            .AsNoTracking()
            .Where(u => userIds.Contains(u.Id))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return
        [
            .. users.Select(u => new MemberAccount(
                u.Id,
                u.Name,
                u.Email ?? string.Empty,
                u.IsActive,
                u.LockoutEnd?.UtcDateTime,
                u.AccessFailedCount,
                u.CreatedAt)),
        ];
    }
}
