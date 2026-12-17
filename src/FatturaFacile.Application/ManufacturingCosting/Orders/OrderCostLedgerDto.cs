// <copyright file="OrderCostLedgerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>The cost ledger of a production order.</summary>
public sealed record OrderCostLedgerDto
{
    /// <summary>Gets the ledger.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the order.</summary>
    public Guid ProductionOrderId { get; init; }

    /// <summary>Gets the order number.</summary>
    public string OrderNumber { get; init; } = string.Empty;

    /// <summary>Gets the current order status.</summary>
    public string? OrderStatus { get; init; }

    /// <summary>Gets the item code.</summary>
    public string ItemCode { get; init; } = string.Empty;

    /// <summary>Gets the item name.</summary>
    public string ItemName { get; init; } = string.Empty;

    /// <summary>Gets the standard cost version.</summary>
    public Guid? StandardCostRollupVersionId { get; init; }

    /// <summary>Gets the valuation method.</summary>
    public string ValuationMethod { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string CurrencyCode { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether postings reach the general ledger.</summary>
    public bool PostToGl { get; init; }

    /// <summary>Gets the settlement moment.</summary>
    public DateTime? SettledAt { get; init; }

    /// <summary>Gets the user who settled.</summary>
    public Guid? SettledBy { get; init; }

    /// <summary>Gets the settlement journal entry.</summary>
    public Guid? SettlementJournalEntryId { get; init; }

    /// <summary>Gets the planned material cost.</summary>
    public decimal PlannedMaterialCost { get; init; }

    /// <summary>Gets the actual material cost.</summary>
    public decimal ActualMaterialCost { get; init; }

    /// <summary>Gets the planned labor cost.</summary>
    public decimal PlannedLaborCost { get; init; }

    /// <summary>Gets the actual labor cost.</summary>
    public decimal ActualLaborCost { get; init; }

    /// <summary>Gets the planned machine cost.</summary>
    public decimal PlannedMachineCost { get; init; }

    /// <summary>Gets the actual machine cost.</summary>
    public decimal ActualMachineCost { get; init; }

    /// <summary>Gets the planned subcontracting cost.</summary>
    public decimal PlannedSubcontractingCost { get; init; }

    /// <summary>Gets the actual subcontracting cost.</summary>
    public decimal ActualSubcontractingCost { get; init; }

    /// <summary>Gets the planned overhead cost.</summary>
    public decimal PlannedOverheadCost { get; init; }

    /// <summary>Gets the applied overhead cost.</summary>
    public decimal AppliedOverheadCost { get; init; }

    /// <summary>Gets the co product allocated cost.</summary>
    public decimal CoProductAllocatedCost { get; init; }

    /// <summary>Gets the by product scrap credit.</summary>
    public decimal ByProductScrapCredit { get; init; }

    /// <summary>Gets the current wip balance.</summary>
    public decimal CurrentWipBalance { get; init; }

    /// <summary>Gets the settled finished goods value.</summary>
    public decimal SettledFinishedGoodsValue { get; init; }

    /// <summary>Gets the total variance amount.</summary>
    public decimal TotalVarianceAmount { get; init; }

    /// <summary>Gets the planned labor minutes.</summary>
    public decimal PlannedLaborMinutes { get; init; }

    /// <summary>Gets the actual labor minutes.</summary>
    public decimal ActualLaborMinutes { get; init; }

    /// <summary>Gets the planned machine minutes.</summary>
    public decimal PlannedMachineMinutes { get; init; }

    /// <summary>Gets the actual machine minutes.</summary>
    public decimal ActualMachineMinutes { get; init; }

    /// <summary>Gets the actual unit cost.</summary>
    public decimal ActualUnitCost { get; init; }

    /// <summary>Gets the standard unit cost.</summary>
    public decimal StandardUnitCost { get; init; }

    /// <summary>Gets the target quantity.</summary>
    public decimal TargetQuantity { get; init; }

    /// <summary>Gets the completed quantity.</summary>
    public decimal CompletedQuantity { get; init; }

    /// <summary>Gets the scrapped quantity.</summary>
    public decimal ScrappedQuantity { get; init; }
}
