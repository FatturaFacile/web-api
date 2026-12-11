// <copyright file="PutawayContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Putaway;

/// <summary>
/// What a putaway suggestion knows about the incoming stock besides the item and the quantity.
/// </summary>
/// <param name="LotId">The lot of the stock.</param>
/// <param name="TemperatureControl">The temperature control the stock needs: "ambient", "chilled", "frozen" or "hazmat".</param>
/// <param name="PackagingUnit">The packaging unit of the stock: "pallet", "box" or "unit".</param>
/// <param name="AbcClass">The ABC class of the item; the class of the item itself when not given.</param>
public sealed record PutawayContext(Guid? LotId, string? TemperatureControl, string? PackagingUnit, string? AbcClass)
{
    /// <summary>
    /// Gets a context without any detail.
    /// </summary>
    public static PutawayContext Empty { get; } = new(LotId: null, TemperatureControl: null, PackagingUnit: null, AbcClass: null);
}
