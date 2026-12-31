// <copyright file="BiShare.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.BusinessIntelligence;

/// <summary>A dashboard or a saved query opened to one member of the company.</summary>
public sealed class BiShare : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the company (tenant) that owns the share.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the resource type.</summary>
    public string ResourceType { get; set; } = string.Empty;

    /// <summary>Gets or sets the resource.</summary>
    public Guid ResourceId { get; set; }

    /// <summary>Gets or sets the member the resource is shared with.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the permission.</summary>
    public string Permission { get; set; } = string.Empty;

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
