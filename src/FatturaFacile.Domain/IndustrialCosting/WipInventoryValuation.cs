// <copyright file="WipInventoryValuation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.IndustrialCosting;

/// <summary>A line of the valuation of work in process and finished goods.</summary>
public sealed class WipInventoryValuation : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the year.</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets the month.</summary>
    public int PeriodMonth { get; set; }

    /// <summary>Gets or sets the accounting standard.</summary>
    public string AccountingStandard { get; set; } = AccountingStandards.SwissBabFer;

    /// <summary>Gets or sets the warehouse.</summary>
    public Guid? WarehouseId { get; set; }

    /// <summary>Gets or sets the product.</summary>
    public Guid? ProductId { get; set; }

    /// <summary>Gets or sets the label of the item.</summary>
    public string? ProductLabel { get; set; }

    /// <summary>Gets or sets the kind of item.</summary>
    public string ItemType { get; set; } = WipItemTypes.WorkInProcess;

    /// <summary>Gets or sets the quantity.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the degree of completion.</summary>
    public decimal CompletionPercentage { get; set; }

    /// <summary>Gets or sets the direct cost.</summary>
    public decimal DirectCostComponent { get; set; }

    /// <summary>Gets or sets the capitalized overhead.</summary>
    public decimal IndirectIndustrialOverheadComponent { get; set; }

    /// <summary>Gets or sets the idle capacity cost left out.</summary>
    public decimal ExcludedSubActivityCost { get; set; }

    /// <summary>Gets or sets the administrative and commercial cost left out.</summary>
    public decimal ExcludedAdminCommercialCost { get; set; }

    /// <summary>Gets or sets the value per unit.</summary>
    public decimal UnitValuation { get; set; }

    /// <summary>Gets or sets the value of the line.</summary>
    public decimal TotalValuation { get; set; }

    /// <summary>Gets or sets when the line was exported.</summary>
    public DateTime? ExportedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
