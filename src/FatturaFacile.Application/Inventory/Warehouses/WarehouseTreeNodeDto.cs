// <copyright file="WarehouseTreeNodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Bins;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// A node of the location tree of a warehouse: a zone, an aisle, a rack or a bin (the leaves, which carry their occupancy).
/// </summary>
/// <param name="Type">The kind of node: "zone", "aisle", "rack" or "bin".</param>
/// <param name="Id">The record behind the node.</param>
/// <param name="Code">The code.</param>
public sealed record WarehouseTreeNodeDto(string Type, Guid Id, string Code)
{
    /// <summary>
    /// Gets the name (zones only).
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// Gets the zone type (zones only).
    /// </summary>
    public string? ZoneType { get; init; }

    /// <summary>
    /// Gets the bin type (bins only).
    /// </summary>
    public string? BinType { get; init; }

    /// <summary>
    /// Gets the barcode (bins only).
    /// </summary>
    public string? Barcode { get; init; }

    /// <summary>
    /// Gets the zone, aisle, rack and bin codes joined by dashes (bins only).
    /// </summary>
    public string? FullPathCode { get; init; }

    /// <summary>
    /// Gets whether the bin is blocked (bins only).
    /// </summary>
    public bool? IsLocked { get; init; }

    /// <summary>
    /// Gets why the bin is blocked (bins only).
    /// </summary>
    public string? BlockReason { get; init; }

    /// <summary>
    /// Gets what the bin holds (bins only).
    /// </summary>
    public BinOccupancyDto? Occupancy { get; init; }

    /// <summary>
    /// Gets the share of the weight limit in use, when the bin declares one (bins only).
    /// </summary>
    public decimal? WeightUtilizationPct { get; init; }

    /// <summary>
    /// Gets the share of the volume limit in use, when the bin declares one (bins only).
    /// </summary>
    public decimal? VolumeUtilizationPct { get; init; }

    /// <summary>
    /// Gets the nodes below this one (zones, aisles and racks only).
    /// </summary>
    public IReadOnlyList<WarehouseTreeNodeDto>? Children { get; init; }
}
