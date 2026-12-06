// <copyright file="Role.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// A role of the RBAC catalog (table "roles"): system roles are global, custom roles belong to a tenant.
/// </summary>
public sealed class Role : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Role"/> class.
    /// </summary>
    /// <param name="key">The role key, for example "accountant".</param>
    /// <param name="name">The display name.</param>
    /// <param name="isSystem">Whether the role is a built-in system role.</param>
    public Role(string key, string name, bool isSystem = false)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Key = key.Trim().ToLowerInvariant();
        Name = name.Trim();
        IsSystem = isSystem;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the role key.
    /// </summary>
    public string Key { get; }

    /// <summary>
    /// Gets the display name.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Gets the description, when any.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the role is a built-in system role.
    /// </summary>
    public bool IsSystem { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Describes the role.
    /// </summary>
    /// <param name="name">The display name.</param>
    /// <param name="description">The description.</param>
    public void Describe(string name, string? description)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }
}
