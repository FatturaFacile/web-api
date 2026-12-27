// <copyright file="RoleAbacRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// An attribute-based restriction of a permission of a custom role (table "role_abac_rules").
/// </summary>
public sealed class RoleAbacRule : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RoleAbacRule"/> class.
    /// </summary>
    /// <param name="roleId">The role.</param>
    /// <param name="permission">The permission key.</param>
    /// <param name="effect">The effect.</param>
    /// <param name="conditionsJson">The conditions as a JSON array.</param>
    public RoleAbacRule(Guid roleId, string permission, string effect, string conditionsJson)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(roleId, Guid.Empty);
        ArgumentException.ThrowIfNullOrWhiteSpace(permission);
        ArgumentException.ThrowIfNullOrWhiteSpace(effect);
        ArgumentException.ThrowIfNullOrWhiteSpace(conditionsJson);
        RoleId = roleId;
        Permission = permission.Trim();
        Effect = effect;
        ConditionsJson = conditionsJson;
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

    /// <summary>
    /// Gets the effect, "allow" or "deny".
    /// </summary>
    public string Effect { get; }

    /// <summary>
    /// Gets the conditions as a JSON array.
    /// </summary>
    public string ConditionsJson { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
