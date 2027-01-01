// <copyright file="PurchaseDraftExecution.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The purchase draft execution.</summary>
public sealed class PurchaseDraftExecution : OptimizationRecord
{
    /// <summary>Gets or sets the safety stock calculation id.</summary>
    public Guid SafetyStockCalculationId { get; set; }

    /// <summary>Gets or sets the stock item id.</summary>
    public Guid StockItemId { get; set; }

    /// <summary>Gets or sets the item sku.</summary>
    public string ItemSku { get; set; } = string.Empty;

    /// <summary>Gets or sets the item name.</summary>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>Gets or sets the warehouse id.</summary>
    public Guid WarehouseId { get; set; }

    /// <summary>Gets or sets the quantity.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the estimated unit price.</summary>
    public decimal EstimatedUnitPrice { get; set; }

    /// <summary>Gets or sets the purchase requisition id.</summary>
    public Guid PurchaseRequisitionId { get; set; }

    /// <summary>Gets or sets the purchase requisition number.</summary>
    public string PurchaseRequisitionNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the executed by.</summary>
    public Guid? ExecutedBy { get; set; }
}
