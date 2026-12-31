// <copyright file="ResponsibilityCenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ResponsibilityCenters;

/// <summary>
/// A responsibility center (table "rc_responsibility_centers", Mod 226): a cost, revenue, profit or investment center with its
/// invested capital and internal transfer pricing rule. Its costs and revenues are the controlling ledger entries of the linked
/// cost center; it does not replace that cost center.
/// </summary>
public sealed class ResponsibilityCenter : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the parent center, or null for a root.</summary>
    public Guid? ParentId { get; set; }

    /// <summary>Gets or sets the company the center belongs to.</summary>
    public Guid? CompanyId { get; set; }

    /// <summary>Gets or sets the linked cost center of the controlling module.</summary>
    public Guid? AnalyticalCostCenterId { get; set; }

    /// <summary>Gets or sets the code, unique in the tenant.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the type: COST, REVENUE, PROFIT or INVESTMENT.</summary>
    public string CenterType { get; set; } = ResponsibilityCenterVocabulary.Cost;

    /// <summary>Gets or sets the user who manages the center.</summary>
    public Guid? ManagerUserId { get; set; }

    /// <summary>Gets or sets the name of the manager.</summary>
    public string? ManagerName { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "CHF";

    /// <summary>Gets or sets the invested capital.</summary>
    public decimal InvestedCapital { get; set; }

    /// <summary>Gets or sets the pricing rule of the internal transfers the center supplies.</summary>
    public string InternalTransferPricingRule { get; set; } = ResponsibilityCenterVocabulary.StandardCost;

    /// <summary>Gets or sets the mark-up of the cost plus rule, in percent.</summary>
    public decimal InternalMarkupPct { get; set; }

    /// <summary>Gets or sets a value indicating whether the center is in use.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the first day the center is valid.</summary>
    public DateOnly? ValidFrom { get; set; }

    /// <summary>Gets or sets the last day the center is valid.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
