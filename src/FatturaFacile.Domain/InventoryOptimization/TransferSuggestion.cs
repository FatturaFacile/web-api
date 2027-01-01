// <copyright file="TransferSuggestion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The transfer suggestion.</summary>
public sealed class TransferSuggestion : OptimizationRecord
{
    /// <summary>Gets or sets the stock item id.</summary>
    public Guid StockItemId { get; set; }

    /// <summary>Gets or sets the item sku.</summary>
    public string ItemSku { get; set; } = string.Empty;

    /// <summary>Gets or sets the item name.</summary>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>Gets or sets the source warehouse id.</summary>
    public Guid SourceWarehouseId { get; set; }

    /// <summary>Gets or sets the destination warehouse id.</summary>
    public Guid DestinationWarehouseId { get; set; }

    /// <summary>Gets or sets the suggested qty.</summary>
    public decimal SuggestedQty { get; set; }

    /// <summary>Gets or sets the source available qty.</summary>
    public decimal SourceAvailableQty { get; set; }

    /// <summary>Gets or sets the source excess qty.</summary>
    public decimal SourceExcessQty { get; set; }

    /// <summary>Gets or sets the destination current qty.</summary>
    public decimal DestinationCurrentQty { get; set; }

    /// <summary>Gets or sets the destination rop.</summary>
    public decimal DestinationRop { get; set; }

    /// <summary>Gets or sets the estimated transfer cost.</summary>
    public decimal EstimatedTransferCost { get; set; }

    /// <summary>Gets or sets the estimated po savings.</summary>
    public decimal EstimatedPoSavings { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = OptimizationVocabulary.TransferPending;

    /// <summary>Gets or sets the calculation date.</summary>
    public DateOnly CalculationDate { get; set; }

    /// <summary>Gets or sets the generated transfer order id.</summary>
    public Guid? GeneratedTransferOrderId { get; set; }

    /// <summary>Gets or sets the generated transfer number.</summary>
    public string? GeneratedTransferNumber { get; set; }

    /// <summary>Gets or sets the approved by.</summary>
    public Guid? ApprovedBy { get; set; }

    /// <summary>Gets or sets the approved at.</summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>Gets or sets the rejected by.</summary>
    public Guid? RejectedBy { get; set; }

    /// <summary>Gets or sets the rejected at.</summary>
    public DateTime? RejectedAt { get; set; }

    /// <summary>Gets or sets the rejection reason.</summary>
    public string? RejectionReason { get; set; }
}
