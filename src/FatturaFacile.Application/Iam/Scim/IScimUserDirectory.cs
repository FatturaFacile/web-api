// <copyright file="IScimUserDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// The accounts and tenant memberships the SCIM protocol provisions. Changes are tracked by the unit of work: the
/// caller saves them.
/// </summary>
public interface IScimUserDirectory
{
    /// <summary>
    /// Lists the members of a tenant ordered by user name.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="userName">Only the member with this user name or e-mail address (case-insensitive), when set.</param>
    /// <param name="startIndex">The 1-based index of the first member.</param>
    /// <param name="count">The maximum number of members.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    public Task<ScimUserPage> ListAsync(Guid tenantId, string? userName, int startIndex, int count, CancellationToken cancellationToken);

    /// <summary>
    /// Finds a member of a tenant.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="id">The account identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The member, or <see langword="null"/> when the account is not a member of the tenant.</returns>
    public Task<ScimUserResource?> FindAsync(Guid tenantId, Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Creates an account and its membership, or adds the membership of an existing account.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="draft">The attributes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The member, or <see langword="null"/> when the account already is a member of the tenant.</returns>
    public Task<ScimUserResource?> CreateAsync(Guid tenantId, ScimUserDraft draft, CancellationToken cancellationToken);

    /// <summary>
    /// Replaces the attributes of a member; setting Active to false suspends the membership.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="id">The account identifier.</param>
    /// <param name="draft">The attributes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The member, or <see langword="null"/> when the account is not a member of the tenant.</returns>
    public Task<ScimUserResource?> ReplaceAsync(Guid tenantId, Guid id, ScimUserDraft draft, CancellationToken cancellationToken);

    /// <summary>
    /// Removes the membership of an account (the account itself is kept).
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="id">The account identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when a membership was removed.</returns>
    public Task<bool> RemoveAsync(Guid tenantId, Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Changes the role of a member.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="id">The account identifier.</param>
    /// <param name="role">The provisionable role.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the account is a member of the tenant.</returns>
    public Task<bool> SetRoleAsync(Guid tenantId, Guid id, string role, CancellationToken cancellationToken);

    /// <summary>
    /// Lists the members holding a role.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="role">The role.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The members.</returns>
    public Task<IReadOnlyList<ScimUserResource>> ListByRoleAsync(Guid tenantId, string role, CancellationToken cancellationToken);
}
