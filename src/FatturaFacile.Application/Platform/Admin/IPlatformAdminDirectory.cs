// <copyright file="IPlatformAdminDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Cross-tenant reads of the platform administration over the accounts and the invitations.
/// </summary>
public interface IPlatformAdminDirectory
{
    /// <summary>
    /// Searches the accounts by name or e-mail, ordered by name.
    /// </summary>
    /// <param name="search">The optional search text.</param>
    /// <param name="page">The one-based page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    public Task<GridPagedResult<AdminUserDto>> SearchUsersAsync(string? search, int page, int perPage, CancellationToken cancellationToken);

    /// <summary>
    /// Finds an account.
    /// </summary>
    /// <param name="userId">The user identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account, or <see langword="null"/>.</returns>
    public Task<AdminAccount?> FindUserAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Lists accounts by identifier.
    /// </summary>
    /// <param name="userIds">The identifiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accounts found.</returns>
    public Task<IReadOnlyList<AdminAccount>> ListUsersAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the identifiers of the accounts that verified their e-mail address, as a query to compose.
    /// </summary>
    /// <returns>The identifiers.</returns>
    public IQueryable<Guid> VerifiedUserIds();

    /// <summary>
    /// Counts the open, not expired invitations of a tenant.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="now">The current instant (UTC).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of pending invitations.</returns>
    public Task<int> CountPendingInvitationsAsync(Guid tenantId, DateTime now, CancellationToken cancellationToken);
}
