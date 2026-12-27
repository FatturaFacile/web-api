// <copyright file="RolePermission.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// A permission granted to a custom role (table "role_permissions").
/// </summary>
public sealed class RolePermission : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RolePermission"/> class.
    /// </summary>
    /// <param name="roleId">The role.</param>
    /// <param name="permission">The permission key.</param>
    public RolePermission(Guid roleId, string permission)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(roleId, Guid.Empty);
        ArgumentException.ThrowIfNullOrWhiteSpace(permission);
        RoleId = roleId;
        Permission = permission.Trim();
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the role.
    /// </summary>
    public Guid RoleId { get; }

    /// <summary>
    /// Gets the permission key.
    /// </summary>
    public string Permission { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
