// <copyright file="InventoryAdjustmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Adjustments;

/// <summary>
/// A stock adjustment (the legacy "InventoryAdjustmentResource").
/// </summary>
/// <param name="Id">The adjustment.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="AdjustmentNumber">The adjustment number.</param>
/// <param name="Reason">The reason.</param>
/// <param name="Status">The status.</param>
/// <param name="NetValuationChange">The net valuation change.</param>
/// <param name="IsLocked">Whether the adjustment is locked while it waits for approval.</param>
/// <param name="CreatedBy">The user that created the adjustment.</param>
/// <param name="ApprovedBy">The user that approved the adjustment.</param>
/// <param name="ApprovedAt">When the adjustment was approved.</param>
/// <param name="JournalEntryId">The journal entry of the cost impact.</param>
/// <param name="GlPostedAt">When the cost impact was posted to the general ledger.</param>
/// <param name="DecisionReason">The reason sent with the approval or rejection.</param>
/// <param name="DecisionNotes">The notes sent with the approval or rejection.</param>
/// <param name="DelegatedToUserId">The user the decision was delegated to.</param>
/// <param name="Warehouse">The warehouse with its details, when loaded.</param>
/// <param name="CreatedAt">When the adjustment was created.</param>
public sealed record InventoryAdjustmentDto(
    Guid Id,
    Guid WarehouseId,
    string AdjustmentNumber,
    string Reason,
    string Status,
    decimal NetValuationChange,
    bool IsLocked,
    Guid? CreatedBy,
    Guid? ApprovedBy,
    DateTime? ApprovedAt,
    Guid? JournalEntryId,
    DateTime? GlPostedAt,
    string? DecisionReason,
    string? DecisionNotes,
    Guid? DelegatedToUserId,
    InventoryWarehouseDto? Warehouse,
    DateTime? CreatedAt)
{
    /// <summary>
    /// Maps an adjustment.
    /// </summary>
    /// <param name="adjustment">The adjustment.</param>
    /// <param name="warehouse">The warehouse, if loaded.</param>
    /// <returns>The DTO.</returns>
    public static InventoryAdjustmentDto From(InventoryAdjustment adjustment, Warehouse? warehouse)
    {
        ArgumentNullException.ThrowIfNull(adjustment);
        return new InventoryAdjustmentDto(
            adjustment.Id,
            adjustment.WarehouseId,
            adjustment.AdjustmentNumber,
            adjustment.Reason,
            adjustment.Status,
            adjustment.NetValuationChange,
            adjustment.IsLocked,
            adjustment.CreatedByUserId,
            adjustment.ApprovedBy,
            adjustment.ApprovedAt,
            adjustment.JournalEntryId,
            adjustment.GlPostedAt,
            adjustment.DecisionReason,
            adjustment.DecisionNotes,
            adjustment.DelegatedToUserId,
            warehouse is null ? null : InventoryWarehouseDto.From(warehouse),
            adjustment.CreatedAt);
    }
}
