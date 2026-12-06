// <copyright file="TenantMembership.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// The membership of a user in a tenant (pivot table "tenant_user"): the role and the granular permissions of the
/// hybrid RBAC model.
/// </summary>
/// <remarks>
/// Memberships are deliberately not filtered by the tenant query filter: the profile lists every tenant of the user.
/// A suspended membership (SCIM) does not grant access.
/// </remarks>
public sealed class TenantMembership : BaseEnterpriseEntity
{
    private readonly List<string> _permissions = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="TenantMembership"/> class.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="userId">The user.</param>
    /// <param name="role">The role key, "member" by default.</param>
    public TenantMembership(Guid tenantId, Guid userId, string role = TenantRoles.Member)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("The tenant is required.", nameof(tenantId));
        }

        if (userId == Guid.Empty)
        {
            throw new ArgumentException("The user is required.", nameof(userId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(role);
        TenantId = tenantId;
        UserId = userId;
        Role = role.Trim();
    }

    /// <summary>
    /// Gets the tenant.
    /// </summary>
    public Guid TenantId { get; }

    /// <summary>
    /// Gets the user.
    /// </summary>
    public Guid UserId { get; }

    /// <summary>
    /// Gets the role key.
    /// </summary>
    public string Role { get; private set; }

    /// <summary>
    /// Gets the granular permissions, for example "*", "crm.read", "gl.*" or "deny:payroll".
    /// </summary>
    public IReadOnlyList<string> Permissions => _permissions.AsReadOnly();

    /// <summary>
    /// Gets the UTC instant the membership was suspended, or <see langword="null"/> while it is active.
    /// </summary>
    public DateTime? SuspendedAt { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the membership is suspended.
    /// </summary>
    public bool IsSuspended => SuspendedAt is not null;

    /// <summary>
    /// Gets a value indicating whether the member is the owner of the tenant.
    /// </summary>
    public bool IsOwner => string.Equals(Role, TenantRoles.Owner, StringComparison.Ordinal);

    /// <summary>
    /// Changes the role.
    /// </summary>
    /// <param name="role">The role key.</param>
    public void ChangeRole(string role)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(role);
        Role = role.Trim();
    }

    /// <summary>
    /// Grants a permission; granting an existing permission does nothing.
    /// </summary>
    /// <param name="permission">The permission token.</param>
    public void Grant(string permission)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(permission);
        var token = permission.Trim();
        if (!_permissions.Contains(token, StringComparer.Ordinal))
        {
            _permissions.Add(token);
        }
    }

    /// <summary>
    /// Revokes a permission; revoking a missing permission does nothing.
    /// </summary>
    /// <param name="permission">The permission token.</param>
    public void Revoke(string permission)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(permission);
        _ = _permissions.RemoveAll(p => string.Equals(p, permission.Trim(), StringComparison.Ordinal));
    }

    /// <summary>
    /// Replaces every permission.
    /// </summary>
    /// <param name="permissions">The new permission tokens.</param>
    public void ReplacePermissions(IEnumerable<string> permissions)
    {
        ArgumentNullException.ThrowIfNull(permissions);
        _permissions.Clear();
        foreach (var permission in permissions)
        {
            Grant(permission);
        }
    }

    /// <summary>
    /// Suspends the membership.
    /// </summary>
    /// <param name="at">The UTC suspension instant.</param>
    public void Suspend(DateTime at) => SuspendedAt = at;

    /// <summary>
    /// Reactivates a suspended membership.
    /// </summary>
    public void Reactivate() => SuspendedAt = null;
}
