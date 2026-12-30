// <copyright file="MigrationMappingTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DataMigration;

/// <summary>A saved column mapping of a tenant.</summary>
public sealed class MigrationMappingTemplate : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the source system code.</summary>
    public string SourceSystem { get; set; } = string.Empty;

    /// <summary>Gets or sets the target entity code.</summary>
    public string EntityType { get; set; } = string.Empty;

    /// <summary>Gets or sets the JSON object with the mapping of every field.</summary>
    public string ColumnMappingsJson { get; set; } = "{}";

    /// <summary>Gets or sets the JSON object with the value transformations.</summary>
    public string TransformationsJson { get; set; } = "{}";

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
