// <copyright file="SupplierDiscountMatrix.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierCatalogs;

/// <summary>A discount rule agreed with a supplier.</summary>
public sealed class SupplierDiscountMatrix : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplier id.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets the rule type.</summary>
    public string RuleType { get; set; } = CatalogVocabulary.RuleFamily;

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the discount1.</summary>
    public decimal Discount1 { get; set; }

    /// <summary>Gets or sets the discount2.</summary>
    public decimal Discount2 { get; set; }

    /// <summary>Gets or sets the discount3.</summary>
    public decimal Discount3 { get; set; }

    /// <summary>Gets or sets the net override price.</summary>
    public decimal? NetOverridePrice { get; set; }

    /// <summary>Gets or sets the multiplier override.</summary>
    public int? MultiplierOverride { get; set; }

    /// <summary>Gets or sets the valid from.</summary>
    public DateOnly? ValidFrom { get; set; }

    /// <summary>Gets or sets the valid until.</summary>
    public DateOnly? ValidUntil { get; set; }

    /// <summary>Gets or sets the source.</summary>
    public string Source { get; set; } = "manual";

    /// <summary>Gets or sets a value indicating whether is active.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
