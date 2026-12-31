// <copyright file="CustomFormLayout.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CustomFields;

/// <summary>The tabs, sections and field order of the custom fields form of an entity.</summary>
public sealed class CustomFormLayout : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the company (tenant) that owns the layout.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the entity of the form.</summary>
    public string EntityType { get; set; } = string.Empty;

    /// <summary>Gets or sets the layout as JSON.</summary>
    public string LayoutJson { get; set; } = string.Empty;

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
