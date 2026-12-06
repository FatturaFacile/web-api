// <copyright file="MfaDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Policies;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Iam;

/// <summary>
/// Reads the accounts of the Identity user table for the MFA report and the delegations.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class MfaDirectory(ApplicationDbContext context) : IMfaDirectory
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<MfaAccount>> ListAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(userIds);
        return ListCoreAsync(userIds, cancellationToken);
    }

    private async Task<IReadOnlyList<MfaAccount>> ListCoreAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken)
    {
        var rows = await context.Users
            .AsNoTracking()
            .Where(u => userIds.Contains(u.Id))
            .Select(u => new { u.Id, u.Name, u.Email, u.IsActive, u.IsPlatformAdmin, u.TwoFactorEnabled, u.TwoFactorConfirmedAt })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        return
        [
            .. rows.Select(u => new MfaAccount(u.Id, u.Name, u.Email ?? string.Empty, u.IsActive, u.IsPlatformAdmin, u.TwoFactorEnabled, u.TwoFactorConfirmedAt)),
        ];
    }
}
