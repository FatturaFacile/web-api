// <copyright file="SupplierDocumentRequirement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>A document a supplier must or may provide.</summary>
public sealed class SupplierDocumentRequirement : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique per tenant.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the IT or CH, or every country.</summary>
    public string? Country { get; set; }

    /// <summary>Gets or sets a value indicating whether approval needs it.</summary>
    public bool IsMandatory { get; set; }

    /// <summary>Gets or sets a value indicating whether an expiry date is needed.</summary>
    public bool RequiresExpiry { get; set; }

    /// <summary>Gets or sets the usual validity.</summary>
    public int? ValidityDays { get; set; }

    /// <summary>Gets or sets the days before expiry to alert.</summary>
    public int AlertDays { get; set; }

    /// <summary>Gets or sets a value indicating whether it applies.</summary>
    public bool IsActive { get; set; }

    /// <summary>Gets or sets the position.</summary>
    public int SortOrder { get; set; }

    /// <summary>Gets or sets the criticality.</summary>
    public string Criticality { get; set; } = string.Empty;

    /// <summary>Gets or sets the supplier category.</summary>
    public Guid? SupplierCategoryId { get; set; }

    /// <summary>Gets or sets the legal reference.</summary>
    public string? LegalReference { get; set; }

    /// <summary>Gets or sets the issuing authority.</summary>
    public string? IssuingAuthority { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
