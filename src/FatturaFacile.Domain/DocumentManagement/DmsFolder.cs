// <copyright file="DmsFolder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DocumentManagement;

/// <summary>A folder of the document manager; a folder may be limited to some roles, and so are the folders under it.</summary>
public sealed class DmsFolder : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the parent folder.</summary>
    public Guid? ParentId { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the JSON list of the roles allowed in the folder; an empty list opens it to every role.</summary>
    public string AccessRolesJson { get; set; } = "[]";

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
