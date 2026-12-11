// <copyright file="StockItemQuantDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Items;

/// <summary>
/// The stock of an item in one bin (the legacy "StockQuantResource").
/// </summary>
/// <param name="Id">The quant.</param>
/// <param name="WarehouseBinId">The bin.</param>
/// <param name="LotId">The lot, if the stock is tracked by lot.</param>
/// <param name="QuantityOnHand">The quantity on hand.</param>
/// <param name="QuantityReserved">The quantity reserved.</param>
/// <param name="QuantityAvailable">The quantity available (on hand less reserved).</param>
public sealed record StockItemQuantDto(Guid Id, Guid WarehouseBinId, Guid? LotId, decimal QuantityOnHand, decimal QuantityReserved, decimal QuantityAvailable)
{
    /// <summary>
    /// Maps a quant.
    /// </summary>
    /// <param name="quant">The quant.</param>
    /// <returns>The DTO.</returns>
    public static StockItemQuantDto From(StockQuant quant)
    {
        ArgumentNullException.ThrowIfNull(quant);
        return new StockItemQuantDto(quant.Id, quant.WarehouseBinId, quant.LotId, quant.QuantityOnHand, quant.QuantityReserved, quant.QuantityAvailable);
    }
}
