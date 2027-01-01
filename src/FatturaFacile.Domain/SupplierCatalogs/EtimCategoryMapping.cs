// <copyright file="EtimCategoryMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierCatalogs;

/// <summary>Maps an ETIM class to a product category.</summary>
public sealed class EtimCategoryMapping : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the etim class code.</summary>
    public string EtimClassCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the etim version.</summary>
    public string? EtimVersion { get; set; }

    /// <summary>Gets or sets the product category id.</summary>
    public Guid ProductCategoryId { get; set; }

    /// <summary>Gets or sets a value indicating whether is active.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
