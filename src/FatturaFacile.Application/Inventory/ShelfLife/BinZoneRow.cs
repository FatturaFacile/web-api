// <copyright file="BinZoneRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// A bin with the zone and the warehouse it sits in.
/// </summary>
public sealed class BinZoneRow
{
    /// <summary>
    /// Gets the bin.
    /// </summary>
    public Guid BinId { get; init; }

    /// <summary>
    /// Gets the code of the bin.
    /// </summary>
    public string BinCode { get; init; } = string.Empty;

    /// <summary>
    /// Gets when the bin was created.
    /// </summary>
    public DateTime? BinCreatedAt { get; init; }

    /// <summary>
    /// Gets the type of the zone.
    /// </summary>
    public string ZoneType { get; init; } = string.Empty;

    /// <summary>
    /// Gets the warehouse.
    /// </summary>
    public Guid WarehouseId { get; init; }
}
