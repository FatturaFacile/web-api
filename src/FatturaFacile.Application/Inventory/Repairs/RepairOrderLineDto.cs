// <copyright file="RepairOrderLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// A spare part used on a repair.
/// </summary>
/// <param name="Id">The line.</param>
/// <param name="RepairOrderId">The repair.</param>
/// <param name="StockItemId">The spare part.</param>
/// <param name="LotId">The lot the part came from.</param>
/// <param name="Quantity">The quantity used.</param>
/// <param name="UnitCost">The unit cost.</param>
/// <param name="LineTotal">The cost of the line.</param>
/// <param name="StockMovementId">The stock movement of the part.</param>
/// <param name="CreatedAt">When the line was created.</param>
public sealed record RepairOrderLineDto(
    Guid Id,
    Guid RepairOrderId,
    Guid StockItemId,
    Guid? LotId,
    decimal Quantity,
    decimal UnitCost,
    decimal LineTotal,
    Guid? StockMovementId,
    DateTime? CreatedAt)
{
    /// <summary>
    /// Maps a line.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <returns>The DTO.</returns>
    public static RepairOrderLineDto From(RepairOrderLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new RepairOrderLineDto(line.Id, line.RepairOrderId, line.StockItemId, line.LotId, line.Quantity, line.UnitCost, line.LineTotal, line.StockMovementId, line.CreatedAt);
    }
}
