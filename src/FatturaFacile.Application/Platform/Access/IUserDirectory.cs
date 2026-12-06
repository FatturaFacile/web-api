// <copyright file="IUserDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Access;

/// <summary>
/// Reads and updates the account data kept by the identity store.
/// </summary>
public interface IUserDirectory
{
    /// <summary>
    /// Finds a user.
    /// </summary>
    /// <param name="userId">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account data, or <see langword="null"/>.</returns>
    public Task<UserInfo?> FindAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Records the tenant a user switched to; the change is saved with the unit of work.
    /// </summary>
    /// <param name="userId">The user.</param>
    /// <param name="tenantId">The tenant, or <see langword="null"/> to clear the preference.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the change is tracked.</returns>
    public Task SetPreferredTenantAsync(Guid userId, Guid? tenantId, CancellationToken cancellationToken);
}
