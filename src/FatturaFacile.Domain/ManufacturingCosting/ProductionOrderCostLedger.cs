// <copyright file="ProductionOrderCostLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ManufacturingCosting;

/// <summary>The cost ledger of a production order: planned against actual cost per bucket and the work in progress balance.</summary>
public sealed class ProductionOrderCostLedger : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public int LockVersion { get; }

    /// <summary>Gets or sets the production order.</summary>
    public Guid ProductionOrderId { get; set; }

    /// <summary>Gets or sets the order number at opening.</summary>
    public string OrderNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the code of the produced item at opening.</summary>
    public string ItemCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the name of the produced item at opening.</summary>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>Gets or sets the produced item.</summary>
    public Guid ItemId { get; set; }

    /// <summary>Gets or sets the standard cost version in force at opening.</summary>
    public Guid? StandardCostRollupVersionId { get; set; }

    /// <summary>Gets or sets the valuation method of the finished goods.</summary>
    public string ValuationMethod { get; set; } = "standard_cost";

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = "open";

    /// <summary>Gets or sets the currency.</summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the planned material cost.</summary>
    public decimal PlannedMaterialCost { get; set; }

    /// <summary>Gets or sets the actual material cost.</summary>
    public decimal ActualMaterialCost { get; set; }

    /// <summary>Gets or sets the planned labor cost.</summary>
    public decimal PlannedLaborCost { get; set; }

    /// <summary>Gets or sets the actual labor cost.</summary>
    public decimal ActualLaborCost { get; set; }

    /// <summary>Gets or sets the planned machine cost.</summary>
    public decimal PlannedMachineCost { get; set; }

    /// <summary>Gets or sets the actual machine cost.</summary>
    public decimal ActualMachineCost { get; set; }

    /// <summary>Gets or sets the planned subcontracting cost.</summary>
    public decimal PlannedSubcontractingCost { get; set; }

    /// <summary>Gets or sets the actual subcontracting cost.</summary>
    public decimal ActualSubcontractingCost { get; set; }

    /// <summary>Gets or sets the planned overhead.</summary>
    public decimal PlannedOverheadCost { get; set; }

    /// <summary>Gets or sets the applied overhead.</summary>
    public decimal AppliedOverheadCost { get; set; }

    /// <summary>Gets or sets the cost allocated to co-products.</summary>
    public decimal CoProductAllocatedCost { get; set; }

    /// <summary>Gets or sets the credit of by-products and scrap.</summary>
    public decimal ByProductScrapCredit { get; set; }

    /// <summary>Gets or sets the work in progress balance.</summary>
    public decimal CurrentWipBalance { get; set; }

    /// <summary>Gets or sets the settled value of the finished goods.</summary>
    public decimal SettledFinishedGoodsValue { get; set; }

    /// <summary>Gets or sets the total variance.</summary>
    public decimal TotalVarianceAmount { get; set; }

    /// <summary>Gets or sets the planned labor minutes.</summary>
    public decimal PlannedLaborMinutes { get; set; }

    /// <summary>Gets or sets the actual labor minutes.</summary>
    public decimal ActualLaborMinutes { get; set; }

    /// <summary>Gets or sets the planned machine minutes.</summary>
    public decimal PlannedMachineMinutes { get; set; }

    /// <summary>Gets or sets the actual machine minutes.</summary>
    public decimal ActualMachineMinutes { get; set; }

    /// <summary>Gets or sets the actual unit cost.</summary>
    public decimal ActualUnitCost { get; set; }

    /// <summary>Gets or sets the standard unit cost.</summary>
    public decimal StandardUnitCost { get; set; }

    /// <summary>Gets or sets the target quantity.</summary>
    public decimal TargetQuantity { get; set; }

    /// <summary>Gets or sets the completed quantity.</summary>
    public decimal CompletedQuantity { get; set; }

    /// <summary>Gets or sets the scrapped quantity.</summary>
    public decimal ScrappedQuantity { get; set; }

    /// <summary>Gets or sets a value indicating whether the postings reach the general ledger.</summary>
    public bool PostToGl { get; set; } = true;

    /// <summary>Gets or sets the settlement moment.</summary>
    public DateTime? SettledAt { get; set; }

    /// <summary>Gets or sets the user who settled.</summary>
    public Guid? SettledBy { get; set; }

    /// <summary>Gets or sets the settlement journal entry.</summary>
    public Guid? SettlementJournalEntryId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
