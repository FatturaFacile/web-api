// <copyright file="BiCalculatedMeasure.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.BusinessIntelligence;

/// <summary>A formula over the base measures of a dataset, defined by the company.</summary>
public sealed class BiCalculatedMeasure : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the company (tenant) that owns the measure.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the dataset key.</summary>
    public string Dataset { get; set; } = string.Empty;

    /// <summary>Gets or sets the measure key, unique per dataset.</summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>Gets or sets the label.</summary>
    public string Label { get; set; } = string.Empty;

    /// <summary>Gets or sets the formula.</summary>
    public string Formula { get; set; } = string.Empty;

    /// <summary>Gets or sets the unit.</summary>
    public string Unit { get; set; } = string.Empty;

    /// <summary>Gets or sets the number of decimals.</summary>
    public int Scale { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
