// <copyright file="TrackingRequirements.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.GoodsReceiving.Common;

/// <summary>
/// What the warehouse needs to know about the received goods of an item.
/// </summary>
/// <param name="LotRequired">Whether the item is lot-tracked.</param>
/// <param name="SerialRequired">Whether the item is serial-tracked.</param>
/// <param name="ExpiryRequired">Whether the item has a shelf life.</param>
public sealed record TrackingRequirements(bool LotRequired, bool SerialRequired, bool ExpiryRequired)
{
    /// <summary>
    /// Gets the requirements of an item.
    /// </summary>
    /// <param name="item">The stock item, or <see langword="null"/> for a service or a non-stock purchase.</param>
    /// <returns>The requirements.</returns>
    public static TrackingRequirements Of(StockItem? item) =>
        new(
            string.Equals(item?.TrackingType, "lot", StringComparison.Ordinal),
            string.Equals(item?.TrackingType, "serial", StringComparison.Ordinal),
            item is { ShelfLifeDays: not null });
}
