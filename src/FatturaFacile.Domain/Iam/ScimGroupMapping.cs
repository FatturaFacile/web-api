// <copyright file="ScimGroupMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Iam;

/// <summary>
/// Maps a SCIM group of the identity provider to a tenant role (table "scim_group_mappings").
/// </summary>
public sealed class ScimGroupMapping : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ScimGroupMapping"/> class.
    /// </summary>
    /// <param name="groupName">The name of the group at the identity provider.</param>
    /// <param name="role">The tenant role.</param>
    public ScimGroupMapping(string groupName, string role)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(groupName);
        ArgumentException.ThrowIfNullOrWhiteSpace(role);
        GroupName = groupName.Trim();
        Role = role.Trim();
    }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the group name.
    /// </summary>
    public string GroupName { get; }

    /// <summary>
    /// Gets the tenant role.
    /// </summary>
    public string Role { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Changes the role of the mapping.
    /// </summary>
    /// <param name="role">The tenant role.</param>
    public void Remap(string role)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(role);
        Role = role.Trim();
    }
}
