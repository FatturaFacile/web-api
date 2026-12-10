// <copyright file="MobileSyncAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Enums;

namespace FatturaFacile.Application.Mobile.Sync;

/// <summary>
/// Decides which entities of the offline sync the signed-in user may read (Laravel "OfflineSyncService::isAllowed").
/// </summary>
/// <param name="gate">The module access gate.</param>
/// <param name="user">The signed-in user.</param>
/// <param name="tenant">The current company.</param>
public sealed class MobileSyncAccess(IModuleAccessGate gate, ICurrentUserService user, ITenantProvider tenant)
{
    /// <summary>Determines whether the user may sync an entity.</summary>
    /// <param name="entry">The entity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the user may read it.</returns>
    public Task<bool> AllowsAsync(MobileSyncEntry entry, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return entry.Module is null
            ? Task.FromResult(true)
            : gate.AllowsAsync(user.UserId, tenant.TenantId, entry.Module, ModuleAccessLevel.Read, cancellationToken);
    }
}
