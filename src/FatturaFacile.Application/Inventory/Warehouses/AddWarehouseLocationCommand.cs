// <copyright file="AddWarehouseLocationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Adds a bin to a warehouse, creating its zone, aisle and rack when missing (the legacy "WarehouseLocationController::store"). A bin in
/// a zone of type quarantine or transit keeps its stock out of reservations and picking. A "shelf_code" is stored in front of the bin
/// code ("shelf-bin") because the rack has no shelf level.
/// </summary>
/// <param name="WarehouseId">The warehouse.</param>
public sealed record AddWarehouseLocationCommand(Guid WarehouseId) : ICommand<WarehouseLocationDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the code of the zone (at most 50 characters).
    /// </summary>
    public Optional<string?> ZoneCode { get; init; }

    /// <summary>
    /// Gets the name of the zone when it is created (at most 100 characters).
    /// </summary>
    public Optional<string?> ZoneName { get; init; }

    /// <summary>
    /// Gets the type of the zone when it is created.
    /// </summary>
    public Optional<string?> ZoneType { get; init; }

    /// <summary>
    /// Gets the code of the aisle (at most 50 characters).
    /// </summary>
    public Optional<string?> AisleCode { get; init; }

    /// <summary>
    /// Gets the code of the rack (at most 50 characters).
    /// </summary>
    public Optional<string?> RackCode { get; init; }

    /// <summary>
    /// Gets the code of the bin (at most 50 characters).
    /// </summary>
    public Optional<string?> BinCode { get; init; }

    /// <summary>
    /// Gets the code of the shelf, stored in front of the bin code.
    /// </summary>
    public Optional<string?> ShelfCode { get; init; }

    /// <summary>
    /// Gets the barcode (at most 100 characters, unique).
    /// </summary>
    public Optional<string?> Barcode { get; init; }

    /// <summary>
    /// Gets the position in the pick route.
    /// </summary>
    public Optional<int?> PickSequence { get; init; }

    /// <summary>
    /// Gets the maximum weight in kilograms.
    /// </summary>
    public Optional<decimal?> MaxWeightKg { get; init; }

    /// <summary>
    /// Gets the maximum volume in cubic metres.
    /// </summary>
    public Optional<decimal?> MaxVolumeCbm { get; init; }

    /// <summary>
    /// Gets the maximum quantity (more than 0).
    /// </summary>
    public Optional<decimal?> MaxQuantity { get; init; }

    /// <summary>
    /// Gets the bin type, or null to derive it from the zone type.
    /// </summary>
    public Optional<string?> BinType { get; init; }

    /// <summary>
    /// Gets the x coordinate.
    /// </summary>
    public Optional<decimal?> CoordX { get; init; }

    /// <summary>
    /// Gets the y coordinate.
    /// </summary>
    public Optional<decimal?> CoordY { get; init; }

    /// <summary>
    /// Gets the z coordinate.
    /// </summary>
    public Optional<decimal?> CoordZ { get; init; }

    /// <summary>
    /// Gets the length in centimetres (more than 0).
    /// </summary>
    public Optional<decimal?> LengthCm { get; init; }

    /// <summary>
    /// Gets the width in centimetres (more than 0).
    /// </summary>
    public Optional<decimal?> WidthCm { get; init; }

    /// <summary>
    /// Gets the height in centimetres (more than 0).
    /// </summary>
    public Optional<decimal?> HeightCm { get; init; }

    /// <summary>
    /// Gets a value indicating whether the bin may hold several SKUs (default true).
    /// </summary>
    public Optional<bool?> AllowMixedSkus { get; init; }

    /// <summary>
    /// Gets a value indicating whether the bin may hold several lots (default true).
    /// </summary>
    public Optional<bool?> AllowMixedLots { get; init; }
}
