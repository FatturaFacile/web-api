// <copyright file="SupplierQualificationCriterion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>A criterion of the weighted qualification checklist of the company.</summary>
public sealed class SupplierQualificationCriterion : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique in the company.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the relative weight.</summary>
    public decimal Weight { get; set; }

    /// <summary>Gets or sets the highest score.</summary>
    public int MaxScore { get; set; }

    /// <summary>Gets or sets a value indicating whether it is part of new assessments.</summary>
    public bool IsActive { get; set; }

    /// <summary>Gets or sets the position in the checklist.</summary>
    public int SortOrder { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
