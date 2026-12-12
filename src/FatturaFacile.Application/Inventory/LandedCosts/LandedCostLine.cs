// <copyright file="LandedCostLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// One computed share of a landed cost on a cost layer (the legacy "LandedCostAllocationLine").
/// </summary>
/// <param name="ReceiptId">The goods receipt.</param>
/// <param name="CostLayerId">The cost layer.</param>
/// <param name="ItemId">The item.</param>
/// <param name="LotId">The lot.</param>
/// <param name="Method">The valuation method of the item.</param>
/// <param name="Basis">The basis of the share.</param>
/// <param name="Allocated">The share.</param>
/// <param name="ToInventory">The part that stays on the stock on hand.</param>
/// <param name="ToCogs">The part that belongs to goods already sold.</param>
/// <param name="ToVariance">The part that goes to the purchase price variance.</param>
/// <param name="LayerRemaining">The quantity the layer still holds.</param>
/// <param name="OnHand">The stock on hand of the item.</param>
public sealed record LandedCostLine(
    Guid ReceiptId,
    Guid CostLayerId,
    Guid ItemId,
    Guid? LotId,
    string Method,
    decimal Basis,
    decimal Allocated,
    decimal ToInventory,
    decimal ToCogs,
    decimal ToVariance,
    decimal LayerRemaining,
    decimal OnHand)
{
    /// <summary>
    /// Gets the shape of the share the API shows.
    /// </summary>
    /// <returns>The DTO.</returns>
    public LandedCostAllocationDto ToDto() => new(ReceiptId, ItemId, LotId, CostLayerId, Method, Basis, Allocated, ToInventory, ToCogs, ToVariance);
}
