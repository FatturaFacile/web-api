// <copyright file="CrmPricingRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>A discount that applies from a minimum quantity, optionally to partners of a tier, within a validity window.</summary>
public sealed class CrmPricingRule : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the kind.</summary>
    public string RuleType { get; set; } = CrmPricingRuleTypes.VolumeDiscount;

    /// <summary>Gets or sets the minimum quantity.</summary>
    public decimal MinQuantity { get; set; }

    /// <summary>Gets or sets the partner tier the rule is reserved to.</summary>
    public string? PartnerTierCode { get; set; }

    /// <summary>Gets or sets the discount percentage.</summary>
    public decimal DiscountPercent { get; set; }

    /// <summary>Gets or sets the priority; the lower number wins between equal discounts.</summary>
    public int Priority { get; set; } = 100;

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly? ValidFrom { get; set; }

    /// <summary>Gets or sets the last day of validity.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <summary>Gets or sets a value indicating whether the rule applies.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
