// <copyright file="InventoryCountAdjustmentRefDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// The link of a count to the adjustment that carries its differences.
/// </summary>
/// <param name="Id">The adjustment.</param>
/// <param name="AdjustmentNumber">The adjustment number.</param>
/// <param name="Status">The status.</param>
/// <param name="NetValuationChange">The net change in value ("0.00").</param>
/// <param name="JournalEntryId">The journal entry of the cost impact.</param>
/// <param name="GlPostedAt">When the cost impact was posted.</param>
public sealed record InventoryCountAdjustmentRefDto(Guid Id, string AdjustmentNumber, string Status, string NetValuationChange, Guid? JournalEntryId, DateTime? GlPostedAt)
{
    /// <summary>
    /// Maps an adjustment.
    /// </summary>
    /// <param name="adjustment">The adjustment.</param>
    /// <returns>The DTO.</returns>
    public static InventoryCountAdjustmentRefDto From(InventoryAdjustment adjustment)
    {
        ArgumentNullException.ThrowIfNull(adjustment);
        return new InventoryCountAdjustmentRefDto(
            adjustment.Id,
            adjustment.AdjustmentNumber,
            adjustment.Status,
            adjustment.NetValuationChange.ToString("0.00", CultureInfo.InvariantCulture),
            adjustment.JournalEntryId,
            adjustment.GlPostedAt);
    }
}
