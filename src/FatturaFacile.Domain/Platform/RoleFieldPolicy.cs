// <copyright file="RoleFieldPolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// The visibility of a sensitive field for a custom role (table "role_field_policies").
/// </summary>
public sealed class RoleFieldPolicy : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RoleFieldPolicy"/> class.
    /// </summary>
    /// <param name="roleId">The role.</param>
    /// <param name="resource">The resource.</param>
    /// <param name="field">The field.</param>
    /// <param name="visibility">The visibility.</param>
    /// <param name="kind">The kind of value.</param>
    public RoleFieldPolicy(Guid roleId, string resource, string field, string visibility, string kind)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(roleId, Guid.Empty);
        ArgumentException.ThrowIfNullOrWhiteSpace(resource);
        ArgumentException.ThrowIfNullOrWhiteSpace(field);
        ArgumentException.ThrowIfNullOrWhiteSpace(visibility);
        ArgumentException.ThrowIfNullOrWhiteSpace(kind);
        RoleId = roleId;
        Resource = resource.Trim();
        Field = field.Trim();
        Visibility = visibility;
        Kind = kind;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the role.
    /// </summary>
    public Guid RoleId { get; }

    /// <summary>
    /// Gets the resource.
    /// </summary>
    public string Resource { get; }

    /// <summary>
    /// Gets the field.
    /// </summary>
    public string Field { get; }

    /// <summary>
    /// Gets the visibility.
    /// </summary>
    public string Visibility { get; }

    /// <summary>
    /// Gets the kind of value.
    /// </summary>
    public string Kind { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
