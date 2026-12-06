// <copyright file="UserDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Identity;

/// <summary>
/// <see cref="IUserDirectory"/> over the Identity "users" table.
/// </summary>
/// <param name="context">The context.</param>
public sealed class UserDirectory(ApplicationDbContext context) : IUserDirectory
{
    /// <inheritdoc/>
    public Task<UserInfo?> FindAsync(Guid userId, CancellationToken cancellationToken) =>
        context.Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new UserInfo
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email ?? string.Empty,
                Phone = u.PhoneNumber,
                Locale = u.Locale,
                IsActive = u.IsActive,
                IsPlatformAdmin = u.IsPlatformAdmin,
                PreferredTenantId = u.ActiveTenantId,
            })
            .FirstOrDefaultAsync(cancellationToken);

    /// <inheritdoc/>
    public async Task SetPreferredTenantAsync(Guid userId, Guid? tenantId, CancellationToken cancellationToken)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken).ConfigureAwait(false);
        user?.ActiveTenantId = tenantId;
    }
}
